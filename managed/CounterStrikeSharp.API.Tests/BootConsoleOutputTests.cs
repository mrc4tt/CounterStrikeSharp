using System.Collections.Generic;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Logging;
using Serilog.Events;
using Xunit;

namespace CounterStrikeSharp.API.Tests;

public class BootConsoleOutputTests
{
    private static string StripAnsi(string text) => System.Text.RegularExpressions.Regex.Replace(text, "\x1b\\[[0-9;]*m", "");

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("compact", true)]
    [InlineData("something else", true)]
    [InlineData("classic", false)]
    [InlineData(" Classic ", false)]
    public void ConsoleFormat_IsCompactUnlessClassicIsAskedFor(string? setting, bool compact)
    {
        Assert.Equal(compact, CoreLogging.ParseConsoleFormat(setting));
    }

    [Fact]
    public void CompactHead_ShowsTheLevelOnlyFromWarningUp()
    {
        Assert.Equal("CSS |", StripAnsi(CoreLogging.FormatCompactHead(LogEventLevel.Information, "CSS", CoreLogging.TagColorCore)));
        Assert.Equal("WRN MatchZy |", StripAnsi(CoreLogging.FormatCompactHead(LogEventLevel.Warning, "MatchZy", CoreLogging.TagColorPlugin)));
        Assert.Equal("ERR CSS |", StripAnsi(CoreLogging.FormatCompactHead(LogEventLevel.Error, "CSS", CoreLogging.TagColorCore)));
        Assert.Equal("FTL CSS |", StripAnsi(CoreLogging.FormatCompactHead(LogEventLevel.Fatal, "CSS", CoreLogging.TagColorCore)));
        Assert.Equal("DBG CSS |", StripAnsi(CoreLogging.FormatCompactHead(LogEventLevel.Debug, "CSS", CoreLogging.TagColorCore)));
    }

    [Fact]
    public void BrokenGamedataReport_NamesEachEntryItsFileAndWhoIsAffected()
    {
        var report = GameDataProvider.FormatBrokenEntries(new List<GameDataProvider.BrokenGameDataEntry>
        {
            new("MatchZy_OnKickBotFromTeam", "signature", "matchzy.json", "no Linux value (has a Windows one)"),
            new("CBaseEntity_Teleport", "offset", "gamedata.json", "no value for either platform"),
        }, 80, "Linux");

        var lines = report.Split('\n').Select(l => l.TrimEnd('\r')).ToArray();
        Assert.Equal("Gamedata: 2 of 80 entries do not work on Linux and will throw when used", lines[0]);

        // Core entries first, then the plugin files; the columns line up.
        var core = Assert.Single(lines, l => l.Contains("CBaseEntity_Teleport"));
        var plugin = Assert.Single(lines, l => l.Contains("MatchZy_OnKickBotFromTeam"));
        Assert.True(System.Array.IndexOf(lines, core) < System.Array.IndexOf(lines, plugin));
        Assert.Equal(core.IndexOf("gamedata.json"), plugin.IndexOf("matchzy.json"));
        Assert.Contains("no value for either platform", core);

        Assert.Contains(lines, l => l.Contains("Affected:") && l.Contains("CounterStrikeSharp itself (1)") && l.Contains("matchzy.json"));
        Assert.Contains(lines, l => l.Contains("What to do:") && l.Contains("AutoUpdateEnabled") && l.Contains("update the plugin"));
    }

    [Fact]
    public void BrokenGamedataReport_ForOnePluginEntry_DoesNotBlameTheCore()
    {
        var report = GameDataProvider.FormatBrokenEntries(new List<GameDataProvider.BrokenGameDataEntry>
        {
            new("WeaponPaints_GiveNamedItem", "signature", "weaponpaints.json", "no Linux value (has a Windows one)"),
        }, 80, "Linux");

        Assert.StartsWith("Gamedata: 1 of 80 entry does not work on Linux", report);
        Assert.DoesNotContain("CounterStrikeSharp itself", report);
        Assert.DoesNotContain("AutoUpdateEnabled", report);
    }
}
