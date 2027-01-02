using System.Threading.Tasks;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Plugin;
using CounterStrikeSharp.API.Modules.Entities;
using Xunit;

namespace NativeTestsPlugin;

/// <summary>Members that exist for plugins compiled against upstream or an older release, on a real server.</summary>
public class UpstreamAndLegacyTests
{
    [Fact]
    public void EntitySystemIsInitialized()
    {
        Assert.True(EntitySystem.IsInitialized);
    }

    [Fact]
    public void ThisPluginFindsEveryApiMemberItUses()
    {
        Assert.Empty(PluginApiCheck.Check(typeof(UpstreamAndLegacyTests).Assembly).Missing);
    }

    [Fact]
    public async Task MembersThatMovedReadTheSameValue()
    {
        var bot = await TestUtils.EnsureAliveBot();
        var pawn = bot.PlayerPawn.Value!;
        // Plugins get a wrapper of the base class too, for example from Utilities or a cast of their own.
        var asBase = new CCSPlayerPawnBase(pawn.Handle);

        Assert.Equal(pawn.EyeAngles.Y, asBase.get_EyeAngles().Y);
        Assert.Equal(pawn.ArmorValue, asBase.get_ArmorValue());
        Assert.Equal(pawn.VelocityModifier, asBase.get_VelocityModifier());

        var armor = pawn.ArmorValue;
        asBase.get_ArmorValue() = 42;
        Assert.Equal(42, pawn.ArmorValue);
        pawn.ArmorValue = armor;

        var movement = new CCSPlayer_MovementServices(pawn.MovementServices!.Handle);
        Assert.Equal(movement.Ducked, new CPlayer_MovementServices_Humanoid(movement.Handle).get_Ducked());
        Assert.Equal(movement.LegacyJump.OldJumpPressed, movement.get_OldJumpPressed());
    }

    [Fact]
    public async Task MembersTheGameRemovedReadAsEmpty()
    {
        var bot = await TestUtils.EnsureAliveBot();
        var pawn = bot.PlayerPawn.Value!;

        pawn.get_Speed() = 3f;
        Assert.Equal(0f, pawn.get_Speed());

        var clan = bot.Clan;
        bot.set_ClanName("x");
        Assert.Equal("", bot.get_ClanName());
        Assert.Equal(clan, bot.Clan);
    }

    [Fact]
    public void HandlerForAnEventTheGameNoLongerListsCanBeRegistered()
    {
        BasePlugin.GameEventHandler<EventPlayerChat> handler = (_, _) => HookResult.Continue;
        NativeTestsPlugin.Instance.RegisterEventHandler(handler);
        NativeTestsPlugin.Instance.DeregisterEventHandler(handler);
    }
}
