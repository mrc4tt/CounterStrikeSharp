using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Xunit;
using static TestUtils;

namespace NativeTestsPlugin;

public class CHandleTests
{
    private const uint InvalidEHandle = 0xFFFFFFFF;

    [Fact]
    public async Task CHandle_ValueSetter_OnStandaloneHandle()
    {
        var controller = await EnsureAliveBot();

        var handle = new CHandle<CCSPlayerController>(InvalidEHandle);
        Assert.False(handle.IsValid);
        CCSPlayerController? converted = handle;
        Assert.Null(converted);

        handle.Value = controller;
        Assert.Equal(controller.EntityHandle.Raw, handle.Raw);
        converted = handle;
        Assert.NotNull(converted);
        Assert.Equal(controller.Handle, converted.Handle);

        handle.Value = null;
        Assert.Equal(InvalidEHandle, handle.Raw);
        Assert.False(handle.IsValid);

        CHandle<CCSPlayerController>? none = null;
        converted = none;
        Assert.Null(converted);
    }

    [Fact]
    public async Task CHandle_ValueSetter_WritesSchemaField()
    {
        var controller = await EnsureAliveBot();
        var pawn = controller.PlayerPawn.Value!;
        uint original = pawn.EffectEntity.Raw;

        try
        {
            pawn.EffectEntity.Value = controller;
            // A fresh wrapper reads the field back from game memory.
            Assert.Equal(controller.EntityHandle.Raw, pawn.EffectEntity.Raw);
            CBaseEntity? resolved = pawn.EffectEntity;
            Assert.NotNull(resolved);
            Assert.Equal(controller.Handle, resolved.Handle);

            pawn.EffectEntity.Value = null;
            Assert.Equal(InvalidEHandle, pawn.EffectEntity.Raw);
            Assert.Null(pawn.EffectEntity.Value);
        }
        finally
        {
            pawn.EffectEntity.Raw = original;
        }
    }
}

// CCSPlayerController.Buttons and NetworkedVector<T> read engine memory directly; both must give
// what the wrapper chain / the natives they replaced give.
public class DirectReadTests
{
    [Fact]
    public async Task Buttons_MatchesTheWrapperChain()
    {
        var bot = await EnsureAliveBot();

        for (var frame = 0; frame < 16; frame++)
        {
            var expected = (PlayerButtons)bot.Pawn.Value!.MovementServices!.Buttons.ButtonStates[0];
            Assert.Equal(expected, bot.Buttons);
            await WaitFrames(1);
        }
    }

    [Fact]
    public async Task NetworkedVector_MatchesTheNatives()
    {
        var bot = await EnsureAliveBot();
        var weapons = bot.PlayerPawn.Value!.WeaponServices!.MyWeapons;

        var count = NativeAPI.GetNetworkVectorSize(weapons.Handle);
        Assert.True(count > 0, "an alive bot carries at least a knife");
        Assert.Equal(count, weapons.Count);
        Assert.Equal((uint)count, weapons.Size);

        var enumerated = weapons.ToList();
        Assert.Equal(count, enumerated.Count);
        for (var i = 0; i < count; i++)
        {
            var expected = NativeAPI.GetNetworkVectorElementAt(weapons.Handle, i);
            var raw = (uint)Marshal.ReadInt32(expected);
            Assert.Equal(raw, weapons[i].Raw);
            Assert.Equal(raw, enumerated[i].Raw);
            Assert.NotNull(weapons[i].Value);
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => weapons[count]);
        Assert.Throws<ArgumentOutOfRangeException>(() => weapons[-1]);
    }
}
