using System;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Plugin.Host;
using CounterStrikeSharp.API.Modules.Entities;
using CounterStrikeSharp.API.Modules.Utils;
using Xunit;

namespace CounterStrikeSharp.API.Tests;

/// <summary>
/// Members that exist for plugins compiled against upstream's package. The build's ApiCompat check
/// knows only this fork's last release, and eng/check-upstream-api.sh needs the network.
/// A compiled plugin finds a method by its exact signature, return type included.
/// </summary>
public class UpstreamCompatibilityTests
{
    [Theory]
    [InlineData(typeof(EventBombPlanted))]
    [InlineData(typeof(EventBombDefused))]
    [InlineData(typeof(EventBombExploded))]
    public void BombEventsHaveC4AsInt(Type type)
    {
        var property = type.GetProperty("C4");
        Assert.Equal(typeof(int), property?.PropertyType);
        Assert.True(property!.CanWrite);
    }

    [Fact]
    public void EntitySystemAndTraceMembersExist()
    {
        Assert.Equal(typeof(bool), typeof(EntitySystem).GetProperty("IsInitialized")?.PropertyType);
        Assert.Equal(typeof(bool), typeof(NativeAPI).GetMethod("IsEntitySystemInitialized", Type.EmptyTypes)?.ReturnType);
        Assert.NotNull(typeof(Trace).GetMethod("CheckAreaOverlappingEntity", new[] { typeof(CCSNavArea), typeof(CBaseEntity), typeof(bool) }));
        Assert.NotNull(typeof(Trace).GetMethod("CheckAreaOverlappingEntity", new[] { typeof(nint), typeof(CBaseEntity), typeof(bool) }));
    }

    [Fact]
    public void OffsetsReadAsIntOrNullable()
    {
        var offsets = JsonSerializer.Deserialize<Offsets>("""{"linux": 0}""")!;
        Assert.Equal(0, offsets.Linux);
        Assert.Null(offsets.Windows);

        UpstreamOffsets upstream = offsets;
        Assert.Equal(0, upstream.Windows);
        upstream.Windows = 5;
        Assert.Equal(5, offsets.Windows);
        Assert.Equal("""{"windows":5,"linux":0}""", JsonSerializer.Serialize(offsets));
    }

    [Fact]
    public void PluginManagerRemovePluginIsOptionalToImplement()
    {
        Assert.False(typeof(IPluginManager).GetMethod("RemovePlugin")!.IsAbstract);
    }
}
