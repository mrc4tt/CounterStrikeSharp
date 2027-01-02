using System.Drawing;
using CounterStrikeSharp.API.Modules.Utils;

namespace CounterStrikeSharp.API.Core;

// Valve moved these fields from CCSPlayerPawnBase to CCSPlayerPawn. See LegacyMembers.
public partial class CCSPlayerPawnBase
{
    // The other class with this base is the observer pawn, which has none of the fields.
    private CCSPlayerPawn? PlayerPawn =>
        this as CCSPlayerPawn ?? (DesignerName == "player" ? new CCSPlayerPawn(Handle) : null);

    public ref float get_AllowAutoFollowTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.AllowAutoFollowTime;
        return ref LegacyMembers.Unused<float>();
    }

    public ref int get_ArmorValue()
    {
        if (PlayerPawn is { } pawn) return ref pawn.ArmorValue;
        return ref LegacyMembers.Unused<int>();
    }

    public ref CSPlayerBlockingUseAction_t get_BlockingUseActionInProgress()
    {
        if (PlayerPawn is { } pawn) return ref pawn.BlockingUseActionInProgress;
        return ref LegacyMembers.Unused<CSPlayerBlockingUseAction_t>();
    }

    public CEntityIndex get_BombSiteIndex() => PlayerPawn is { } pawn ? pawn.BombSiteIndex : new CEntityIndex(0);

    public CCSBot? get_Bot() => PlayerPawn is { } pawn ? pawn.Bot : null;

    public ref bool get_BotAllowActive()
    {
        if (PlayerPawn is { } pawn) return ref pawn.BotAllowActive;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_CommittingSuicideOnTeamChange()
    {
        if (PlayerPawn is { } pawn) return ref pawn.CommittingSuicideOnTeamChange;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref ushort get_CurrentEquipmentValue()
    {
        if (PlayerPawn is { } pawn) return ref pawn.CurrentEquipmentValue;
        return ref LegacyMembers.Unused<ushort>();
    }

    public ref float get_DealtDamageToEnemyMostRecentTimestamp()
    {
        if (PlayerPawn is { } pawn) return ref pawn.DealtDamageToEnemyMostRecentTimestamp;
        return ref LegacyMembers.Unused<float>();
    }

    public ref int get_DeathFlags()
    {
        if (PlayerPawn is { } pawn) return ref pawn.DeathFlags;
        return ref LegacyMembers.Unused<int>();
    }

    public Vector get_DeathInfoOrigin() => PlayerPawn is { } pawn ? pawn.DeathInfoOrigin : new Vector(0, 0, 0);

    public ref float get_DeathInfoTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.DeathInfoTime;
        return ref LegacyMembers.Unused<float>();
    }

    public ref uint get_DisplayHistoryBits()
    {
        if (PlayerPawn is { } pawn) return ref pawn.DisplayHistoryBits;
        return ref LegacyMembers.Unused<uint>();
    }

    public ref float get_EmitSoundTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.EmitSoundTime;
        return ref LegacyMembers.Unused<float>();
    }

    public EntitySpottedState_t get_EntitySpottedState() => PlayerPawn is { } pawn ? pawn.EntitySpottedState : throw new InvalidOperationException("Only players have an EntitySpottedState.");

    public QAngle get_EyeAngles() => PlayerPawn is { } pawn ? pawn.EyeAngles : new QAngle(0, 0, 0);

    public ref float get_FlinchStack()
    {
        if (PlayerPawn is { } pawn) return ref pawn.FlinchStack;
        return ref LegacyMembers.Unused<float>();
    }

    public ref ushort get_FreezetimeEndEquipmentValue()
    {
        if (PlayerPawn is { } pawn) return ref pawn.FreezetimeEndEquipmentValue;
        return ref LegacyMembers.Unused<ushort>();
    }

    public ref bool get_GrenadeParametersStashed()
    {
        if (PlayerPawn is { } pawn) return ref pawn.GrenadeParametersStashed;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref float get_GrenadeParameterStashTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.GrenadeParameterStashTime;
        return ref LegacyMembers.Unused<float>();
    }

    public ref bool get_GunGameImmunity()
    {
        if (PlayerPawn is { } pawn) return ref pawn.GunGameImmunity;
        return ref LegacyMembers.Unused<bool>();
    }

    public Color get_GunGameImmunityColor() => PlayerPawn is { } pawn ? pawn.GunGameImmunityColor : default;

    public ref bool get_HasDeathInfo()
    {
        if (PlayerPawn is { } pawn) return ref pawn.HasDeathInfo;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref float get_IgnoreLadderJumpTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.IgnoreLadderJumpTime;
        return ref LegacyMembers.Unused<float>();
    }

    public ref float get_ImmuneToGunGameDamageTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.ImmuneToGunGameDamageTime;
        return ref LegacyMembers.Unused<float>();
    }

    public ref bool get_InBombZoneTrigger()
    {
        if (PlayerPawn is { } pawn) return ref pawn.InBombZoneTrigger;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_InNoDefuseArea()
    {
        if (PlayerPawn is { } pawn) return ref pawn.InNoDefuseArea;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_IsDefusing()
    {
        if (PlayerPawn is { } pawn) return ref pawn.IsDefusing;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_IsGrabbingHostage()
    {
        if (PlayerPawn is { } pawn) return ref pawn.IsGrabbingHostage;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_IsScoped()
    {
        if (PlayerPawn is { } pawn) return ref pawn.IsScoped;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_IsSpawning()
    {
        if (PlayerPawn is { } pawn) return ref pawn.IsSpawning;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_IsWalking()
    {
        if (PlayerPawn is { } pawn) return ref pawn.IsWalking;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_KilledByHeadshot()
    {
        if (PlayerPawn is { } pawn) return ref pawn.KilledByHeadshot;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref float get_LastAttackedTeammate()
    {
        if (PlayerPawn is { } pawn) return ref pawn.LastAttackedTeammate;
        return ref LegacyMembers.Unused<float>();
    }

    public ref float get_LastGivenBombTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.LastGivenBombTime;
        return ref LegacyMembers.Unused<float>();
    }

    public ref float get_LastGivenDefuserTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.LastGivenDefuserTime;
        return ref LegacyMembers.Unused<float>();
    }

    public ref int get_LastHitBox()
    {
        if (PlayerPawn is { } pawn) return ref pawn.LastHitBox;
        return ref LegacyMembers.Unused<int>();
    }

    public CEntityIndex get_LastKillerIndex() => PlayerPawn is { } pawn ? pawn.LastKillerIndex : new CEntityIndex(0);

    public ref int get_LastPickupPriority()
    {
        if (PlayerPawn is { } pawn) return ref pawn.LastPickupPriority;
        return ref LegacyMembers.Unused<int>();
    }

    public ref float get_LastPickupPriorityTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.LastPickupPriorityTime;
        return ref LegacyMembers.Unused<float>();
    }

    public ref int get_LastWeaponFireUsercmd()
    {
        if (PlayerPawn is { } pawn) return ref pawn.LastWeaponFireUsercmd;
        return ref LegacyMembers.Unused<int>();
    }

    public ref float get_MolotovDamageTime()
    {
        if (PlayerPawn is { } pawn) return ref pawn.MolotovDamageTime;
        return ref LegacyMembers.Unused<float>();
    }

    public Span<uint> get_PlayerPatchEconIndices() => PlayerPawn is { } pawn ? pawn.PlayerPatchEconIndices : default;

    public ref bool get_ResetArmorNextSpawn()
    {
        if (PlayerPawn is { } pawn) return ref pawn.ResetArmorNextSpawn;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_ResumeZoom()
    {
        if (PlayerPawn is { } pawn) return ref pawn.ResumeZoom;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref ushort get_RoundStartEquipmentValue()
    {
        if (PlayerPawn is { } pawn) return ref pawn.RoundStartEquipmentValue;
        return ref LegacyMembers.Unused<ushort>();
    }

    public ref int get_ShotsFired()
    {
        if (PlayerPawn is { } pawn) return ref pawn.ShotsFired;
        return ref LegacyMembers.Unused<int>();
    }

    public ref int get_SpotRules()
    {
        if (PlayerPawn is { } pawn) return ref pawn.SpotRules;
        return ref LegacyMembers.Unused<int>();
    }

    public Vector get_StashedGrenadeThrowPosition() => PlayerPawn is { } pawn ? pawn.StashedGrenadeThrowPosition : new Vector(0, 0, 0);

    public QAngle get_StashedShootAngles() => PlayerPawn is { } pawn ? pawn.StashedShootAngles : new QAngle(0, 0, 0);

    public Vector get_StashedVelocity() => PlayerPawn is { } pawn ? pawn.StashedVelocity : new Vector(0, 0, 0);

    public Vector get_TotalBulletForce() => PlayerPawn is { } pawn ? pawn.TotalBulletForce : new Vector(0, 0, 0);

    public ref float get_VelocityModifier()
    {
        if (PlayerPawn is { } pawn) return ref pawn.VelocityModifier;
        return ref LegacyMembers.Unused<float>();
    }

    public ref bool get_WaitForNoAttack()
    {
        if (PlayerPawn is { } pawn) return ref pawn.WaitForNoAttack;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_WasInBombZoneTrigger()
    {
        if (PlayerPawn is { } pawn) return ref pawn.WasInBombZoneTrigger;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref bool get_WasNotKilledNaturally()
    {
        if (PlayerPawn is { } pawn) return ref pawn.WasNotKilledNaturally;
        return ref LegacyMembers.Unused<bool>();
    }

    public ref int get_WhichBombZone()
    {
        if (PlayerPawn is { } pawn) return ref pawn.WhichBombZone;
        return ref LegacyMembers.Unused<int>();
    }

    public void set_GunGameImmunityColor(Color value)
    {
        if (PlayerPawn is { } pawn) pawn.GunGameImmunityColor = value;
    }
}
