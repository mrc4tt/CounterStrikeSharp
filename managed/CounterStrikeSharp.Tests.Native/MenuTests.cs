using System.Linq;
using System.Threading.Tasks;
using CounterStrikeSharp.API.Modules.Menu;
using Xunit;
using static TestUtils;

namespace NativeTestsPlugin;

public class MenuTests
{
    private static int CenterHtmlTickListeners() =>
        NativeTestsPlugin.Instance.Listeners.Keys.Count(d => d.Target is CenterHtmlMenuInstance);

    // A CenterHtml menu replaced by another one, or closed through MenuManager.CloseActiveMenu
    // (which only resets it), used to keep its OnTick listener for the plugin's lifetime.
    [Fact]
    public async Task CenterHtmlMenu_ReplacedOrClosedMenusDropTheirTickListener()
    {
        var bot = await EnsureAliveBot();
        var baseline = CenterHtmlTickListeners();

        try
        {
            for (var i = 0; i < 10; i++)
            {
                var menu = new CenterHtmlMenu($"Leak test {i}", NativeTestsPlugin.Instance);
                menu.AddMenuOption("Option", (_, _) => { });
                MenuManager.OpenCenterHtmlMenu(NativeTestsPlugin.Instance, bot, menu);
            }

            await WaitFrames(3);
            Assert.Equal(baseline + 1, CenterHtmlTickListeners());

            MenuManager.CloseActiveMenu(bot);
            await WaitFrames(3);
            Assert.Equal(baseline, CenterHtmlTickListeners());
        }
        finally
        {
            MenuManager.CloseActiveMenu(bot);
        }
    }

    // The page text is cached between ticks: it must follow every input it is built from, and
    // stay the same object while nothing changes.
    [Fact]
    public async Task CenterHtmlMenu_PageFollowsItsInputs()
    {
        var bot = await EnsureAliveBot();

        try
        {
            var menu = new CenterHtmlMenu("Cache test", NativeTestsPlugin.Instance);
            var options = Enumerable.Range(0, 8).Select(i => menu.AddMenuOption($"Option {i}", (_, _) => { })).ToList();
            MenuManager.OpenCenterHtmlMenu(NativeTestsPlugin.Instance, bot, menu);
            var instance = Assert.IsType<CenterHtmlMenuInstance>(MenuManager.GetActiveMenu(bot));

            await WaitFrames(3);
            var first = instance.CurrentPage;
            Assert.NotNull(first);
            Assert.Contains("Cache test", first);
            Assert.Contains("Option 0", first);

            await WaitFrames(3);
            Assert.Same(first, instance.CurrentPage);

            options[0].Text = "Renamed";
            await WaitFrames(3);
            Assert.Contains("Renamed", instance.CurrentPage);
            Assert.DoesNotContain("Option 0", instance.CurrentPage);

            var enabled = instance.CurrentPage;
            options[1].Disabled = true;
            await WaitFrames(3);
            Assert.NotEqual(enabled, instance.CurrentPage);

            menu.Title = "New title";
            await WaitFrames(3);
            Assert.Contains("New title", instance.CurrentPage);

            instance.NextPage();
            await WaitFrames(3);
            Assert.DoesNotContain("Renamed", instance.CurrentPage);
            Assert.Contains("Option 6", instance.CurrentPage);
        }
        finally
        {
            MenuManager.CloseActiveMenu(bot);
        }
    }
}
