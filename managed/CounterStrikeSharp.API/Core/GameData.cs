using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CounterStrikeSharp.API.Core.Hosting;
using Microsoft.Extensions.Logging;

namespace CounterStrikeSharp.API.Core;

public class LoadedGameData
{
    [JsonPropertyName("signatures")] public Signatures? Signatures { get; set; }
    [JsonPropertyName("offsets")] public Offsets? Offsets { get; set; }
}

public class Signatures
{
    [JsonPropertyName("library")] public string? Library { get; set; }

    [JsonPropertyName("windows")] public string? Windows { get; set; }

    [JsonPropertyName("linux")] public string? Linux { get; set; }
}

/// <summary>
/// <see cref="Offsets"/> as upstream has it, with plain int values. A plugin compiled against
/// upstream asks for "int Offsets.get_Windows()"; the runtime looks for that exact signature on
/// Offsets first and then here, so both it and the nullable version below work. Not for new code.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public abstract class UpstreamOffsets
{
    [JsonIgnore]
    public int Windows
    {
        get => ((Offsets)this).Windows ?? 0;
        set => ((Offsets)this).Windows = value;
    }

    [JsonIgnore]
    public int Linux
    {
        get => ((Offsets)this).Linux ?? 0;
        set => ((Offsets)this).Linux = value;
    }
}

public class Offsets : UpstreamOffsets
{
    // Nullable so "absent" and "slot 0" stay distinguishable. A non-nullable int
    // deserializes a missing key to 0, which is a VALID vtable index -
    // CEntityResourceManifest::AddResource is linux slot 0, windows slot 2 - so the two
    // cases could not be told apart: the validator called a correct entry broken, and
    // GetOffset silently returned slot 0 for an entry that had no offset at all.
    [JsonPropertyName("windows")] public new int? Windows { get; set; }

    [JsonPropertyName("linux")] public new int? Linux { get; set; }
}

public sealed class GameDataProvider : IStartupService
{
    private readonly string _gameDataDirectoryPath;
    public Dictionary<string,LoadedGameData> Methods = new();
    // File names (not full paths) of every gamedata JSON merged into Methods. Lets a
    // missing-key error name WHERE the operator can add the key, and show that the key
    // was searched across all files, not only gamedata.json.
    public IReadOnlyList<string> LoadedFiles { get; private set; } = Array.Empty<string>();
    public string DirectoryPath => _gameDataDirectoryPath;
    private readonly ILogger<GameDataProvider> _logger;

    public GameDataProvider(IScriptHostConfiguration scriptHostConfiguration, ILogger<GameDataProvider> logger)
    {
        _logger = logger;
        _gameDataDirectoryPath = scriptHostConfiguration.GameDataPath;
    }
    
