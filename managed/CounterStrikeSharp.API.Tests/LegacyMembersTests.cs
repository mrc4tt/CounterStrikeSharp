using System;
using System.Reflection;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Xunit;

namespace CounterStrikeSharp.API.Tests;

/// <summary>
/// Members kept for plugins compiled against older releases. A compiled plugin asks for exactly this class or
/// a base of it, this name and this return type; "ref" is part of the type.
/// </summary>
public class LegacyMembersTests
{
    [Theory]
    [InlineData(typeof(CCSPlayerPawnBase), "get_EyeAngles", typeof(QAngle), false)]
    [InlineData(typeof(CCSPlayerPawnBase), "get_ArmorValue", typeof(int), true)]
    [InlineData(typeof(CCSPlayerPawnBase), "get_IsScoped", typeof(bool), true)]
    [InlineData(typeof(CCSPlayerPawnBase), "get_IsDefusing", typeof(bool), true)]
    [InlineData(typeof(CCSPlayerPawnBase), "get_VelocityModifier", typeof(float), true)]
    [InlineData(typeof(CCSPlayerPawnBase), "get_GunGameImmunity", typeof(bool), true)]
    [InlineData(typeof(CCSPlayerPawnBase), "get_ShotsFired", typeof(int), true)]
    [InlineData(typeof(CCSPlayerPawnBase), "get_Bot", typeof(CCSBot), false)]
    [InlineData(typeof(CPlayer_MovementServices_Humanoid), "get_Ducked", typeof(bool), true)]
    [InlineData(typeof(CPlayer_MovementServices_Humanoid), "get_Ducking", typeof(bool), true)]
    [InlineData(typeof(CCSPlayer_MovementServices), "get_OldJumpPressed", typeof(bool), true)]
    [InlineData(typeof(CCSPlayer_MovementServices), "get_JumpPressedTime", typeof(float), true)]
    [InlineData(typeof(CBaseEntity), "get_Speed", typeof(float), true)]
    [InlineData(typeof(CCSPlayerController), "get_ClanName", typeof(string), false)]
    [InlineData(typeof(CCSPlayerPawn), "get_AimPunchAngle", typeof(QAngle), false)]
    [InlineData(typeof(EventPlayerChat), "get_Text", typeof(string), false)]
    [InlineData(typeof(EventPlayerChat), "get_Userid", typeof(int), false)]
    public void OldPluginsFindTheGetter(Type type, string name, Type returns, bool byRef)
    {
        var method = type.GetMethod(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly, Type.EmptyTypes);
        Assert.Equal(byRef ? returns.MakeByRefType() : returns, method?.ReturnType);
    }

    [Fact]
    public void NewCodeDoesNotSeeThemAsProperties()
    {
        const BindingFlags Declared = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        Assert.Null(typeof(CCSPlayerPawnBase).GetProperty("EyeAngles", Declared));
        Assert.Null(typeof(CBaseEntity).GetProperty("Speed", Declared));
        Assert.Null(typeof(CCSPlayerController).GetProperty("ClanName", Declared));
    }

    [Fact]
    public void UnusedVariableStartsAtZeroEveryTime()
    {
        LegacyMembers.Unused<float>() = 5f;
        Assert.Equal(0f, LegacyMembers.Unused<float>());
    }
}
