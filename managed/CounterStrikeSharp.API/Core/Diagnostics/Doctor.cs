using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CounterStrikeSharp.API.Core.Plugin;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Cvars;

namespace CounterStrikeSharp.API.Core.Diagnostics;

/// <summary>
/// The <c>css_gamedata</c> and <c>css_doctor</c> server commands. Both only read: files the native
/// side already wrote (<c>logs/gamedata-status.json</c>, the updater's state files under
/// <c>gamedata/</c>), convars and <c>/proc</c>. <c>css_gamedata</c> is that status file as a few
/// lines instead of JSON; <c>css_doctor</c> is the list of things asked for first when a server
/// misbehaves, each line starting with <c>ok</c>, <c>warn</c> or <c>info</c> so one paste answers them.
/// The formatting takes text and returns lines, so it is unit tested without a server.
/// </summary>
internal static class Doctor
{
    // Below this Metamod build IKHook has no WasOriginalFunctionSkipped slot (native metamod_build.h).
    private const int MinimumMetamodBuild = 1463;

    // More rows than this are cut with "... and N more": a game update can break dozens at once.
    private const int MaxRows = 25;

    internal static void PrintGamedata(CommandInfo info, string rootPath)
    {
        var lines = FormatGamedataStatus(ReadText(Path.Join(rootPath, "logs", "gamedata-status.json")), DateTimeOffset.UtcNow);
        lines.AddRange(FormatUpdateGuard(
            ReadText(Path.Join(rootPath, "gamedata", "update.pending")),
            ReadText(Path.Join(rootPath, "gamedata", "update.rejected"))));
        info.ReplyToCommand(string.Join('\n', lines));
    }

    internal static void PrintDoctor(CommandInfo info, string rootPath, IEnumerable<PluginContext> plugins)
    {
        var lines = new List<string>
        {
            $"info  CounterStrikeSharp v{Api.GetReleaseVersion()} ({Api.GetVersionString()}), .NET {Environment.Version}",
        };

        lines.Add(DescribeMetamod(ConVar<string>.Find("metamod_version")?.Value));
        lines.Add(DescribeGameBuild(
            ReadText(Path.Join(Server.GameDirectory, "csgo", "steam.inf")),
            ReadText(Path.Join(rootPath, "gamedata", "gamedata.gamever"))));

        var replaced = DescribeReplacedBinary(ReadText("/proc/self/maps"));
        if (replaced != null) lines.Add(replaced);

        lines.Add(DescribeGamedataSummary(ReadText(Path.Join(rootPath, "logs", "gamedata-status.json"))));
        lines.Add(CoreConfig.GamedataAutoUpdateEnabled
            ? $"ok    gamedata auto-update on ({CoreConfig.GamedataAutoUpdateUrl})"
            : "warn  gamedata auto-update is off (AutoUpdateEnabled): signatures go stale on the next game update");
        lines.AddRange(FormatUpdateGuard(
            ReadText(Path.Join(rootPath, "gamedata", "update.pending")),
            ReadText(Path.Join(rootPath, "gamedata", "update.rejected")), prefixed: true));

        var contexts = plugins.ToList();
        var notLoaded = contexts.Where(context => context.State != PluginState.Loaded).ToList();
        lines.Add(notLoaded.Count == 0
            ? $"ok    plugins: {contexts.Count} loaded"
            : $"warn  plugins: {contexts.Count - notLoaded.Count} loaded, {notLoaded.Count} not (css_plugins list): "
              + string.Join(", ", notLoaded.Take(MaxRows).Select(DescribePlugin)));

        lines.AddRange(FormatPluginApis(contexts
            .Where(context => context.ApiCheck != null)
            .Select(context => (Path.GetFileNameWithoutExtension(context.FilePath), context.ApiCheck!))));

        if (!OperatingSystem.IsLinux())
        {
            // No inotify, nothing to say.
        }
        else if (!CoreConfig.PluginHotReloadEnabled)
        {
            lines.Add("info  plugin hot reload is off: no file watchers held");
        }
        else
        {
            var usage = InotifyDiagnostics.DescribeUsage();
            lines.Add(usage != null
                ? $"info  plugin hot reload is on, inotify instances: {usage}"
                : "info  plugin hot reload is on (inotify usage not readable)");
        }

        info.ReplyToCommand(string.Join('\n', lines));
    }

