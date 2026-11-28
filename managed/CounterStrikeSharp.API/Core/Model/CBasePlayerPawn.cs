using System;
using CounterStrikeSharp.API.Modules.Memory;

namespace CounterStrikeSharp.API.Core;

public partial class CBasePlayerPawn
{
    private static readonly GameDataOffset s_commitSuicideOffset = new("CBasePlayerPawn_CommitSuicide");

    /// <summary>
    /// Force player suicide
    /// </summary>
    /// <param name="explode"></param>
    /// <param name="force"></param>
    /// <exception cref="InvalidOperationException">Entity is not valid</exception>
    public void CommitSuicide(bool explode, bool force)
    {
        Guard.IsValidEntity(this);

        VirtualFunction.CreateVoid<IntPtr, bool, bool>(Handle,  s_commitSuicideOffset.Value)(Handle, explode, force);
    }

    /// <summary>
    /// Removes a weapon from this pawn's inventory and deletes the weapon entity.
    /// </summary>
    /// <param name="weapon"></param>
    /// <exception cref="InvalidOperationException">The pawn or weapon is not valid, or the pawn has no weapon services</exception>
    public void RemovePlayerItem(CBasePlayerWeapon weapon)
    {
        Guard.IsValidEntity(this);
        Guard.IsValidEntity(weapon);

        // Despite the gamedata key's name, CBasePlayerPawn_RemovePlayerItem is a
        // CPlayer_WeaponServices method on both platforms: it reads m_hActiveWeapon and
        // m_hMyWeapons straight off its first argument and calls virtuals on it. Passing the
        // pawn made it read pawn memory as the weapon list and call unrelated pawn virtuals,
        // which crashed Windows servers and on Linux skipped the inventory cleanup.
        var weaponServices = WeaponServices
            ?? throw new InvalidOperationException("Pawn has no weapon services.");

        VirtualFunctions.CPlayer_WeaponServices_RemovePlayerItemFunc.Invoke(weaponServices, weapon);
    }
}