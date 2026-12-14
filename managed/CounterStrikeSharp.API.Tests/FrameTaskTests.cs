using CounterStrikeSharp.API.Core.Diagnostics;
using CounterStrikeSharp.API.Core.Plugin;

namespace CounterStrikeSharp.API.Tests;

// Server.NextFrame / NextWorldUpdate queue the callback itself, so what it throws reaches the
// catch in ExecuteTickTasks (counted per owner) instead of a Task nobody observes.
public class FrameTaskTests
{
    private static readonly string Owner = PluginDiagnostics.SafeAssemblyName(typeof(FrameTaskTests).Assembly);

    [Fact]
    public void NextFrameExceptionIsReportedOnTheTickItRuns()
    {
        PluginDiagnostics.Reset(Owner);
        var after = false;

        Server.NextFrame(() => throw new InvalidOperationException("boom"));
        Server.NextFrame(() => after = true);
        Server.OnTick();

        Assert.Equal(1, PluginDiagnostics.GetErrorCount(Owner));
        Assert.True(after);
    }

    [Fact]
    public void NextWorldUpdateExceptionIsReportedOnTheUpdateItRuns()
    {
        PluginDiagnostics.Reset(Owner);

        Server.NextWorldUpdate(() => throw new InvalidOperationException("boom"));
        Server.OnWorldUpdate();

        Assert.Equal(1, PluginDiagnostics.GetErrorCount(Owner));
    }

    [Fact]
    public void PluginTerminationIsNotReportedAsAnError()
    {
        PluginDiagnostics.Reset(Owner);
        var after = false;

        Server.NextFrame(() => throw new PluginTerminationException("stop"));
        Server.NextFrame(() => after = true);
        Server.OnTick();

        Assert.Equal(0, PluginDiagnostics.GetErrorCount(Owner));
        Assert.True(after);
    }

    [Fact]
    public async Task NextFrameAsyncStillFaultsItsTask()
    {
        var task = Server.NextFrameAsync(() => throw new InvalidOperationException("boom"));
        Server.OnTick();

        await Assert.ThrowsAsync<InvalidOperationException>(() => task);
    }
}
