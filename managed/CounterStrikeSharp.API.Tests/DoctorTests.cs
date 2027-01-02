using System;
using CounterStrikeSharp.API.Core.Diagnostics;
using CounterStrikeSharp.API.Core.Plugin;
using Xunit;

namespace CounterStrikeSharp.API.Tests;

// css_gamedata / css_doctor formatting: text in, lines out, no server needed.
public class DoctorTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

    private const string CleanStatus = """
        { "version": 1, "at": 1799999400, "checked": 40, "missing": [], "viaVtable": [], "vtableMismatch": [],
          "gamedataBuildVerified": true,
          "patched": { "core": { "file": "gamedata/gamedata.json", "result": "up-to-date", "build": "14202", "binaries": "match" },
                       "files": [], "rolledBack": [] } }
        """;

    private const string BrokenStatus = """
        { "version": 1, "at": 1799990000, "checked": 40,
          "missing": [ { "name": "CBaseEntity_TakeDamage", "file": "gamedata/gamedata.json" },
                       { "name": "GiveNamedItem2", "file": "gamedata/weaponpaints.json" } ],
          "viaVtable": [ { "name": "CBaseTrigger_StartTouch", "file": "gamedata/gamedata.json" } ],
          "vtableMismatch": [],
          "gamedataBuildVerified": false,
          "patched": { "core": { "file": "gamedata/gamedata.json", "result": "skipped", "detail": "held back" },
                       "files": [ { "file": "gamedata/weaponpaints.json", "source": "feed", "mode": "signatures",
                                    "feed": "WeaponPaints/weaponpaints.json", "keys": [ { "name": "a", "changed": "signatures.linux" } ] } ],
                       "rolledBack": [ "gamedata/matchzy.json" ] } }
        """;

    [Fact]
    public void PluginApis_GroupedByVersionOldestFirst()
    {
        PluginApiCheck.Result Built(string version) => new(new Version(version), Array.Empty<string>());

        Assert.Equal(new[]
        {
            "info  plugins were built against API unknown: Local; 1.0.305: Old; 1.0.381: A, B",
            "ok    every plugin finds all API members it uses",
        }, Doctor.FormatPluginApis(new[]
        {
            ("B", Built("1.0.381.0")), ("Old", Built("1.0.305.0")), ("A", Built("1.0.381.0")), ("Local", Built("1.0.0.0")),
        }));
        Assert.Empty(Doctor.FormatPluginApis(Array.Empty<(string, PluginApiCheck.Result)>()));
    }

    [Fact]
    public void PluginApis_NamesWhatIsMissing()
    {
        var missing = new PluginApiCheck.Result(new Version(1, 0, 228, 0), new[] { "M1", "M2", "M3", "M4", "M5", "M6" });
        var lines = Doctor.FormatPluginApis(new[] { ("Timer", missing) });

        Assert.StartsWith("warn  Timer uses 6 API members this version does not have", lines[1]);
        Assert.Equal("        M5", lines[6]);
        Assert.Equal("        and 1 more", lines[7]);
    }

    [Fact]
    public void GamedataStatus_Clean()
    {
        var lines = Doctor.FormatGamedataStatus(CleanStatus, Now);

        Assert.Equal("Gamedata: all 40 signatures resolve, checked 10 min ago", lines[0]);
        Assert.Contains(lines, line => line.StartsWith("gamedata.json is verified"));
        Assert.Contains("Core update: up-to-date, build 14202, server binaries match", lines);
        Assert.DoesNotContain(lines, line => line.StartsWith("Don't resolve"));
    }

    [Fact]
    public void GamedataStatus_Broken()
    {
        var lines = Doctor.FormatGamedataStatus(BrokenStatus, Now);

        Assert.Equal("Gamedata: 2 of 40 signatures don't resolve, checked 2 h ago", lines[0]);
        Assert.Contains("Don't resolve (2):", lines);
        Assert.Contains("  GiveNamedItem2  [gamedata/weaponpaints.json]", lines);
        Assert.Contains("Resolve only through their vtable slot (1):", lines);
        Assert.Contains(lines, line => line.StartsWith("gamedata.json is not verified"));
        Assert.Contains("Core update: skipped (held back)", lines);
        Assert.Contains("Patched gamedata/weaponpaints.json: 1 key(s), mode signatures, from feed WeaponPaints/weaponpaints.json", lines);
        Assert.Contains("Rolled back: gamedata/matchzy.json", lines);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("{ not json")]
    [InlineData("[]")]
    public void GamedataStatus_Unreadable(string? json)
    {
        Assert.StartsWith("Gamedata status not readable", Assert.Single(Doctor.FormatGamedataStatus(json, Now)));
        Assert.StartsWith("warn", Doctor.DescribeGamedataSummary(json));
    }

    [Fact]
    public void GamedataSummary()
    {
        Assert.Equal("ok    gamedata: all 40 signatures resolve", Doctor.DescribeGamedataSummary(CleanStatus));
        Assert.Equal("warn  gamedata: 2 of 40 signatures don't resolve, 1 only through their vtable slot (css_gamedata)",
            Doctor.DescribeGamedataSummary(BrokenStatus));
    }

    [Theory]
    [InlineData("2.0.0-dev+1467", 1467)]
    [InlineData("2.0.0-dev+1467V", 1467)]
    [InlineData("2.0.0-manual", null)]
    [InlineData("2.0.0-dev+", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void MetamodBuild(string? version, int? expected)
    {
        Assert.Equal(expected, Doctor.ParseMetamodBuild(version));
    }

    [Fact]
    public void Metamod()
    {
        Assert.StartsWith("ok", Doctor.DescribeMetamod("2.0.0-dev+1463"));
        Assert.StartsWith("warn", Doctor.DescribeMetamod("2.0.0-dev+1462"));
        Assert.StartsWith("info", Doctor.DescribeMetamod("2.0.0-manual"));
        Assert.StartsWith("warn", Doctor.DescribeMetamod(null));
    }

    [Fact]
    public void GameBuild()
    {
        const string steamInf = "ClientVersion=2000955\r\nPatchVersion=1.42.0.2\r\nProductName=cs2\r\n";

        Assert.Equal("14202", Doctor.ParsePatchVersion(steamInf));
        Assert.Null(Doctor.ParsePatchVersion("ProductName=cs2\n"));

        Assert.StartsWith("ok", Doctor.DescribeGameBuild(steamInf, "14202 0123abcd\n"));
        Assert.StartsWith("ok", Doctor.DescribeGameBuild(steamInf, "14202b 0123abcd\n"));
        Assert.StartsWith("info", Doctor.DescribeGameBuild(steamInf, "14202 0123abcd unverified\n"));
        Assert.StartsWith("warn", Doctor.DescribeGameBuild(steamInf, "14201 0123abcd\n"));
        Assert.StartsWith("info", Doctor.DescribeGameBuild(steamInf, null));
        Assert.StartsWith("warn", Doctor.DescribeGameBuild(null, "14202 0123abcd\n"));
    }

    [Fact]
    public void ReplacedBinary()
    {
        const string running =
            "7f00-7f10 r-xp 00000000 08:01 123 /srv/game/csgo/addons/counterstrikesharp/bin/linuxsteamrt64/counterstrikesharp.so\n" +
            "7f20-7f30 r--p 00000000 08:01 124 /srv/game/csgo/addons/counterstrikesharp/api/CounterStrikeSharp.API.dll\n";
        Assert.Null(Doctor.DescribeReplacedBinary(running));
        Assert.Null(Doctor.DescribeReplacedBinary(null));

        const string replaced =
            "7f00-7f10 r-xp 00000000 08:01 123 /srv/game/csgo/addons/counterstrikesharp/bin/linuxsteamrt64/counterstrikesharp.so (deleted)\n" +
            "7f10-7f18 r--p 00010000 08:01 123 /srv/game/csgo/addons/counterstrikesharp/bin/linuxsteamrt64/counterstrikesharp.so (deleted)\n" +
            "7f40-7f50 rw-p 00000000 00:05 9 /memfd:doublemapper (deleted)\n";
        Assert.Equal("warn  counterstrikesharp.so replaced on disk since start: restart the server to run the new build",
            Doctor.DescribeReplacedBinary(replaced));
    }

    [Fact]
    public void UpdateGuard()
    {
        Assert.Empty(Doctor.FormatUpdateGuard(null, null));
        Assert.Equal("ok    no gamedata update pending or rejected", Assert.Single(Doctor.FormatUpdateGuard(null, "{ \"files\": [] }", prefixed: true)));

        var lines = Doctor.FormatUpdateGuard("{}", "{ \"files\": [ { \"sha256\": \"ab\" }, { \"sha256\": \"cd\" } ] }", prefixed: true);
        Assert.Equal(2, lines.Count);
        Assert.StartsWith("info", lines[0]);
        Assert.StartsWith("warn  2 gamedata update(s) rejected", lines[1]);
    }
}
