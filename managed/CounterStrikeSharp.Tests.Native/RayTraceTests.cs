using System;
using System.Runtime.InteropServices;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Xunit;
using Vector = CounterStrikeSharp.API.Modules.Utils.Vector;

namespace NativeTestsPlugin;

public class RayTraceTests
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

        this.pawn = player.PlayerPawn.Value!;
    }

    // From just above the bot's feet to far below it. 100 units is not always enough: bots move on their own,
    // and one that is in the air, or on a clip brush these masks leave out, has no floor that close.
    private (Vector Start, Vector End) DownToTheFloor()
    {
        var feet = pawn.AbsOrigin!;
        return (feet + new Vector(0, 0, 8), feet + new Vector(0, 0, -8192));
    }

    [Fact]
    public async Task Trace_AABB()
    {
        await InitializeAsync();

        Trace.GetEntityWorldSpaceAABB(pawn, out var mins, out var maxs);

        Assert.NotEqual(0, mins.X);
        Assert.NotEqual(0, mins.Y);
        Assert.NotEqual(0, mins.Z);
        Assert.NotEqual(0, maxs.X);
        Assert.NotEqual(0, maxs.Y);
        Assert.NotEqual(0, maxs.Z);
        // The pawn's own hull: 72 units standing, 54 while the bot ducks. Bots move on their own, so a fixed
        // 72 failed whenever the bot happened to crouch.
        var hull = pawn.Collision;
        Assert.Contains(hull.Maxs.Z - hull.Mins.Z, new[] { 72f, 54f });
        Assert.Equal(hull.Maxs.Z - hull.Mins.Z, maxs.Z - mins.Z, 4);
    }

    [Fact(Skip = "Ignore for now")]
    public async Task Trace_PointContents()
    {
        await InitializeAsync();

        var pos = pawn.AbsOrigin! - new Vector(0, 0, 100);
        var contentsMask = Trace.PointContents(pos, Masks.All);
        Assert.NotEqual(0ul, (ulong)contentsMask);
        Assert.True(contentsMask.HasFlag(Contents.Solid) || contentsMask.HasFlag(Contents.PlayerClip));
    }

    [Fact]
    public async Task Trace_TraceShape()
    {
        await InitializeAsync();

        var start = pawn.AbsOrigin!;
        // Pitch 90 is straight down, onto the floor the bot stands on. A level trace from the feet depends on
        // where the bot spawned: it can run its 8192 units through open space, or end on a clip or a prop.
        var angles = new QAngle(90, 0, 0);
        var result = Trace.TraceShape(start, angles, ignoreEntity: pawn,
            options: new TraceOptions { InteractsWith = Masks.SolidBrushOnly, InteractsExclude = Contents.Pickup });
        Assert.True(result.DidHit(), $"no hit below the bot at {pawn.AbsOrigin}, on ground: {(pawn.Flags & (uint)PlayerFlags.FL_ONGROUND) != 0}");
        Assert.NotEqual(0ul, (ulong)result.Contents);
        Assert.True(result.Contents.HasFlag(Contents.Solid));
        Assert.True(result.Contents.HasFlag(Contents.StaticLevel));
        Assert.NotEqual(Vector.Zero, result.HitPoint);
        Assert.Equal(RayType_t.RAY_TYPE_LINE, result.RayType);
        Assert.Equal("worldent", result.HitEntity().DesignerName);
    }

    [Fact]
    public async Task Trace_HullShape()
    {
        await InitializeAsync();

        var (start, end) = DownToTheFloor();
        var result = Trace.TraceHullShape(start, end, new Vector(0, 0, 0), new Vector(32, 32, 72), ignoreEntity: pawn,
            options: new TraceOptions { InteractsWith = Masks.SolidBrushOnly, InteractsExclude = Contents.Pickup });
        Assert.True(result.DidHit(), $"no hit below the bot at {pawn.AbsOrigin}, on ground: {(pawn.Flags & (uint)PlayerFlags.FL_ONGROUND) != 0}");
        Assert.NotEqual(0ul, (ulong)result.Contents);
        Assert.True(result.Contents.HasFlag(Contents.Solid));
        Assert.True(result.Contents.HasFlag(Contents.StaticLevel));
        Assert.NotEqual(Vector.Zero, result.HitPoint);
        Assert.Equal(RayType_t.RAY_TYPE_HULL, result.RayType);
        Assert.Equal("worldent", result.HitEntity().DesignerName);
    }

    [Fact]
    public async Task Trace_EndShape()
    {
        await InitializeAsync();

        var (start, end) = DownToTheFloor();
        var result = Trace.TraceEndShape(start, end, ignoreEntity: pawn,
            options: new TraceOptions { InteractsWith = Masks.SolidBrushOnly, InteractsExclude = Contents.Pickup });
        Assert.True(result.DidHit(), $"no hit below the bot at {pawn.AbsOrigin}, on ground: {(pawn.Flags & (uint)PlayerFlags.FL_ONGROUND) != 0}");
        Assert.NotEqual(0ul, (ulong)result.Contents);
        Assert.True(result.Contents.HasFlag(Contents.Solid));
        Assert.True(result.Contents.HasFlag(Contents.StaticLevel));
        Assert.NotEqual(Vector.Zero, result.HitPoint);
        Assert.Equal(RayType_t.RAY_TYPE_LINE, result.RayType);
        Assert.Equal("worldent", result.HitEntity().DesignerName);
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate byte ShouldHitEntityDelegate(nint filter, nint entity);

    private static int shouldHitCalls;
    private static byte shouldHitAnswer = 1;

    // Kept alive for the process: the engine calls through the fake vtable.
    private static readonly ShouldHitEntityDelegate ShouldHitEntity = (_, _) =>
    {
        shouldHitCalls++;
        return shouldHitAnswer;
    };

    // A CTraceFilter and a Ray_t built by hand, which is what a caller of TraceShapeEx has to do.
    // The filter is the one the core builds with no ignored entity (natives_raytrace.cpp
    // BuildFilter), so a trace through it must agree with the core overloads.
    private sealed class HandBuiltTrace : IDisposable
    {
        public readonly nint Filter = Marshal.AllocHGlobal(80);
        public readonly nint Ray = Marshal.AllocHGlobal(64);
        private readonly nint vtable = Marshal.AllocHGlobal(4 * nint.Size);

        public HandBuiltTrace(Contents interactsWith, bool iterateEntities)
        {
            // Itanium: two destructor slots, then ShouldHitEntity. MSVC: one, then ShouldHitEntity.
            // The engine never destroys the filter, so every slot can be the callback.
            var callback = Marshal.GetFunctionPointerForDelegate(ShouldHitEntity);
            for (var slot = 0; slot < 4; slot++) Marshal.WriteIntPtr(vtable, slot * nint.Size, callback);

            for (var offset = 0; offset < 80; offset += 8) Marshal.WriteInt64(Filter, offset, 0);
            Marshal.WriteIntPtr(Filter, 0, vtable);
            Marshal.WriteInt64(Filter, 8, (long)(ulong)interactsWith); // m_nInteractsWith
            Marshal.WriteInt32(Filter, 32, -1); // m_nEntityIdsToIgnore: none
            Marshal.WriteInt32(Filter, 36, -1);
            Marshal.WriteInt32(Filter, 40, -1); // m_nOwnerIdsToIgnore: none
            Marshal.WriteInt32(Filter, 44, -1);
            Marshal.WriteInt16(Filter, 48, -1); // m_nHierarchyIds[0]
            Marshal.WriteInt16(Filter, 52, -1); // m_nIncludedDetailLayers
            Marshal.WriteByte(Filter, 55, 0x0F); // m_nObjectSetMask = RNQUERY_OBJECTS_ALL
            Marshal.WriteByte(Filter, 56, 4); // m_nCollisionGroup = COLLISION_GROUP_DEFAULT
            Marshal.WriteByte(Filter, 57, 0x49); // hit solid, ignore disabled pairs, m_unk101
            // m_bIterateEntities: 58 on Linux (in the base's tail padding), 64 on Windows.
            Marshal.WriteByte(Filter, OperatingSystem.IsWindows() ? 64 : 58, (byte)(iterateEntities ? 1 : 0));

            for (var offset = 0; offset < 64; offset += 8) Marshal.WriteInt64(Ray, offset, 0); // RAY_TYPE_LINE
        }

        // Ray_t: the shape union at 0, m_eType at 40.
        public void MakeHull(Vector mins, Vector maxs)
        {
            var values = new[] { mins.X, mins.Y, mins.Z, maxs.X, maxs.Y, maxs.Z };
            for (var i = 0; i < values.Length; i++) Marshal.WriteInt32(Ray, i * 4, BitConverter.SingleToInt32Bits(values[i]));
            Marshal.WriteByte(Ray, 40, (byte)RayType_t.RAY_TYPE_HULL);
        }

        public void Dispose()
        {
            Marshal.FreeHGlobal(Ray);
            Marshal.FreeHGlobal(Filter);
            Marshal.FreeHGlobal(vtable);
        }
    }

    [Fact]
    public async Task Trace_ShapeEx_MatchesEndShape()
    {
        await InitializeAsync();

        var (start, end) = DownToTheFloor();
        var expected = Trace.TraceEndShape(start, end, ignoreEntity: null,
            options: new TraceOptions { InteractsWith = Masks.SolidBrushOnly });
        Assert.True(expected.DidHit());

        using var built = new HandBuiltTrace(Masks.SolidBrushOnly, iterateEntities: false);
        var actual = Trace.TraceShapeEx(start, end, built.Filter, built.Ray);

        Assert.True(actual.DidHit());
        Assert.Equal(expected.Fraction, actual.Fraction, 4);
        Assert.Equal(expected.EndPos.Z, actual.EndPos.Z, 2);
        Assert.Equal(RayType_t.RAY_TYPE_LINE, actual.RayType);
        Assert.Equal(expected.HitEntity().Handle, actual.HitEntity().Handle);
    }

    [Fact]
    public async Task Trace_ShapeEx_HullMatchesHullShape()
    {
        await InitializeAsync();

        var (start, end) = DownToTheFloor();
        var mins = new Vector(-8, -8, 0);
        var maxs = new Vector(8, 8, 16);
        var expected = Trace.TraceHullShape(start, end, mins, maxs, ignoreEntity: null,
            options: new TraceOptions { InteractsWith = Masks.SolidBrushOnly });
        Assert.True(expected.DidHit());

        using var built = new HandBuiltTrace(Masks.SolidBrushOnly, iterateEntities: false);
        built.MakeHull(mins, maxs);
        var actual = Trace.TraceShapeEx(start, end, built.Filter, built.Ray);

        Assert.Equal(RayType_t.RAY_TYPE_HULL, actual.RayType);
        Assert.Equal(expected.Fraction, actual.Fraction, 4);
        Assert.Equal(expected.EndPos.Z, actual.EndPos.Z, 2);
        Assert.Equal(expected.HitEntity().Handle, actual.HitEntity().Handle);
    }

    // With m_bIterateEntities set the engine asks the filter's ShouldHitEntity about every entity
    // on the way: the caller's own vtable is really used, and its answer decides the hit.
    [Fact]
    public async Task Trace_ShapeEx_AsksTheCallersFilter()
    {
        await InitializeAsync();

        // Straight down through the bot, from above its head to below its feet.
        var start = pawn.AbsOrigin! + new Vector(0, 0, 80);
        var end = pawn.AbsOrigin! + new Vector(0, 0, -64);

        using var built = new HandBuiltTrace(Masks.Solid, iterateEntities: true);

        shouldHitCalls = 0;
        shouldHitAnswer = 1;
        var accepted = Trace.TraceShapeEx(start, end, built.Filter, built.Ray);
        var acceptedCalls = shouldHitCalls;

        shouldHitCalls = 0;
        shouldHitAnswer = 0;
        var refused = Trace.TraceShapeEx(start, end, built.Filter, built.Ray);
        var refusedCalls = shouldHitCalls;
        shouldHitAnswer = 1;

        Assert.True(acceptedCalls > 0, "ShouldHitEntity was never called with the filter accepting");
        Assert.True(refusedCalls > 0, "ShouldHitEntity was never called with the filter refusing");
        Assert.True(accepted.DidHit());
        Assert.Equal(pawn.Handle, accepted.HitEntity().Handle);
        Assert.NotEqual(pawn.Handle, refused.HitEntity().Handle);
    }

    [Fact]
    public void Trace_ShapeEx_RefusesNullPointers()
    {
        var point = new Vector(0, 0, 0);

        Assert.Throws<ArgumentNullException>(() => Trace.TraceShapeEx(point, point, nint.Zero, 1));
        Assert.Throws<ArgumentNullException>(() => Trace.TraceShapeEx(point, point, 1, nint.Zero));
    }
}
