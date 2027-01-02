using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using CounterStrikeSharp.API.Core.Capabilities;
using CounterStrikeSharp.API.Core.Commands;
using CounterStrikeSharp.API.Core.Hosting;
using McMaster.NETCore.Plugins;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CounterStrikeSharp.API.Core.Plugin.Host;

public class PluginManager : IPluginManager
{
    private readonly HashSet<PluginContext> _loadedPluginContexts = new();
    private readonly IScriptHostConfiguration _scriptHostConfiguration;
    private readonly ICommandManager _commandManager;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PluginManager> _logger;
    private readonly Dictionary<string, Assembly> _sharedAssemblies = new();
    private bool _loadedSharedLibs = false;

    public PluginManager(IScriptHostConfiguration scriptHostConfiguration, ICommandManager commandManager,
        ILogger<PluginManager> logger, IServiceProvider serviceProvider, IServiceScopeFactory serviceScopeFactory)
    {
        _scriptHostConfiguration = scriptHostConfiguration;
        _commandManager = commandManager;
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    private void LoadLibrary(string path)
    {
        var loader = PluginLoader.CreateFromAssemblyFile(path, new[] { typeof(IPlugin), typeof(PluginCapability<>), typeof(PlayerCapability<>) },
            config =>
            {
                config.PreferSharedTypes = true;
                // Same as plugins (PluginContext.CreateLoader): a shared library overwritten on
                // disk while mapped corrupts every plugin using it.
                config.LoadInMemory = true;
            });
        var assembly = loader.LoadDefaultAssembly();
        // In memory the library has no folder of its own, so the runtime no longer looks for native
        // libraries next to it.
        PluginNativeLibraryFallback.Attach(AssemblyLoadContext.GetLoadContext(assembly), Path.GetDirectoryName(path)!);

        if (CoreConfig.PluginResolveNugetPackages)
        {
            foreach (var assemblyName in assembly.GetReferencedAssemblies())
            {
                if (TryLoadDependency(path, assembly.GetName().Name!, assemblyName, out var dependency))
                {
                    _sharedAssemblies.TryAdd(dependency!.GetName().Name!, dependency);
                }
            }
        }

        _sharedAssemblies[assembly.GetName().Name!] = assembly;
    }

    private void LoadSharedLibraries()
    {
        var sharedDirectory = Directory.GetDirectories(_scriptHostConfiguration.SharedPath);
        var sharedAssemblyPaths = sharedDirectory
            .Select(dir => Path.Combine(dir, Path.GetFileName(dir) + ".dll"))
            .Where(File.Exists)
            .ToArray();

        foreach (var sharedAssemblyPath in sharedAssemblyPaths)
        {
            try
            {
                LoadLibrary(sharedAssemblyPath);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to load shared assembly from {Path}", sharedAssemblyPath);
            }
        }
    }

    public void Load()
    {
        var pluginAssemblyPaths = GetPluginsAssemblyPaths();

        // Preload shared libraries up front so a plugin's dependency on a shared lib
        // resolves regardless of load order (otherwise the lib only becomes available
        // after some earlier plugin happened to trigger the Resolving handler). The
        // handler below still guards lazily as a fallback for libs added later.
        if (!_loadedSharedLibs)
        {
            LoadSharedLibraries();
            _loadedSharedLibs = true;
        }

        AssemblyLoadContext.Default.Resolving += (context, name) =>
        {
            if (!_loadedSharedLibs)
            {
                LoadSharedLibraries();
                _loadedSharedLibs = true;
            }

            if (!_sharedAssemblies.TryGetValue(name.Name!, out var assembly))
            {
                if (CoreConfig.PluginResolveNugetPackages && TryLoadExternalLibrary(name, out assembly))
                {
                    return assembly;
                }

                return null;
            }

            return assembly;
        };

        if (CoreConfig.PluginAutoLoadEnabled)
        {
            // Fence between framework init and plugin output: everything from here to the
            // summary table below comes from plugin Load/OnAllPluginsLoaded.
            _logger.LogInformation("Plugins: loading {Count}", pluginAssemblyPaths.Count());
            foreach (var path in pluginAssemblyPaths)
            {
                try
                {
                    LoadPlugin(path);
                }
                catch (Exception e)
                {
                    PluginContext.LogLoadFailure(_logger, e, path, null);
                }
            }
        }

        foreach (var plugin in _loadedPluginContexts)
        {
            // A plugin whose Load() threw is unloaded and disposed but stays listed (so
            // css_plugins shows why it failed); it must not get OnAllPluginsLoaded.
            if (plugin.State != PluginState.Loaded) continue;

            try
            {
                plugin.Plugin?.OnAllPluginsLoaded(false);
            }
            catch (Exception e)
            {
                PluginContext.LogLoadFailure(_logger, e, plugin.FilePath, plugin.Plugin, "failed in OnAllPluginsLoaded");
            }
        }

        LogPluginSummary();

        // Once the server ticks (a map is loaded): run the API hot paths so plugins' first use of
        // them does not JIT mid-frame. See RuntimeWarmup.
        Server.NextFrame(() => RuntimeWarmup.Run(_logger));
    }

    // One-shot startup snapshot: a table of every plugin context with its version
    // and OK/FAILED status, plus loaded/failed counts and the API version. Gives
    // operators a single "what's running" reference next to any crash blame above,
    // and is the reason the per-plugin "Finished loading" lines are Debug.
    //
    // Column widths are measured from the actual rows (capped) rather than fixed —
    // a plugin with a long version string ("3.4a (Build 72)") used to overflow the
    // hardcoded 12-char Version column and shove Status out of alignment.
    private void LogPluginSummary()
    {
        const int NameCap = 34;
        const int VersionCap = 20;

        var rows = _loadedPluginContexts
            .OrderBy(c => c.PluginId)
            .Select(c =>
            {
                var name = c.Plugin?.ModuleName
                           ?? System.IO.Path.GetFileNameWithoutExtension(c.FilePath);
                if (name.Length > NameCap) name = name.Substring(0, NameCap - 1) + "~";

                var version = c.Plugin?.ModuleVersion ?? "-";
                if (version.Length > VersionCap) version = version.Substring(0, VersionCap - 1) + "~";

                return new
                {
                    c.PluginId,
                    Name = name,
                    Version = version,
                    Ok = c.State == PluginState.Loaded,
                };
            })
            .ToList();
        if (rows.Count == 0) return;

        int loaded = rows.Count(r => r.Ok);
        int failed = rows.Count - loaded;

        int idW = Math.Max(1, rows.Max(r => r.PluginId.ToString().Length));
        int nameW = Math.Max("Plugin".Length, rows.Max(r => r.Name.Length));
        int versionW = Math.Max("Version".Length, rows.Max(r => r.Version.Length));

        var format = "  {0,-" + idW + "}  {1,-" + nameW + "}  {2,-" + versionW + "}  {3}";

        var header = string.Format(format, "#", "Plugin", "Version", "Status");
        // Rule width tracks the header so the banner never looks ragged, with a floor
        // that keeps the title readable on narrow tables.
        int ruleW = Math.Max(header.Length, 62);
        var title = " COUNTERSTRIKESHARP PLUGINS LOADED ";
        int pad = Math.Max(0, ruleW - title.Length);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine();
        sb.AppendLine(new string('=', pad / 2) + title + new string('=', pad - pad / 2));
        sb.AppendLine(header);

        foreach (var r in rows)
        {
            sb.AppendLine(string.Format(format, r.PluginId, r.Name, r.Version,
                r.Ok ? "OK" : "FAILED (see log above)"));
        }

        sb.AppendLine(new string('-', ruleW));
        sb.AppendLine(string.Format("  {0} loaded, {1} failed  |  CounterStrikeSharp v{2}",
            loaded, failed, Api.GetReleaseVersion()));
        sb.Append(new string('=', ruleW));

        // The table itself is informational — log it at Info so the level tag
        // isn't misleading. When any plugin failed, emit a separate one-line
        // Error afterwards so the failure still lands in log-errors.txt next to
        // the individual crash reports.
        _logger.LogInformation("{Summary}", sb.ToString());
        if (failed > 0)
            _logger.LogError("{Failed} of {Total} plugin(s) failed to load - see the reports above.",
                failed, loaded + failed);
    }

    private bool TryLoadExternalLibrary(AssemblyName assemblyName, out Assembly? assembly)
    {
        assembly = null;
        if (!TryResolveReflectionAssemblyPath(out var pluginName, out var pluginPath))
        {
            return false;
        }

        if (!TryLoadDependency(pluginPath!, pluginName!, assemblyName, out assembly))
        {
            return false;
        }

        return true;
    }

    private bool TryLoadDependency(string pluginAssemblyPath,
        string pluginAssemblyName,
        AssemblyName dependencyAssemblyName,
        out Assembly? assembly)
    {
        assembly = null;

        var dependencyName = dependencyAssemblyName.Name!;
        if (string.IsNullOrEmpty(pluginAssemblyPath) || _sharedAssemblies.ContainsKey(dependencyName))
        {
            return false;
        }

        var resolver = new PluginContextNuGetDependencyResolver(
            rootAssemblyName: pluginAssemblyName,
            rootAssemblyPath: Path.GetDirectoryName(pluginAssemblyPath)!,
            assemblyName: dependencyAssemblyName);

        var dependencyPath = resolver.ResolvePath();
        if (string.IsNullOrWhiteSpace(dependencyPath))
        {
            return false;
        }

        var loader = PluginLoader.CreateFromAssemblyFile(dependencyPath, configure: c =>
        {
            c.PreferSharedTypes = true;
            c.LoadInMemory = true;
        });

        assembly = loader.LoadDefaultAssembly();
        PluginNativeLibraryFallback.Attach(AssemblyLoadContext.GetLoadContext(assembly), Path.GetDirectoryName(dependencyPath)!);
        _sharedAssemblies[dependencyAssemblyName.Name!] = assembly;

        return true;
    }

    public IEnumerable<PluginContext> GetLoadedPlugins()
    {
        return _loadedPluginContexts;
    }

    // Lowest unused positive plugin id (gap-fill). Using max+1 instead meant an unload+load
    // (or file-watcher hot-reload) never reused the freed slot — the id kept climbing, so a
    // reloaded plugin showed up as e.g. #12 instead of its original #6 and jumped position in
    // `css_plugins list`. Gap-fill returns it to the lowest free id, keeping ids stable across
    // reloads. O(n^2) worst case, but n = plugin count (tens), so trivial.
    private int NextFreePluginId()
    {
        var used = new HashSet<int>(_loadedPluginContexts.Select(x => x.PluginId));
        int id = 1;
        while (used.Contains(id)) id++;
        return id;
    }

    public void LoadPlugin(string path)
    {
        var plugin = new PluginContext(_serviceProvider, _commandManager, _scriptHostConfiguration, path,
            NextFreePluginId());
        plugin.OnRequestRemoval = () => RemovePlugin(plugin);
        _loadedPluginContexts.Add(plugin);

        try
        {
            plugin.Load();
        }
        catch
        {
            // Load() threw before producing a usable plugin (pre-instance failure:
            // dep resolve, GetExportedTypes, version mismatch...). Leaving the
            // half-built context in the list makes it a "zombie" with Plugin == null
            // that poisons every later css_plugins query via NRE. Tear it down and
            // drop it, then rethrow so the caller still logs the real failure.
            RemovePlugin(plugin);
            throw;
        }
    }

    public void RemovePlugin(IPluginContext plugin)
    {
        // Dispose (full teardown: ALC, ServiceProvider, file watcher) and drop
        // the reference so the context is actually collectable. Without the
        // Remove, _loadedPluginContexts roots every plugin ever loaded.
        if (plugin is not PluginContext ctx) return;
        ctx.Dispose();
        _loadedPluginContexts.Remove(ctx);
    }

    private static bool TryResolveReflectionAssemblyPath(out string? assemblyName, out string? assemblyPath)
    {
        assemblyPath = null;
        assemblyName = null;

        if (AssemblyLoadContext.CurrentContextualReflectionContext is var reflectionContext && reflectionContext is null)
        {
            return false;
        }

        var mainAssemblyPathField = reflectionContext
            .GetType()
            .GetField("_mainAssemblyPath", BindingFlags.NonPublic | BindingFlags.Instance);

        if (mainAssemblyPathField is null)
        {
            return false;
        }

        assemblyPath = (string)mainAssemblyPathField.GetValue(reflectionContext)!;
        return !string.IsNullOrEmpty(assemblyPath);
    }
    
    private string[] GetPluginsAssemblyPaths()
    {
        // Skip "disabled" at root level
        var rootSubDirs = Directory.GetDirectories(_scriptHostConfiguration.PluginPath)
            .Where(d => !Path.GetFileName(d).Equals("disabled", StringComparison.OrdinalIgnoreCase));

        var pluginDirectories = new List<string>();

        foreach (var subDir in rootSubDirs)
        {
            var stack = new Stack<string>();
            stack.Push(subDir);

            while (stack.Count > 0)
            {
                var currentDir = stack.Pop();
                var dirName = Path.GetFileName(currentDir);
                var expectedDll = Path.Combine(currentDir, dirName + ".dll");

                if (File.Exists(expectedDll))
                {
                    pluginDirectories.Add(currentDir);
                    // Stop scanning deeper in this directory
                    continue;
                }

                // Add subdirectories to stack for further scanning. Skip a nested
                // 'addons' tree: that's a full release bundle extracted into the
                // plugins folder (plugins/<x>/addons/counterstrikesharp/{plugins,shared}/...),
                // not a plugin. Descending into it picks up its shared libs as plugins
                // ("Unable to find plugin in assembly") and duplicate plugin copies.
                foreach (var child in Directory.GetDirectories(currentDir))
                {
                    if (Path.GetFileName(child).Equals("addons", StringComparison.OrdinalIgnoreCase))
                        continue;
                    stack.Push(child);
                }
            }
        }

        // Sorted by plugin name: Directory.GetDirectories order is whatever the filesystem
        // returns, so load order (and with it which plugin's OnAllPluginsLoaded/listeners run
        // first) differed between hosts with identical plugin sets.
        return pluginDirectories
                .OrderBy(d => Path.GetFileName(d), StringComparer.OrdinalIgnoreCase)
                .ThenBy(d => d, StringComparer.Ordinal)
                .Select(d => Path.Combine(d, Path.GetFileName(d) + ".dll"))
                .ToArray();
    }
}
