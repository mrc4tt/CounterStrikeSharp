using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Entities.Constants;
using CounterStrikeSharp.API.Modules.Utils;
using Xunit;

namespace NativeTestsPlugin;

public class GameTests
{
    private CCSPlayerController player = null!;
    private CCSPlayerPawn pawn = null!;

    private async Task InitializeAsync()
    {
        this.player = await EnsureAliveBot();
        if (player.PlayerPawn.Value == null)
        {
            throw new Exception("No valid player pawn found for test player.");
        }

        this.pawn = player.PlayerPawn.Value;
    }

    [Fact]
    public async Task Offset_CBasePlayerPawn_CommitSuicide()
    {
        await InitializeAsync();
        Assert.Equal((byte)LifeState_t.LIFE_ALIVE, pawn.LifeState);

        pawn.CommitSuicide(true, true);
        await WaitOneFrame();
        Assert.NotEqual((byte)LifeState_t.LIFE_ALIVE, pawn.LifeState);
    }

    [Fact]
    public async Task Offset_CCSPlayer_ItemServices_RemoveWeapons()
    {
        await InitializeAsync();
        Assert.True(pawn.WeaponServices!.MyWeapons.Any());

        player.RemoveWeapons();
        await WaitOneFrame();

        Assert.False(pawn.WeaponServices!.MyWeapons.Any());
    }

    [Fact]
    public async Task Offset_CBaseEntity_Teleport()
    {
        await InitializeAsync();
        var originalPosition = pawn.AbsOrigin!;
        var newPosition = (Vector3)originalPosition + new Vector3(0, 0, 100);

        pawn.Teleport(newPosition, null, null);
        await WaitOneFrame();

        Assert.Equal(newPosition.X, pawn.AbsOrigin!.X, 1f);
        Assert.Equal(newPosition.Y, pawn.AbsOrigin.Y, 1f);
        Assert.Equal(newPosition.Z, pawn.AbsOrigin.Z, 1f);
    }

    [Fact]
    public async Task Offset_CCSPlayerController_ChangeTeam()
    {
        await InitializeAsync();
        var originalTeam = player.Team;
        var newTeam = originalTeam == CsTeam.Terrorist ? CsTeam.CounterTerrorist : CsTeam.Terrorist;

        player.ChangeTeam(newTeam);
        await WaitOneFrame();

        Assert.Equal(newTeam, player.Team);
    }

    [Fact]
    public async Task Offset_CCSPlayer_ItemServices_GiveNamedItem()
    {
        await InitializeAsync();

        player.RemoveWeapons();
        await WaitOneFrame();

        Assert.False(pawn.WeaponServices!.MyWeapons.Any());

        var weapon = player.GiveNamedItem<CMolotovGrenade>("weapon_ak47");

        Assert.NotNull(weapon);
        Assert.Equal("weapon_ak47", weapon.DesignerName);
        // Checked in the same frame as the give: the bot is live, and a frame later a respawn or
        // round restart could already have replaced its loadout. Contains, not Single, for the
        // same reason.
        Assert.Contains(pawn.WeaponServices.MyWeapons, handle => handle.Index == weapon.Index);
    }

    [Fact]
    public async Task Signature_CBasePlayerPawn_RemovePlayerItem()
    {
        await InitializeAsync();

        player.RemoveWeapons();
        await WaitOneFrame();

        var weapon = player.GiveNamedItem<CBasePlayerWeapon>("weapon_ak47");
        Assert.NotNull(weapon);
        Assert.Contains(pawn.WeaponServices!.MyWeapons, handle => handle.Index == weapon.Index);

        pawn.RemovePlayerItem(weapon);

        // Same frame on purpose: the native takes the weapon out of m_hMyWeapons synchronously,
        // but only when it is handed the weapon services. Handed the pawn, it just queues the
        // entity for deletion and the handle is still listed here.
        Assert.DoesNotContain(pawn.WeaponServices.MyWeapons, handle => handle.Index == weapon.Index);

        await WaitOneFrame();
        Assert.False(weapon.IsValid);
    }

    [Fact]
    public async Task Offset_CCSPlayerController_Respawn()
    {
        await InitializeAsync();
        pawn.CommitSuicide(false, false);
        await WaitOneFrame();
        Assert.NotEqual((byte)LifeState_t.LIFE_ALIVE, pawn.LifeState);

        player.Respawn();
        await WaitOneFrame();

        var newPawn = player.PlayerPawn.Value;
        Assert.NotNull(newPawn);
        Assert.Equal((byte)LifeState_t.LIFE_ALIVE, newPawn.LifeState);
    }

    [Fact]
    public async Task Offset_CBaseEntity_IsPlayerPawn()
    {
        await InitializeAsync();
        Assert.True(pawn.IsPlayerPawn());

        var worldEnt = Utilities.GetEntityFromIndex<CWorld>(0)!;
        Assert.False(worldEnt.IsPlayerPawn());
    }

    [Fact]
    public async Task Signature_CBaseEntity_SetPawn()
    {
        await InitializeAsync();
        pawn.Controller.Value!.SetPawn(pawn.Controller.Value.As<CCSPlayerController>().PlayerPawn.Value);
    }
}