    /// <summary>
    /// Which CounterStrikeSharp version each plugin was compiled against, oldest first, and what the plugins
    /// use that this version does not have.
    /// </summary>
    internal static List<string> FormatPluginApis(IEnumerable<(string Name, PluginApiCheck.Result Api)> plugins)
    {
        const int Members = 5;
        var lines = new List<string>();
        var all = plugins.ToList();
        if (all.Count == 0) return lines;

        // 1.0.0.0 is a local build of the API without a version number.
        var versions = all
            .GroupBy(plugin => plugin.Api.BuiltAgainst is { } v && v != new Version(1, 0, 0, 0) ? v : new Version(0, 0))
            .OrderBy(group => group.Key)
            .Select(group => (group.Key.Major == 0 ? "unknown" : group.Key.ToString(3)) + ": " +
                             string.Join(", ", group.Select(plugin => plugin.Name).Order(StringComparer.OrdinalIgnoreCase).Take(MaxRows)));
        lines.Add("info  plugins were built against API " + string.Join("; ", versions));

        var incomplete = all.Where(plugin => plugin.Api.Missing.Count > 0).ToList();
        if (incomplete.Count == 0)
        {
            lines.Add("ok    every plugin finds all API members it uses");
            return lines;
        }

        foreach (var (name, api) in incomplete.Take(MaxRows))
        {
            lines.Add($"warn  {name} uses {api.Missing.Count} API member{(api.Missing.Count == 1 ? "" : "s")} this version does not have, parts of it will fail: update the plugin");
            lines.AddRange(api.Missing.Take(Members).Select(member => "        " + member));
            if (api.Missing.Count > Members) lines.Add($"        and {api.Missing.Count - Members} more");
        }

        return lines;
    }

    private static string DescribePlugin(PluginContext context)
    {
        var name = Path.GetFileNameWithoutExtension(context.FilePath);
        return context.TerminationReason != null ? $"{name} ({context.State}: {context.TerminationReason})" : $"{name} ({context.State})";
    }

