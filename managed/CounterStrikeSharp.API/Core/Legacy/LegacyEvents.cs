using System.ComponentModel;
using CounterStrikeSharp.API.Core.Attributes;
using CounterStrikeSharp.API.Modules.Events;

namespace CounterStrikeSharp.API.Core;

// Events that CS2's event files no longer list. Without the class, a plugin with a handler for one of them
// does not load at all. With it the plugin loads, and the handler runs if the game still sends the event.

[EditorBrowsable(EditorBrowsableState.Never)]
[EventName("player_chat")]
public class EventPlayerChat : GameEvent
{
    public EventPlayerChat(IntPtr pointer) : base(pointer){}
    public EventPlayerChat(bool force) : base("player_chat", force){}

    public bool Teamonly
    {
        get => Get<bool>("teamonly");
        set => Set<bool>("teamonly", value);
    }

    public int Userid
    {
        get => Get<int>("userid");
        set => Set<int>("userid", value);
    }

    public string Text
    {
        get => Get<string>("text");
        set => Set<string>("text", value);
    }
}

[EditorBrowsable(EditorBrowsableState.Never)]
[EventName("weapon_outofammo")]
public class EventWeaponOutofammo : GameEvent
{
    public EventWeaponOutofammo(IntPtr pointer) : base(pointer){}
    public EventWeaponOutofammo(bool force) : base("weapon_outofammo", force){}

    public CCSPlayerController? Userid
    {
        get => Get<CCSPlayerController?>("userid");
        set => Set<CCSPlayerController?>("userid", value);
    }
}

[EditorBrowsable(EditorBrowsableState.Never)]
[EventName("bullet_flight_resolution")]
public class EventBulletFlightResolution : GameEvent
{
    public EventBulletFlightResolution(IntPtr pointer) : base(pointer){}
    public EventBulletFlightResolution(bool force) : base("bullet_flight_resolution", force){}

    public int AngX { get => Get<int>("ang_x"); set => Set<int>("ang_x", value); }
    public int AngY { get => Get<int>("ang_y"); set => Set<int>("ang_y", value); }
    public int AngZ { get => Get<int>("ang_z"); set => Set<int>("ang_z", value); }
    public int PosX { get => Get<int>("pos_x"); set => Set<int>("pos_x", value); }
    public int PosY { get => Get<int>("pos_y"); set => Set<int>("pos_y", value); }
    public int PosZ { get => Get<int>("pos_z"); set => Set<int>("pos_z", value); }
    public int StartX { get => Get<int>("start_x"); set => Set<int>("start_x", value); }
    public int StartY { get => Get<int>("start_y"); set => Set<int>("start_y", value); }
    public int StartZ { get => Get<int>("start_z"); set => Set<int>("start_z", value); }

    public CCSPlayerController? Userid
    {
        get => Get<CCSPlayerController?>("userid");
        set => Set<CCSPlayerController?>("userid", value);
    }
}