    public void Load()
    {
        try
        {
            Methods = new Dictionary<string, LoadedGameData>();
            GameData.InvalidateLibraryLookup();
            var loadedFiles = new List<string>();
            // Per-file breakdown collected for ONE combined summary line instead of
            // N "Successfully loaded …" lines (one per gamedata file) at boot.
            var fileBreakdown = new List<string>();
            // Which file each entry's winning copy came from, for the report of entries that
            // do not work (ValidateCurrentPlatformEntries).
            var entryFiles = new Dictionary<string, string>();

            // Fixed order, because a duplicate key is resolved by "later file wins": core
            // gamedata.json first, then the rest by name. EnumerateFiles order is whatever the
            // filesystem returns, so which copy of a duplicated key won differed between hosts.
            var files = Directory.EnumerateFiles(_gameDataDirectoryPath, "*.json")
                .OrderBy(f => Path.GetFileName(f).Equals("gamedata.json", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase);

            foreach (string filePath in files)
            {
                var fileName = Path.GetFileName(filePath);

                // Per file: one malformed plugin gamedata file used to abort the whole loop and
                // drop every file after it, core signatures included.
                Dictionary<string, LoadedGameData>? loadedMethods;
                try
                {
                    string jsonContent = IsCoreFile(fileName) ? ReadCoreGameData(filePath) : File.ReadAllText(filePath, Encoding.UTF8);
                    loadedMethods = JsonSerializer.Deserialize<Dictionary<string, LoadedGameData>>(jsonContent);
                }
                catch (Exception ex)
                {
                    _logger.LogError("Skipping gamedata file {Path}, it could not be read: {Error}", filePath, ex.Message);
                    continue;
                }

                if (loadedMethods == null)
                {
                    _logger.LogWarning("Unable to load game data entries from {Path}, game data file is empty", filePath);
                    continue;
                }

                loadedFiles.Add(fileName);

                foreach (KeyValuePair<string, LoadedGameData> loadedMethod in loadedMethods)
                {
                    if (Methods.ContainsKey(loadedMethod.Key))
                    {
                        _logger.LogWarning("GameData Method \"{Key}\" loaded a duplicate entry from {filePath}.", loadedMethod.Key, filePath);
                    }

                    Methods[loadedMethod.Key] = loadedMethod.Value;
                    entryFiles[loadedMethod.Key] = fileName;
                }

                _logger.LogDebug("Loaded {Count} game data entries from {Path}", loadedMethods.Count, filePath);
                fileBreakdown.Add($"{fileName} ({loadedMethods.Count})");
            }

            LoadedFiles = loadedFiles;

            ValidateCurrentPlatformEntries(fileBreakdown, entryFiles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load game data");
        }
    }

    // A key is found under either spelling of the class separator: a plugin asking for
    // "CAttributeList_SetOrAddAttributeValueByName" gets the entry a gamedata file names
    // "CAttributeList::SetOrAddAttributeValueByName", and the other way round. Which one a server
    // has depends on which release of the plugin (or which feed) its file came from, and the
    // mismatch otherwise reads as a missing key although the signature is right there.
    // An exact match always wins; the alias only answers for a spelling no file has.
    internal static string CanonicalKey(string key) => key.Replace("::", "_", StringComparison.Ordinal);

    private Dictionary<string, string>? _aliases;
    private Dictionary<string, LoadedGameData>? _aliasSource;
    private readonly object _aliasLock = new();

    internal bool TryGetEntry(string key, out LoadedGameData entry)
    {
        var methods = Methods;
        if (methods.TryGetValue(key, out entry!)) return true;

        Dictionary<string, string>? aliases;
        lock (_aliasLock)
        {
            // Rebuilt whenever Methods is a new dictionary (Load builds one per reload).
            if (!ReferenceEquals(_aliasSource, methods) || _aliases == null)
            {
                _aliases = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (var name in methods.Keys)
                    _aliases[CanonicalKey(name)] = name;
                _aliasSource = methods;
            }

            aliases = _aliases;
        }

        return aliases.TryGetValue(CanonicalKey(key), out var actual) && methods.TryGetValue(actual, out entry!);
    }

    private static bool IsCoreFile(string fileName) => fileName.Equals("gamedata.json", StringComparison.OrdinalIgnoreCase);

    // Core gamedata comes from native, which has already layered gamedata/custom/*.json over
    // gamedata.json (per-field merge, _gameVersion pins, signature checks: core/gamedata_custom.h).
    // Reading the file here instead would let managed bindings and native hooks disagree on the
    // same key. The file is the fallback for when there is no native side (tests, tooling).
    private string ReadCoreGameData(string filePath)
    {
        try
        {
            var effective = NativeAPI.GetCoreGamedata();
            if (!string.IsNullOrEmpty(effective)) return effective;
        }
        catch (Exception ex)
        {
            _logger.LogDebug("Core gamedata not available from native ({Error}), reading {Path}", ex.Message, filePath);
        }

        return File.ReadAllText(filePath, Encoding.UTF8);
    }

    // Fork-only: after loading, warn about entries that are missing a signature/offset
    // for the CURRENT platform. Consuming such a key (e.g. via VirtualFunctions) throws
    // at type-init time and takes down every plugin that touches that class, so surfacing
    // it here — early, by name — turns a cryptic TypeInitializationException cascade into
    // an actionable startup warning.
    //
    // On success this is also the one boot line for gamedata: entry count, per-file breakdown,
    // and the signature/offset split. The signature count matches the native
    // "Gamedata: all N signatures resolve" line, which scans exactly those entries.
    private void ValidateCurrentPlatformEntries(List<string> fileBreakdown, Dictionary<string, string> entryFiles)
    {
        if (Methods == null || Methods.Count == 0)
        {
            _logger.LogError(
                "No game data entries loaded. Every plugin using engine functions (VirtualFunctions) will fail. " +
                "Check that gamedata.json exists in {Path}.", _gameDataDirectoryPath);
            return;
        }

        bool linux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
        var broken = new List<BrokenGameDataEntry>();
        int signatures = 0;

        foreach (var kv in Methods)
        {
            var data = kv.Value;
            var sig = data.Signatures;
            var off = data.Offsets;

            // An entry is usable if it has a non-empty signature OR an offset for this platform.
            // Test for PRESENCE, not for non-zero: 0 is a real vtable index.
            bool hasSig = sig != null && !string.IsNullOrWhiteSpace(linux ? sig.Linux : sig.Windows);
            bool hasOff = off != null && (linux ? off.Linux : off.Windows).HasValue;

            if (hasSig) signatures++;
            if (!hasSig && !hasOff)
            {
                // Says which half is missing: an entry that has the other platform's value was
                // not ported, one with neither is empty.
                bool otherSig = sig != null && !string.IsNullOrWhiteSpace(linux ? sig.Windows : sig.Linux);
                bool otherOff = off != null && (linux ? off.Windows : off.Linux).HasValue;
                var kind = (sig != null, off != null) switch
                {
                    (true, true) => "signature/offset",
                    (true, false) => "signature",
                    (false, true) => "offset",
                    _ => "empty entry",
                };
                var problem = otherSig || otherOff
                    ? $"no {(linux ? "Linux" : "Windows")} value (has a {(linux ? "Windows" : "Linux")} one)"
                    : "no value for either platform";
                broken.Add(new BrokenGameDataEntry(kv.Key, kind, entryFiles.GetValueOrDefault(kv.Key, "?"), problem));
            }
        }

        var platform = linux ? "Linux" : "Windows";
        var summary = string.Format("{0} entries from {1} file(s) ({2}): {3} signatures, {4} offsets",
            Methods.Count, fileBreakdown.Count, string.Join(", ", fileBreakdown), signatures, Methods.Count - signatures);

        // Debug: the native core's one "Gamedata:" line already carries these totals (entries,
        // files, signatures resolved, offsets). This adds the per-file breakdown.
        _logger.LogDebug("Gamedata: {Summary}", summary);

        if (broken.Count > 0)
        {
            _logger.LogWarning("{Report}", FormatBrokenEntries(broken, Methods.Count, platform));
        }
    }

    internal readonly record struct BrokenGameDataEntry(string Key, string Kind, string File, string Problem);

    /// <summary>
    /// The report of gamedata entries that cannot work on this platform: one row per entry with
    /// what it is, the file its winning copy is in and what is wrong with it, then who is
    /// affected and what to do. A core entry breaks the framework function of that name for
    /// every plugin; an entry from another file belongs to the plugin that ships that file.
    /// </summary>
    internal static string FormatBrokenEntries(IReadOnlyList<BrokenGameDataEntry> broken, int total, string platform)
    {
        int keyW = Math.Max("Entry".Length, broken.Max(b => b.Key.Length));
        int kindW = Math.Max("Kind".Length, broken.Max(b => b.Kind.Length));
        int fileW = Math.Max("File".Length, broken.Max(b => b.File.Length));
        var format = "   {0,-" + keyW + "}  {1,-" + kindW + "}  {2,-" + fileW + "}  {3}";

        var sb = new StringBuilder();
        sb.AppendLine($"Gamedata: {broken.Count} of {total} entr{(broken.Count == 1 ? "y does" : "ies do")} not work on {platform} and will throw when used");
        sb.AppendLine();
        sb.AppendLine(string.Format(format, "Entry", "Kind", "File", "Problem"));
        foreach (var entry in broken.OrderBy(b => IsCoreFile(b.File) ? 0 : 1).ThenBy(b => b.File, StringComparer.OrdinalIgnoreCase).ThenBy(b => b.Key, StringComparer.Ordinal))
            sb.AppendLine(string.Format(format, entry.Key, entry.Kind, entry.File, entry.Problem));
        sb.AppendLine();

        var coreCount = broken.Count(b => IsCoreFile(b.File));
        var pluginFiles = broken.Where(b => !IsCoreFile(b.File)).Select(b => b.File).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var affected = new List<string>();
        if (coreCount > 0) affected.Add($"CounterStrikeSharp itself ({coreCount}): every plugin that uses these");
        if (pluginFiles.Count > 0) affected.Add("the plugin(s) that ship " + string.Join(", ", pluginFiles));
        sb.AppendLine("   Affected: " + string.Join("; ", affected));

        var advice = new List<string>();
        if (coreCount > 0) advice.Add("gamedata.json needs a newer version for this game build (it updates itself when AutoUpdateEnabled is on)");
        if (pluginFiles.Count > 0) advice.Add("update the plugin, or get its gamedata file for this game build from its author");
        sb.Append("   What to do: " + string.Join("; ", advice));
        return sb.ToString();
    }
}

public static class GameData
{
    internal static GameDataProvider GameDataProvider { get; set; } = null!;
    
    public static string GetSignature(string key)
    {
        Application.Instance.Logger.LogDebug("Getting signature: {Key}", key);
        if (!GameDataProvider.TryGetEntry(key, out var methodMetadata))
        {
            throw new ArgumentException(BuildMissingKeyMessage(key));
        }

        if (methodMetadata.Signatures == null)
        {
            throw new InvalidOperationException($"No signatures found for {key} in gamedata.json");
        }

        string signature;

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            signature = methodMetadata.Signatures?.Linux ?? throw new InvalidOperationException($"No Linux signature for {key} in gamedata.json");
        }
        else
        {
            signature = methodMetadata.Signatures?.Windows ?? throw new InvalidOperationException($"No Windows signature for {key} in gamedata.json");
        }

        return signature;
    }

    /// <summary>
    /// Full path of the binary the signature of <paramref name="key"/> belongs to, from the entry's
    /// <c>"library"</c> (<c>server</c>, <c>engine</c>, <c>tier0</c>, <c>vscript</c>, <c>schemasystem</c>).
    /// An entry without one is a <c>server</c> signature.
    /// </summary>
    public static string GetSignatureLibraryPath(string key)
    {
        if (!GameDataProvider.TryGetEntry(key, out var methodMetadata))
        {
            throw new ArgumentException(BuildMissingKeyMessage(key));
        }

        return LibraryPath(methodMetadata.Signatures?.Library)
               ?? throw new InvalidOperationException(
                   $"Unknown library \"{methodMetadata.Signatures?.Library}\" for {key} in gamedata");
    }

    private static string? LibraryPath(string? library) => library?.ToLowerInvariant() switch
    {
        null or "" or "server" => Modules.Memory.Addresses.ServerPath,
        "engine" or "engine2" => Modules.Memory.Addresses.EnginePath,
        "tier0" => Modules.Memory.Addresses.Tier0Path,
        "vscript" => Modules.Memory.Addresses.VScriptPath,
        "schemasystem" => Modules.Memory.Addresses.SchemaSystemPath,
        _ => null,
    };

    // Signature text -> binary, for gamedata entries outside server. Plugins build memory functions
    // from the text alone (`new MemoryFunctionVoid(GameData.GetSignature("Key"))`), so the text is
    // all the binding receives; without this an "engine" entry was scanned for in libserver and
    // never found. Built on first use and dropped whenever gamedata is reloaded.
    private static Dictionary<string, string>? _nonServerSignatures;
    private static readonly object LibraryLookupLock = new();

    internal static void InvalidateLibraryLookup()
    {
        lock (LibraryLookupLock) _nonServerSignatures = null;
    }

    /// <summary>The binary a gamedata signature text belongs to, or null for server (or unknown text).</summary>
    internal static string? NonServerLibraryPathForSignature(string signature)
    {
        Dictionary<string, string>? map;
        lock (LibraryLookupLock)
        {
            map = _nonServerSignatures;
            if (map == null)
            {
                map = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (var (_, entry) in GameDataProvider?.Methods ?? new Dictionary<string, LoadedGameData>())
                {
                    var library = entry.Signatures?.Library;
                    if (string.IsNullOrEmpty(library) || library.Equals("server", StringComparison.OrdinalIgnoreCase)) continue;

                    var text = OperatingSystem.IsLinux() ? entry.Signatures?.Linux : entry.Signatures?.Windows;
                    var path = LibraryPath(library);
                    if (string.IsNullOrEmpty(text) || path == null) continue;
                    map.TryAdd(text, path);
                }

                _nonServerSignatures = map;
            }
        }

        return map.TryGetValue(signature, out var found) ? found : null;
    }

    // Called per invoke by high-level wrappers (e.g. CBaseEntity.IsPlayerPawn), so one lookup.
    public static int GetOffset(string key)
    {
        if (!GameDataProvider.TryGetEntry(key, out var methodMetadata))
        {
            throw new ArgumentException(BuildMissingKeyMessage(key));
        }

        if (methodMetadata.Offsets == null)
        {
            throw new Exception($"No offsets found for {key} in gamedata.json");
        }

        int offset;
        if (OperatingSystem.IsLinux())
        {
            offset = methodMetadata.Offsets?.Linux ?? throw new InvalidOperationException($"No Linux offset for {key} in gamedata.json");
        }
        else
        {
            offset = methodMetadata.Offsets?.Windows ?? throw new InvalidOperationException($"No Windows offset for {key} in gamedata.json");
        }

        return offset;
    }

    // Builds an actionable message for a key that is in NONE of the loaded gamedata
    // files. All *.json in the gamedata dir merge into one flat table, so a key is not
    // strictly owned by any one file — but plugins follow a naming convention
    // (jRandomSkills -> jRandomSkills.gamedata.json, WeaponPaints -> weaponpaints.json),
    // so we can match the requesting plugin to its own file and tell the operator
    // whether that file is MISSING (plugin shipped none) or OUTDATED (shipped but lacks
    // this key).
    private static string BuildMissingKeyMessage(string key)
    {
        var files = GameDataProvider?.LoadedFiles ?? Array.Empty<string>();
        var fileList = files.Count > 0 ? string.Join(", ", files) : "(none)";

        var plugin = RequestingPluginName();
        var ownFile = plugin != null ? FindPluginGameDataFile(plugin, files) : null;

        // Facts only — keep it to one scannable line. The "what to do" guidance lives in
        // the banner's Fix: line (PluginContext.FixHintFor) so it is not duplicated three
        // times across the raw exception log, the banner Error: line, and the Fix: line.
        var sb = new StringBuilder();
        sb.Append("Gamedata key '").Append(key).Append("' missing");
        if (plugin != null) sb.Append(" (requested by plugin '").Append(plugin).Append("')");
        sb.Append(". ");
        if (ownFile != null)
            sb.Append("Plugin file '").Append(ownFile).Append("' is loaded but lacks this key (outdated).");
        else if (plugin != null)
            sb.Append("Plugin ships no gamedata file (expected '").Append(plugin).Append(".gamedata.json').");
        sb.Append(" Searched ").Append(files.Count).Append(" file(s): [").Append(fileList).Append("].");
        return sb.ToString();
    }

    // Matches a plugin (assembly) name to its shipped gamedata file by convention:
    // strip ".gamedata"/".json" and all non-alphanumerics, lowercase, then compare.
    // "jRandomSkills" matches "jRandomSkills.gamedata.json"; "WeaponPaints" matches
    // "weaponpaints.json". Returns the file name, or null if none looks like the plugin's.
    private static string? FindPluginGameDataFile(string plugin, IReadOnlyList<string> files)
    {
        string Normalize(string s)
        {
            var sb = new StringBuilder(s.Length);
            foreach (var c in s)
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }

        // Drop the generic core/shared files so they never get attributed to a plugin.
        var pn = Normalize(plugin);
        if (pn.Length == 0) return null;

        foreach (var f in files)
        {
            var stem = f;
            if (stem.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) stem = stem[..^5];
            if (stem.EndsWith(".gamedata", StringComparison.OrdinalIgnoreCase)) stem = stem[..^9];
            var fn = Normalize(stem);
            if (fn.Length == 0 || fn == "gamedata" || fn == "stgamedata") continue;
            if (fn == pn || fn.Contains(pn) || pn.Contains(fn)) return f;
        }
        return null;
    }

    // Deepest stack frame whose assembly is neither CounterStrikeSharp nor the BCL ->
    // the plugin (or its dependency) that asked for the key. Best-effort; null if the
    // call came from framework code with no plugin in the chain.
    internal static string? RequestingPluginName()
    {
        try
        {
            var self = typeof(GameData).Assembly;
            foreach (var f in new System.Diagnostics.StackTrace(false).GetFrames() ?? Array.Empty<System.Diagnostics.StackFrame>())
            {
                var asm = f.GetMethod()?.DeclaringType?.Assembly;
                if (asm == null || asm == self) continue;
                var name = Diagnostics.PluginDiagnostics.SafeAssemblyName(asm);
                if (string.IsNullOrEmpty(name) || name == "unknown") continue;
                if (name.StartsWith("System.") || name.StartsWith("Microsoft.")
                    || name == "System.Private.CoreLib" || name == "mscorlib")
                    continue;
                return name;
            }
        }
        catch { /* diagnostics only — never throw from an error path */ }
        return null;
    }
}
// A gamedata offset resolved once per loaded gamedata set, for wrappers that read it on every call
// (CBaseEntity.IsPlayerPawn, Teleport, ...). GameData.GetOffset is a string-keyed dictionary lookup
// plus null checks; this is a reference compare. GameDataProvider.Load builds a new Methods
// dictionary, so a reload (e.g. after a gamedata update) is picked up. A missing key is not cached:
// it throws on every call, as GetOffset did.
internal sealed class GameDataOffset
{
    private readonly string _key;
    private Dictionary<string, LoadedGameData>? _source;
    private int _value;

    public GameDataOffset(string key)
    {
        _key = key;
    }

    public int Value
    {
        get
        {
            var methods = GameData.GameDataProvider.Methods;
            if (!ReferenceEquals(methods, _source))
            {
                _value = GameData.GetOffset(_key);
                _source = methods;
            }
            return _value;
        }
    }
}
