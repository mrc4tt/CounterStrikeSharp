using System.Linq;
using CounterStrikeSharp.API.Core.Commands;
using Xunit;

namespace CounterStrikeSharp.API.Tests;

public class UserFacingTextTests
{
    [Theory]
    [InlineData("1.0.415+Branch.main.Sha.9d8b6be", "1.0.415")]
    [InlineData("1.0.416-beta.1+3", "1.0.416-beta.1")]
    [InlineData("1.0.415", "1.0.415")]
    public void ReleaseVersion_IsTheNumberOnTheReleasePage(string informational, string expected)
    {
        Assert.Equal(expected, Api.ParseReleaseVersion(informational));
    }

    [Fact]
    public void CommandOverview_ListsEachCommandOnceSortedAndAligned()
    {
        var lines = CommandManager.FormatCoreCommands(new[]
        {
            ("css_plugins", "Plugin options."),
            ("css", "Version and commands."),
            ("css_doctor", "Check the server."),
        }).Split('\n');

        Assert.Equal("  Commands:", lines[0]);
        Assert.Equal(new[] { "css", "css_doctor", "css_plugins" }, lines.Skip(1).Select(line => line.Trim().Split(' ')[0]));
        Assert.Equal(lines[1].IndexOf("Version"), lines[2].IndexOf("Check"));
        Assert.Equal(lines[1].IndexOf("Version"), lines[3].IndexOf("Plugin options"));
    }
}
