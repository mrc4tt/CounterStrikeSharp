using System.Collections.Concurrent;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Logging;

namespace CounterStrikeSharp.API.Core;

// Members that older releases had and that plugins compiled back then still ask for.
//
// A compiled plugin looks a property up as the method get_Name on the class it was compiled against, and
// the runtime also searches the base classes. So every member here is a plain method called get_Name or
// set_Name: old plugins bind to it, while new code never sees a property that the game no longer has.
// Fields (VirtualFunctions) cannot be kept this way: the runtime wants the exact type on the exact class.
//
// Two kinds:
//   moved    the value still exists on another class: the method forwards to it.
//   removed  Valve deleted it: reading gives 0 or an empty value, writing does nothing, and the log says
//            so once (Removed). Only members many plugins use; for the rest PluginApiCheck names them.
//
// LegacyMembersTests checks the signatures.
internal static class LegacyMembers
{
    private static class Slot<T> where T : unmanaged
    {
        [ThreadStatic] public static T Value;
    }

    private static readonly ConcurrentDictionary<string, bool> Reported = new();

    /// <summary>A zeroed variable for a by-reference property that has nothing behind it.</summary>
    public static ref T Unused<T>() where T : unmanaged
    {
        Slot<T>.Value = default;
        return ref Slot<T>.Value;
    }

    public static void Removed(string member)
    {
        if (!Reported.TryAdd(member, true)) return;
        var plugin = GameData.RequestingPluginName() ?? "A plugin";
        Application.Instance?.Logger.LogWarning(
            "{Plugin} uses {Member}, which CS2 no longer has. It reads as empty and changing it does nothing", plugin, member);
    }
}

public partial class CBaseEntity
{
    public ref float get_Speed()
    {
        LegacyMembers.Removed("CBaseEntity.Speed (for players, use VelocityModifier)");
        return ref LegacyMembers.Unused<float>();
    }
}

public partial class CCSPlayerController
{
    public string get_ClanName()
    {
        LegacyMembers.Removed("CCSPlayerController.ClanName (use Clan)");
        return "";
    }

    public void set_ClanName(string value) => LegacyMembers.Removed("CCSPlayerController.ClanName (use Clan)");
}

public partial class CCSPlayerPawn
{
    public QAngle get_AimPunchAngle()
    {
        LegacyMembers.Removed("CCSPlayerPawn.AimPunchAngle");
        return new QAngle(0, 0, 0);
    }

    public QAngle get_AimPunchAngleVel()
    {
        LegacyMembers.Removed("CCSPlayerPawn.AimPunchAngleVel");
        return new QAngle(0, 0, 0);
    }
}

public partial class CPlayer_MovementServices_Humanoid
{
    // Every pawn in CS2 has the CCS class.
    public ref bool get_Ducked() => ref new CCSPlayer_MovementServices(Handle).Ducked;

    public ref bool get_Ducking() => ref new CCSPlayer_MovementServices(Handle).Ducking;
}

public partial class CCSPlayer_MovementServices
{
    public ref bool get_OldJumpPressed() => ref LegacyJump.OldJumpPressed;

    public ref float get_JumpPressedTime() => ref LegacyJump.JumpPressedTime;
}