    private static string? ReadText(string path)
    {
        try
        {
            return File.Exists(path) ? File.ReadAllText(path) : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>"2.0.0-dev+1467" gives 1467; a version without "+digits" gives null.</summary>
    internal static int? ParseMetamodBuild(string? version)
    {
        if (string.IsNullOrEmpty(version)) return null;

        var plus = version.LastIndexOf('+');
        if (plus < 0) return null;

        var digits = new string(version.Skip(plus + 1).TakeWhile(char.IsAsciiDigit).ToArray());
        return digits.Length is > 0 and <= 8 ? int.Parse(digits) : null;
    }

    internal static string DescribeMetamod(string? version)
    {
        if (string.IsNullOrEmpty(version)) return "warn  Metamod version not readable (no metamod_version convar)";

        var build = ParseMetamodBuild(version);
        if (build is < MinimumMetamodBuild)
            return $"warn  Metamod {version}: build {MinimumMetamodBuild} or newer is required";

        return build == null ? $"info  Metamod {version} (no build number in the version; {MinimumMetamodBuild} or newer is required)" : $"ok    Metamod {version}";
    }

    /// <summary>steam.inf "PatchVersion=1.41.8.5" gives "14185".</summary>
    internal static string? ParsePatchVersion(string? steamInf)
    {
        if (steamInf == null) return null;

        foreach (var raw in steamInf.Split('\n'))
        {
            var line = raw.Trim();
            if (!line.StartsWith("PatchVersion=", StringComparison.OrdinalIgnoreCase)) continue;

            var digits = new string(line["PatchVersion=".Length..].Where(char.IsAsciiDigit).ToArray());
            return digits.Length > 0 ? digits : null;
        }

        return null;
    }

    // gamedata.gamever is "<gamever> <hash>" or "<gamever> <hash> unverified" (native UnverifiedGameverMarker).
    internal static string DescribeGameBuild(string? steamInf, string? gameverMarker)
    {
        var server = ParsePatchVersion(steamInf);
        if (server == null) return "warn  game build not readable (csgo/steam.inf)";

        var parts = (gameverMarker ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length < 2) return $"info  game build {server}; gamedata.json carries no build marker (not written by the updater)";

        // The feed names a rebuild of the same game version with a letter suffix ("14201b").
        var markerBuild = parts[0].TrimEnd("abcdefghijklmnopqrstuvwxyz".ToCharArray());
        if (markerBuild != server)
            return $"warn  game build {server}, but gamedata.json was fetched for {parts[0]}";

        return parts.Length > 2 && parts[2] == "unverified"
            ? $"info  game build {server}; gamedata.json is for this version, server binaries differ from the ones it was made on"
            : $"ok    game build {server}, gamedata.json is for it";
    }

    /// <summary>
    /// A mapped file the kernel lists as "(deleted)" was replaced on disk by rename, the supported
    /// way to update: the process still runs the old image until it restarts.
    /// </summary>
    internal static string? DescribeReplacedBinary(string? procMaps)
    {
        if (procMaps == null) return null;

        var replaced = procMaps.Split('\n')
            .Where(line => line.EndsWith(" (deleted)", StringComparison.Ordinal))
            .Select(line => line[..^" (deleted)".Length])
            .Select(line => line[(line.LastIndexOf('/') + 1)..])
            .Where(name => name is "counterstrikesharp.so" or "CounterStrikeSharp.API.dll")
            .Distinct()
            .ToList();

        return replaced.Count == 0
            ? null
            : $"warn  {string.Join(" and ", replaced)} replaced on disk since start: restart the server to run the new build";
    }

    internal static string DescribeGamedataSummary(string? statusJson)
    {
        if (!TryParse(statusJson, out var document)) return "warn  gamedata status not readable (logs/gamedata-status.json)";

        using (document)
        {
            var root = document!.RootElement;
            var missing = Count(root, "missing");
            var viaVtable = Count(root, "viaVtable");
            var mismatch = Count(root, "vtableMismatch");
            var checkedCount = root.TryGetProperty("checked", out var value) && value.TryGetInt32(out var number) ? number : 0;

            if (missing + viaVtable + mismatch == 0) return $"ok    gamedata: all {checkedCount} signatures resolve";

            var parts = new List<string>();
            if (missing > 0) parts.Add($"{missing} of {checkedCount} signatures don't resolve");
            if (viaVtable > 0) parts.Add($"{viaVtable} only through their vtable slot");
            if (mismatch > 0) parts.Add($"{mismatch} disagree with their vtable slot");
            return $"warn  gamedata: {string.Join(", ", parts)} (css_gamedata)";
        }
    }

    internal static List<string> FormatGamedataStatus(string? statusJson, DateTimeOffset now)
    {
        var lines = new List<string>();
        if (!TryParse(statusJson, out var document))
        {
            lines.Add("Gamedata status not readable (logs/gamedata-status.json): it is written once gamedata has loaded.");
            return lines;
        }

        using (document)
        {
            var root = document!.RootElement;
            var checkedCount = root.TryGetProperty("checked", out var value) && value.TryGetInt32(out var number) ? number : 0;
            var missing = Count(root, "missing");

            var age = root.TryGetProperty("at", out var at) && at.TryGetInt64(out var seconds)
                ? $", checked {FormatAge(now - DateTimeOffset.FromUnixTimeSeconds(seconds))} ago"
                : string.Empty;
            lines.Add(missing == 0
                ? $"Gamedata: all {checkedCount} signatures resolve{age}"
                : $"Gamedata: {missing} of {checkedCount} signatures don't resolve{age}");

            AddRows(lines, root, "missing", "Don't resolve");
            AddRows(lines, root, "viaVtable", "Resolve only through their vtable slot");
            AddRows(lines, root, "vtableMismatch", "Disagree with their vtable slot");

            var verified = root.TryGetProperty("gamedataBuildVerified", out var trusted) && trusted.ValueKind == JsonValueKind.True;
            lines.Add(verified
                ? "gamedata.json is verified for this game build (vtable slots may stand in for a failed signature)"
                : "gamedata.json is not verified for this game build (vtable slots are cross-check only)");

            if (!root.TryGetProperty("patched", out var patched) || patched.ValueKind != JsonValueKind.Object) return lines;

            if (patched.TryGetProperty("core", out var core) && core.ValueKind == JsonValueKind.Object)
            {
                var line = $"Core update: {Text(core, "result") ?? "unknown"}";
                if (Text(core, "detail") is { } detail) line += $" ({detail})";
                if (Text(core, "build") is { } build) line += $", build {build}";
                if (Text(core, "binaries") is { } binaries) line += $", server binaries {binaries}";
                lines.Add(line);
            }

            if (patched.TryGetProperty("files", out var files) && files.ValueKind == JsonValueKind.Array)
            {
                foreach (var file in files.EnumerateArray().Take(MaxRows))
                {
                    var keys = file.TryGetProperty("keys", out var list) && list.ValueKind == JsonValueKind.Array ? list.GetArrayLength() : 0;
                    lines.Add($"Patched {Text(file, "file") ?? "?"}: {keys} key(s), mode {Text(file, "mode") ?? "?"}, from {Text(file, "source") ?? "?"} {Text(file, "feed") ?? string.Empty}".TrimEnd());
                }
            }

            if (patched.TryGetProperty("rolledBack", out var rolledBack) && rolledBack.ValueKind == JsonValueKind.Array)
            {
                foreach (var entry in rolledBack.EnumerateArray().Take(MaxRows))
                    lines.Add($"Rolled back: {(entry.ValueKind == JsonValueKind.String ? entry.GetString() : entry.GetRawText())}");
            }
        }

        return lines;
    }

    /// <summary>
    /// The crash-loop guard's files: update.pending while an update is unconfirmed, update.rejected
    /// ({ "files": [...] }) for files the server died with. Nothing to report gives no line (or one "ok" line when prefixed).
    /// </summary>
    internal static List<string> FormatUpdateGuard(string? pending, string? rejected, bool prefixed = false)
    {
        var lines = new List<string>();
        var rejectedCount = 0;
        if (TryParse(rejected, out var document))
        {
            using (document) rejectedCount = Count(document!.RootElement, "files");
        }

        if (!string.IsNullOrWhiteSpace(pending))
            lines.Add((prefixed ? "info  " : string.Empty) + "A gamedata update from this start is not confirmed yet (confirmed after 180 s uptime or a clean stop)");
        if (rejectedCount > 0)
            lines.Add((prefixed ? "warn  " : string.Empty) + $"{rejectedCount} gamedata update(s) rejected after the server died with them (gamedata/update.rejected)");
        if (prefixed && lines.Count == 0) lines.Add("ok    no gamedata update pending or rejected");

        return lines;
    }

    private static bool TryParse(string? json, out JsonDocument? document)
    {
        document = null;
        if (string.IsNullOrWhiteSpace(json)) return false;

        try
        {
            document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind == JsonValueKind.Object) return true;

            document.Dispose();
            document = null;
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static int Count(JsonElement root, string name) =>
        root.TryGetProperty(name, out var list) && list.ValueKind == JsonValueKind.Array ? list.GetArrayLength() : 0;

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static void AddRows(List<string> lines, JsonElement root, string name, string title)
    {
        if (!root.TryGetProperty(name, out var list) || list.ValueKind != JsonValueKind.Array || list.GetArrayLength() == 0) return;

        lines.Add($"{title} ({list.GetArrayLength()}):");
        foreach (var row in list.EnumerateArray().Take(MaxRows))
            lines.Add($"  {Text(row, "name") ?? "?"}  [{Text(row, "file") ?? "?"}]");
        if (list.GetArrayLength() > MaxRows) lines.Add($"  ... and {list.GetArrayLength() - MaxRows} more (logs/gamedata-status.json)");
    }

    private static string FormatAge(TimeSpan age)
    {
        if (age < TimeSpan.Zero) age = TimeSpan.Zero;
        if (age.TotalMinutes < 1) return $"{(int)age.TotalSeconds} s";
        if (age.TotalHours < 1) return $"{(int)age.TotalMinutes} min";
        return age.TotalDays < 1 ? $"{(int)age.TotalHours} h" : $"{(int)age.TotalDays} d";
    }
}
