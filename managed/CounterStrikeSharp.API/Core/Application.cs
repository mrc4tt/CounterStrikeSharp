using CounterStrikeSharp.API.Modules.Memory;
using System.Diagnostics;
/*
 *  This file is part of CounterStrikeSharp.
 *  CounterStrikeSharp is free software: you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation, either version 3 of the License, or
 *  (at your option) any later version.
 *
 *  CounterStrikeSharp is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 *  You should have received a copy of the GNU General Public License
 *  along with CounterStrikeSharp.  If not, see <https://www.gnu.org/licenses/>. *
 */

using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CounterStrikeSharp.API.Core.Commands;
using CounterStrikeSharp.API.Core.Hosting;
using CounterStrikeSharp.API.Core.Plugin;
using CounterStrikeSharp.API.Core.Plugin.Host;
using CounterStrikeSharp.API.Core.Translations;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Entities;
using CounterStrikeSharp.API.Modules.Menu;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace CounterStrikeSharp.API.Core
{
    public sealed class Application
    {
        private static Application _instance = null!;
        public static IStringLocalizer Localizer => Instance._localizer;

        public ILogger Logger { get; }

        public static Application Instance => _instance!;

        public static string RootDirectory => Instance._scriptHostConfiguration.RootPath;

        private readonly IScriptHostConfiguration _scriptHostConfiguration;
        private readonly GameDataProvider _gameDataProvider;
        private readonly CoreConfig _coreConfig;
        private readonly IPluginManager _pluginManager;
        private readonly IPluginContextQueryHandler _pluginContextQueryHandler;
        private readonly IPlayerLanguageManager _playerLanguageManager;
        private readonly ICommandManager _commandManager;
        private readonly IStringLocalizer _localizer;

        public Application(ILoggerFactory loggerFactory, IScriptHostConfiguration scriptHostConfiguration,
            GameDataProvider gameDataProvider, CoreConfig coreConfig, IPluginManager pluginManager,
            IPluginContextQueryHandler pluginContextQueryHandler, IPlayerLanguageManager playerLanguageManager,
            ICommandManager commandManager, IStringLocalizer localizer)
        {
            Logger = loggerFactory.CreateLogger("Core");
            _scriptHostConfiguration = scriptHostConfiguration;
            _gameDataProvider = gameDataProvider;
            _coreConfig = coreConfig;
            _pluginManager = pluginManager;
            _pluginContextQueryHandler = pluginContextQueryHandler;
            _playerLanguageManager = playerLanguageManager;
            _commandManager = commandManager;
            _localizer = localizer;
            _instance = this;
        }

        // Static, not per instance: after `meta unload` + `meta load` Bootstrap.Run builds a new
        // Application in the same runtime, and a second pair of AppDomain handlers would report
        // every unhandled exception twice.
        private static bool _processHandlersInstalled;

        /// <summary>
        /// `meta unload`: unload and dispose every plugin while the natives still work, so each
        /// plugin's listeners, commands, timers and hooks are removed before the native side
        /// tears its managers down. The runtime itself keeps running (CoreCLR cannot be
        /// restarted); a later `meta load` calls Bootstrap.Run again and builds a new Application.
        /// </summary>
        internal void Shutdown()
        {
            var plugins = _pluginManager.GetLoadedPlugins().Reverse().ToList();
            Logger.LogInformation("Unloading {Count} plugin(s) (CounterStrikeSharp is being unloaded)", plugins.Count);
            // The per-plugin and per-hook unload lines are only interesting for a reload of one
            // plugin; on a server stop or restart they are a screenful of noise.
            IsShuttingDown = true;
            try
            {
                ShutdownCore(plugins);
            }
            finally
            {
                // The runtime survives `meta unload`, so a later load must log normally again.
                IsShuttingDown = false;
            }
        }

        /// <summary>
        /// True while every plugin is being unloaded because CounterStrikeSharp itself is going
        /// away. Routine unload messages are logged at Debug instead of Information meanwhile.
        /// </summary>
        internal static volatile bool IsShuttingDown;

        private const int SlowUnloadWarningSeconds = 5;

        internal static LogLevel UnloadLogLevel => IsShuttingDown ? LogLevel.Debug : LogLevel.Information;

        private void ShutdownCore(List<PluginContext> plugins)
        {
            // Reverse load order, dependents first: the CS2-SimpleAdmin modules unregister their
            // commands through CS2-SimpleAdmin's API in their own Unload, which threw
            // KeyNotFoundException when CS2-SimpleAdmin had already unloaded and removed them.
            foreach (var plugin in plugins)
            {
                // The routine unload lines are hidden during shutdown, so a plugin that hangs in
                // Unload() would leave no trace of which one it was. The game thread is the one
                // that is stuck, so the warning has to come from a timer thread.
                var name = Path.GetFileNameWithoutExtension(plugin.FilePath);
                var started = Stopwatch.GetTimestamp();
                var warned = false;
                using var slowUnload = new System.Threading.Timer(_ =>
                {
                    warned = true;
                    Logger.LogWarning("Plugin {Name} is still unloading after {Seconds} s, shutdown is waiting on it", name, SlowUnloadWarningSeconds);
                }, null, TimeSpan.FromSeconds(SlowUnloadWarningSeconds), System.Threading.Timeout.InfiniteTimeSpan);

                try
                {
                    _pluginManager.RemovePlugin(plugin);
                    if (System.Threading.Volatile.Read(ref warned))
                        Logger.LogWarning("Plugin {Name} took {Seconds:F1} s to unload", name, Stopwatch.GetElapsedTime(started).TotalSeconds);
                }
                catch (Exception e)
                {
                    Logger.LogError(e, "Failed to unload plugin {Path} during CounterStrikeSharp unload", plugin.FilePath);
                }
            }

            if (_playerLanguageManager is PlayerLanguageManager languageManager)
            {
                languageManager.StopGeoIp();
                languageManager.FlushSaves();
            }

            Server.ClearPendingTasks();
            CounterStrikeSharp.API.Modules.Timers.Timer.OnCoreShutdown();
        }

        public void Start()
        {
            if (_processHandlersInstalled)
            {
                StartCore();
                return;
            }
            _processHandlersInstalled = true;

            // Both handlers used to do nothing for anything but PluginTerminationException, so a plugin's
            // async void / background-thread crash took the server down with only the runtime's own
            // trace, and a faulted fire-and-forget task vanished. Name the plugin in both cases.
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                if (e.ExceptionObject is not Exception ex || ex is PluginTerminationException) return;

                var owner = OwnerFromStackTrace(ex);
                // One synchronous line: the process is about to die and the async sinks may not
                // flush. The runtime prints the full trace itself right after.
                Console.Error.WriteLine($"Unhandled exception (owner: {owner}); the server is terminating: {ex.GetType().Name}: {ex.Message}");
                Logger.LogCritical(ex, "Unhandled exception (owner: {Owner}); the server is terminating", owner);
            };

            TaskScheduler.UnobservedTaskException += (sender, e) =>
            {
                if (e.Exception.InnerExceptions.Any(ex => ex is PluginTerminationException))
                {
                    e.SetObserved();
                    return;
                }

                // Throttled and counted like callback errors, so a fire-and-forget task failing
                // every second does not flood the log, and shows in css_plugins errors.
                var root = e.Exception.GetBaseException();
                var owner = OwnerFromStackTrace(root);
                var decision = Diagnostics.PluginDiagnostics.RecordError(owner, owner + "|unobserved|" + root.GetType().Name);
                if (decision.LogFull)
                    Logger.LogError(e.Exception, "A task failed and nobody awaited it (owner: {Owner})", owner);
                else if (decision.LogSuppressionNotice)
                    Logger.LogError("Plugin '{Owner}' unawaited tasks still failing with {Error} ({Count}x total)",
                        owner, root.GetType().Name, decision.TimesSeen);
            };

            StartCore();
        }

        private void StartCore()
        {
            // Before any plugin loads, so their callbacks are attributed from the first one.
            CrashRecorder.Initialize();

            // Before any plugin loads: config reload-on-change in plugins polls instead of
            // taking an inotify instance (see InotifyDiagnostics).
            InotifyDiagnostics.ApplyPollingFileWatcherDefault();

            _coreConfig.Load();

            // The managed side's first line, after the config that says how console lines look
            // (ConsoleLogFormat). The native core has already said which CounterStrikeSharp is
            // starting; this adds what only the runtime knows.
            Logger.LogInformation("Runtime: {Runtime} started, API v{Version}",
                System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription, Api.GetReleaseVersion());

            _gameDataProvider.Load();

            // Resolve the core's native function signatures now (game thread, before any plugin) so the first
            // use during a match doesn't stall the tick with a binary scan.
            try
            {
                var warmUp = Stopwatch.StartNew();
                var (resolved, failed) = VirtualFunctions.WarmUp();
                Logger.LogDebug("Resolved {Resolved} native functions ({Failed} unavailable) in {Ms}ms",
                    resolved, failed, warmUp.ElapsedMilliseconds);
            }
            catch (Exception e)
            {
                Logger.LogWarning(e, "Resolving native functions at startup failed; they resolve on first use instead");
            }

            // Admin source paths are Debug — the result counts (e.g. "Loaded admin data
            // with N admins.") are the INFO-level signal; the paths only matter when
            // debugging why a file wasn't picked up.
            var adminPath = Path.Combine(_scriptHostConfiguration.RootPath, "configs", "admins.json");
            Logger.LogDebug("Loading Admins from {Path}", adminPath);
            AdminManager.LoadAdminData(adminPath);

            var adminGroupsPath = Path.Combine(_scriptHostConfiguration.RootPath, "configs", "admin_groups.json");
            Logger.LogDebug("Loading Admin Groups from {Path}", adminGroupsPath);
            AdminManager.LoadAdminGroups(adminGroupsPath);

            var overridePath = Path.Combine(_scriptHostConfiguration.RootPath, "configs", "admin_overrides.json");
            Logger.LogDebug("Loading Admin Command Overrides from {Path}", overridePath);
            AdminManager.LoadCommandOverrides(overridePath);

            AdminManager.MergeGroupPermsIntoAdmins();
            AdminManager.AddCommands();

            RegisterPluginCommands();
            RegisterLanguageListeners();

            InotifyDiagnostics.WarnIfNearLimit(Logger);

            _pluginManager.Load();

            for (var i = 1; i <= 9; i++)
            {
                _commandManager.RegisterCommand(new($"css_{i}", "Command Key Handler",
                    (player, info) =>
                    {
                        if (player == null) return;
                        var key = Convert.ToInt32(info.GetArg(0).Split("_")[1]);
                        MenuManager.OnKeyPress(player, key);
                    }));
            }

            Server.Initialize();
        }

        [RequiresPermissions("@css/generic")]
        private void OnCSSCommand(CCSPlayerController? caller, CommandInfo info)
        {
            var versionString = $"v{Api.GetReleaseVersion()} ({Api.GetVersionString()})";

            info.ReplyToCommand(
                "  CounterStrikeSharp is a custom-focused fork by Miksen\n" +
                "  Based on CounterStrikeSharp, originally created by Michael \"roflmuffin\" Wilson.\n" +
                "  This is not an official upstream CounterStrikeSharp release.\n" +
                "  Counter-StrikeSharp uses code borrowed from SourceMod, Source.Python, FiveM, Saul Rennison, source2gen and CS2Fixes.\n" +
                "  See ACKNOWLEDGEMENTS.md for more information.\n" +
                "  Current API Version: " + versionString);

            // Server console only: the count of unmanaged buffers behind Vector/QAngle/... wrappers
            // (OwnedNativeBlock). A number that only grows means something keeps wrappers alive.
            if (caller == null)
            {
                info.ReplyToCommand($"  Owned native buffers: {OwnedNativeBlock.LiveCount}");

                if (_commandManager is CommandManager commands)
                    info.ReplyToCommand(CommandManager.FormatCoreCommands(commands.GetCoreCommands()));
            }
            return;
        }

        [RequiresPermissions("@css/generic")]
        private void OnCSSPluginCommand(CCSPlayerController? caller, CommandInfo info)
        {
            switch (info.GetArg(1))
            {
                case "list":
                {
                    info.ReplyToCommand(
                        $"  List of all plugins currently loaded by CounterStrikeSharp: {_pluginManager.GetLoadedPlugins().Count()} plugins loaded.");

                    // Order by PluginId so a reloaded plugin (which is re-appended to the backing
                    // list on unload+load) shows in its numeric slot instead of jumping to the end.
                    // With gap-filled ids this keeps #N and list position stable across reloads.
                    foreach (var plugin in _pluginManager.GetLoadedPlugins().OrderBy(p => p.PluginId))
                    {
                        var sb = new StringBuilder();
                        sb.AppendFormat("  [#{0}:{1}]: \"{2}\" ({3})", plugin.PluginId,
                            plugin.State.ToString().ToUpper(), plugin.Plugin?.ModuleName ?? "Unknown",
                            plugin.Plugin?.ModuleVersion ?? "Unknown");
                        if (!string.IsNullOrEmpty(plugin.Plugin?.ModuleAuthor))
                            sb.AppendFormat(" by {0}", plugin.Plugin.ModuleAuthor);

                        // Fork-only: surface accumulated runtime errors so a misbehaving
                        // plugin is obvious from `css_plugins list`.
                        var asmName = plugin.Plugin != null
                            ? Diagnostics.PluginDiagnostics.SafeAssemblyName(plugin.Plugin.GetType().Assembly)
                            : null;
                        var errCount = asmName != null
                            ? CounterStrikeSharp.API.Core.Diagnostics.PluginDiagnostics.GetErrorCount(asmName)
                            : 0;
                        if (errCount > 0)
                            sb.AppendFormat(" [{0} runtime error{1}]", errCount, errCount == 1 ? "" : "s");
                        if (!string.IsNullOrEmpty(plugin.Plugin?.ModuleDescription))
                        {
                            sb.Append("\n");
                            sb.Append("    ");
                            sb.Append(plugin.Plugin.ModuleDescription);
                        }

                        if (plugin.State == PluginState.Unloaded && !string.IsNullOrEmpty(plugin.TerminationReason))
                        {
                            sb.Append("\n");
                            sb.AppendFormat("    Termination Reason: {0}", plugin.TerminationReason);
                        }

                        info.ReplyToCommand(sb.ToString());
                    }

                    break;
                }
                case "info":
                {
                    if (info.ArgCount < 3)
                    {
                        info.ReplyToCommand("Valid usage: css_plugins info [plugin name || #plugin id]");
                        break;
                    }

                    var pluginIdentifier = info.GetArg(2);
                    var plugin = _pluginContextQueryHandler.FindPluginByIdOrName(pluginIdentifier);
                    if (plugin == null)
                    {
                        info.ReplyToCommand($"No plugin \"{pluginIdentifier}\"");
                        break;
                    }

                    var pluginAssembly = plugin.Plugin?.GetType().Assembly;
                    var asmDisplayName = pluginAssembly != null ? Diagnostics.PluginDiagnostics.SafeAssemblyName(pluginAssembly) : null;
                    Version? asmVersion = null;
                    try
                    {
                        asmVersion = pluginAssembly?.GetName().Version;
                    }
                    catch
                    {
                        // unreadable metadata (DLL overwritten while loaded); show the name only
                    }

                    var errCount = asmDisplayName != null
                        ? CounterStrikeSharp.API.Core.Diagnostics.PluginDiagnostics.GetErrorCount(asmDisplayName)
                        : 0;
                    var termination = plugin is PluginContext ctx ? ctx.TerminationReason : null;

                    var sb = new StringBuilder();
                    sb.AppendLine($"  #{plugin.PluginId} \"{plugin.Plugin?.ModuleName ?? "Unknown"}\"");
                    sb.AppendLine($"    State:          {plugin.State}");
                    sb.AppendLine($"    Version:        {plugin.Plugin?.ModuleVersion ?? "Unknown"}");
                    if (!string.IsNullOrEmpty(plugin.Plugin?.ModuleAuthor))
                        sb.AppendLine($"    Author:         {plugin.Plugin.ModuleAuthor}");
                    if (!string.IsNullOrEmpty(plugin.Plugin?.ModuleDescription))
                        sb.AppendLine($"    Description:    {plugin.Plugin.ModuleDescription}");
                    sb.AppendLine($"    Assembly:       {asmDisplayName ?? "?"} {asmVersion}");
                    sb.AppendLine($"    Path:           {plugin.FilePath}");
                    if (File.Exists(plugin.FilePath))
                        sb.AppendLine($"    File modified:  {File.GetLastWriteTime(plugin.FilePath):yyyy-MM-dd HH:mm:ss}");
                    sb.AppendLine($"    Runtime errors: {errCount}");
                    if (!string.IsNullOrEmpty(termination))
                        sb.AppendLine($"    Termination:    {termination}");
                    info.ReplyToCommand(sb.ToString().TrimEnd());
                    break;
                }
                case "start":
                case "load":
                {
                    if (info.ArgCount < 3)
                    {
                        info.ReplyToCommand(
                            "Valid usage: css_plugins start/load [relative plugin path || absolute plugin path] (e.g \"TestPlugin\", \"plugins/TestPlugin/TestPlugin.dll\")\n");
                        break;
                    }

                    // If our argument doesn't end in ".dll" - try and construct a path similar to PluginName/PluginName.dll.
                    // We'll assume we have a full path if we have ".dll".
                    var path = info.GetArg(2);

                    path = Path.Combine(
                        _scriptHostConfiguration.RootPath,
                        !path.EndsWith(".dll")
                            ? $"plugins/{path}/{Path.GetFileName(path)}.dll"
                            : path
                    );

                    var plugin = _pluginContextQueryHandler.FindPluginByModulePath(path);

                    if (plugin == null)
                    {
                        try
                        {
                            _pluginManager.LoadPlugin(path);
                            plugin = _pluginContextQueryHandler.FindPluginByModulePath(path);

                            // A graceful inner-load failure (Plugin.Load threw and was
                            // caught) leaves the context Unloaded with a disposed Plugin,
                            // so only fire OnAllPluginsLoaded when it actually loaded.
                            if (plugin?.State == PluginState.Loaded)
                                plugin.Plugin?.OnAllPluginsLoaded(false);
                            else
                                info.ReplyToCommand($"Plugin \"{path}\" did not load (see log).");
                        }
                        catch (Exception e)
                        {
                            info.ReplyToCommand($"Could not load plugin \"{path}\"");
                            // If a plugin instance exists (e.g. it threw from OnAllPluginsLoaded)
                            // name it directly; otherwise the failure was pre-instance.
                            var failedCtx = _pluginContextQueryHandler.FindPluginByModulePath(path);
                            PluginContext.LogLoadFailure(Logger, e, path, failedCtx?.Plugin);
                        }
                    }
                    else
                    {
                        LoadExistingContext(plugin, hotReload: false, path, info);
                    }

                    break;
                }

                case "stop":
                case "unload":
                {
                    if (info.ArgCount < 3)
                    {
                        info.ReplyToCommand(
                            "Valid usage: css_plugins stop/unload [plugin name || #plugin id] (e.g \"TestPlugin\", \"1\")\n");
                        break;
                    }

                    var pluginIdentifier = info.GetArg(2);
                    var plugin = FindPluginByIdentifier(pluginIdentifier);

                    if (plugin == null)
                    {
                        info.ReplyToCommand($"Could not unload plugin \"{pluginIdentifier}\"");
                        break;
                    }

                    var unloadedName = plugin.Plugin?.ModuleName ?? pluginIdentifier;
                    _pluginManager.RemovePlugin(plugin);
                    info.ReplyToCommand($"Unloaded plugin \"{unloadedName}\" (#{plugin.PluginId}).");
                    break;
                }

                case "restart":
                case "reload":
                {
                    if (info.ArgCount < 3)
                    {
                        info.ReplyToCommand(
                            "Valid usage: css_plugins restart/reload [plugin name || #plugin id] (e.g \"TestPlugin\", \"#1\")\n");
                        break;
                    }

                    var pluginIdentifier = info.GetArg(2);
                    var plugin = FindPluginByIdentifier(pluginIdentifier);

                    if (plugin == null)
                    {
                        info.ReplyToCommand($"Could not reload plugin \"{pluginIdentifier}\"");
                        break;
                    }

                    plugin.Unload(true);
                    LoadExistingContext(plugin, hotReload: true, pluginIdentifier, info);
                    break;
                }

                default:
                    info.ReplyToCommand("Valid usage: css_plugins [option]\n" +
                                        "  list - List all plugins currently loaded.\n" +
                                        "  info - Show details for one plugin (name or #id).\n" +
                                        "  start / load - Loads a plugin not currently loaded.\n" +
                                        "  stop / unload - Unloads a plugin currently loaded.\n" +
                                        "  restart / reload - Reloads a plugin currently loaded.");
                    break;
            }
        }

        // Load (or reload) a context that already exists, from a console command. Load() throws
        // for pre-instance failures (bad DLL, version mismatch, plugin DI); unguarded that escaped
        // the command handler with no blame report and no reply to the caller.
        // Id (#1), module name, or the plugin's folder / DLL path as `css_plugins load` takes it. unload and
        // reload share this: reload used to accept only the id or name, so `reload MyPlugin` failed whenever
        // the folder and the ModuleName differed.
        private IPluginContext? FindPluginByIdentifier(string pluginIdentifier)
        {
            var path = Path.Combine(_scriptHostConfiguration.RootPath,
                !pluginIdentifier.EndsWith(".dll") ? $"plugins/{pluginIdentifier}/{pluginIdentifier}.dll" : pluginIdentifier);

            return _pluginContextQueryHandler.FindPluginByIdOrName(pluginIdentifier)
                   ?? _pluginContextQueryHandler.FindPluginByModulePath(path);
        }

        private void LoadExistingContext(IPluginContext plugin, bool hotReload, string label, CommandInfo info)
        {
            try
            {
                // A fresh loader reads the DLL from disk again; reusing the old one returned the
                // assembly it had already loaded, so a replaced plugin kept running its old code.
                if (plugin is PluginContext ctx && plugin.State != PluginState.Loaded)
                    ctx.RefreshLoader();

                plugin.Load(hotReload);
                if (plugin.State == PluginState.Loaded)
                    plugin.Plugin?.OnAllPluginsLoaded(hotReload);
                else
                    info.ReplyToCommand($"Plugin \"{label}\" did not load (see log).");
            }
            catch (Exception e)
            {
                info.ReplyToCommand($"Could not load plugin \"{label}\" (see log).");
                PluginContext.LogLoadFailure(Logger, e, plugin.FilePath,
                    plugin.State == PluginState.Loaded ? plugin.Plugin : null);
            }
        }

        // The plugin whose AssemblyLoadContext owns the first plugin-side frame. By ALC, not by
        // assembly: a throw inside a plugin's own dependency (MySqlConnector, Dapper...) runs in
        // that plugin's ALC, and naming the library would not say which plugin it was.
        private string OwnerFromStackTrace(Exception ex)
        {
            // Runs on whatever thread crashed, while the game thread may be changing the plugin
            // list; a diagnostic must never throw out of the crash handler.
            try
            {
                return OwnerFromStackTraceCore(ex);
            }
            catch
            {
                return "unknown";
            }
        }

        private string OwnerFromStackTraceCore(Exception ex)
        {
            foreach (var frame in new System.Diagnostics.StackTrace(ex, false).GetFrames())
            {
                var asm = frame.GetMethod()?.DeclaringType?.Assembly;
                if (asm == null) continue;
                var alc = System.Runtime.Loader.AssemblyLoadContext.GetLoadContext(asm);
                if (alc == null || alc == System.Runtime.Loader.AssemblyLoadContext.Default) continue;

                var plugin = _pluginManager.GetLoadedPlugins().FirstOrDefault(p =>
                    p.Plugin != null && System.Runtime.Loader.AssemblyLoadContext.GetLoadContext(p.Plugin.GetType().Assembly) == alc);
                return Diagnostics.PluginDiagnostics.SafeAssemblyName(plugin?.Plugin?.GetType().Assembly ?? asm);
            }

            return "unknown (no plugin frame on the stack)";
        }

        private void OnLangCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player == null) return;

            var steamId = (SteamID)player.SteamID;
            var manager = _playerLanguageManager as PlayerLanguageManager;

            if (command.ArgCount == 1)
            {
                var language = _playerLanguageManager.GetLanguage(steamId);
                var source = manager?.GetLanguageSource(steamId) switch
                {
                    PlayerLanguageSource.Manual => "chosen with css_lang",
                    PlayerLanguageSource.GeoIp => "guessed from your location",
                    _ => "server default",
                };
                command.ReplyToCommand($"Current language is \"{language.Name}\" ({language.NativeName}, {source})");
                return;
            }

            if (command.ArgCount != 2)
            {
                return;
            }

            var argument = command.GetArg(1);
            if (manager != null && (argument.Equals("reset", StringComparison.OrdinalIgnoreCase) ||
                                    argument.Equals("auto", StringComparison.OrdinalIgnoreCase)))
            {
                manager.ResetLanguage(steamId);
                var guessed = manager.GuessLanguage(steamId, player.IpAddress);
                var now = _playerLanguageManager.GetLanguage(steamId);
                command.ReplyToCommand(guessed != null
                    ? $"Language reset, using {now.NativeName} from your location"
                    : $"Language reset, using the server language ({now.NativeName})");
                return;
            }

            var cultureInfo = KnownCultures.Find(argument);
            if (cultureInfo == null)
            {
                command.ReplyToCommand("Language not found.");
                return;
            }

            _playerLanguageManager.SetLanguage(steamId, cultureInfo);
            command.ReplyToCommand($"Language set to {cultureInfo.NativeName}");
        }

        // GeoIP first guess: OnClientAuthorized is the first point where both the SteamID and the IP
        // (stored by native at connect) are known. The lookup is in memory; no I/O on the game thread.
        // The chat line waits a few seconds after OnClientPutInServer, since chat sent while the client
        // is still loading is not shown.
        // Native authorizes in RunAuthChecks every 0.5 s, which can be before or after ClientPutInServer
        // (slow Steam auth). The notice is sent from whichever of the two comes second.
        private readonly Dictionary<int, (SteamID SteamId, CultureInfo Culture)> _pendingLanguageNotices = new();
        private readonly HashSet<int> _slotsInServer = new();

        private void RegisterLanguageListeners()
        {
            if (_playerLanguageManager is not PlayerLanguageManager manager) return;

            NativeAPI.AddListener("OnClientAuthorized", FunctionReference.Create(new Action<int, ulong>((slot, steamId64) =>
            {
                _pendingLanguageNotices.Remove(slot);

                var steamId = new SteamID(steamId64);
                if (!steamId.IsValid()) return; // bots, HLTV

                var guessed = manager.GuessLanguage(steamId, NativeAPI.GetPlayerIpAddress(slot));
                if (guessed == null || !Translations.GeoIpConfig.Notify) return;

                if (_slotsInServer.Contains(slot)) ScheduleLanguageNotice(manager, slot, steamId, guessed);
                else _pendingLanguageNotices[slot] = (steamId, guessed);
            })));

            NativeAPI.AddListener("OnClientPutInServer", FunctionReference.Create(new Action<int>(slot =>
            {
                _slotsInServer.Add(slot);
                if (_pendingLanguageNotices.Remove(slot, out var notice))
                    ScheduleLanguageNotice(manager, slot, notice.SteamId, notice.Culture);
            })));

            // The guess itself is kept until the player's next OnClientAuthorized replaces it: dropping it
            // here would lose it for good if a disconnect callback ever fires without a re-authorization.
            NativeAPI.AddListener("OnClientDisconnect", FunctionReference.Create(new Action<int>(slot =>
            {
                _pendingLanguageNotices.Remove(slot);
                _slotsInServer.Remove(slot);
            })));
        }

        private void ScheduleLanguageNotice(PlayerLanguageManager manager, int slot, SteamID steamId, CultureInfo culture)
        {
            // Chat sent while the client is still loading is not shown, so wait a few seconds.
            new CounterStrikeSharp.API.Modules.Timers.Timer(8.0f, () =>
            {
                var player = Utilities.GetPlayerFromSlot(slot);
                if (player == null || !player.IsValid || player.SteamID != steamId.SteamId64) return;
                if (manager.GetLanguageSource(steamId) != PlayerLanguageSource.GeoIp) return;

                using var _ = new WithTemporaryCulture(culture);
                var name = culture.NativeName;
                if (name.Length > 0) name = char.ToUpper(name[0], culture) + name[1..];
                var trigger = CoreConfig.PublicChatTrigger.FirstOrDefault() ?? "!";
                player.PrintToChat(_localizer["lang.geoip.applied", name, $"{trigger}lang"]);
            }, CounterStrikeSharp.API.Modules.Timers.TimerFlags.STOP_ON_MAPCHANGE);
        }

        private void RegisterPluginCommands()
        {
            _commandManager.RegisterCommand(new("css", "Print the CounterStrikeSharp version and, on the server console, its commands.", OnCSSCommand)
            {
                ExecutableBy = CommandUsage.CLIENT_AND_SERVER,
            });
            _commandManager.RegisterCommand(new("css_plugins", "Counter-Strike Sharp plugin options.",
                OnCSSPluginCommand)
            {
                ExecutableBy = CommandUsage.CLIENT_AND_SERVER,
                MinArgs = 1,
                UsageHint = "[option]\n" +
                            "  list - List all plugins currently loaded.\n" +
                            "  start / load - Loads a plugin not currently loaded.\n" +
                            "  stop / unload - Unloads a plugin currently loaded.\n" +
                            "  restart / reload - Reloads a plugin currently loaded.",
            });
            _commandManager.RegisterCommand(new("css_memstats", "Print timer, callback and memory counters.",
                (caller, info) => Diagnostics.MemStats.Print(info, _pluginManager.GetLoadedPlugins()))
            {
                ExecutableBy = CommandUsage.SERVER_ONLY,
                UsageHint = "[gc]\n" +
                            "  gc - run full garbage collections first (stalls the server for a moment), so the\n" +
                            "       numbers show what is still referenced and unloaded plugins can be judged.",
            });
            _commandManager.RegisterCommand(new("css_gamedata", "Print the gamedata status: signatures that don't resolve and what the updater did.",
                (caller, info) => Diagnostics.Doctor.PrintGamedata(info, RootDirectory))
            {
                ExecutableBy = CommandUsage.SERVER_ONLY,
            });
            _commandManager.RegisterCommand(new("css_doctor", "Check versions, gamedata, updates and plugins; paste the output when asking for help.",
                (caller, info) => Diagnostics.Doctor.PrintDoctor(info, RootDirectory, _pluginManager.GetLoadedPlugins()))
            {
                ExecutableBy = CommandUsage.SERVER_ONLY,
            });
            _commandManager.RegisterCommand(new("css_lang", "Set Counter-Strike Sharp language.", OnLangCommand)
            {
                ExecutableBy = CommandUsage.CLIENT_AND_SERVER,
                UsageHint = "[language code, e.g. \"de\", \"pl\", \"en\", or \"reset\" to use the automatic language]",
            });
        }
    }
}
