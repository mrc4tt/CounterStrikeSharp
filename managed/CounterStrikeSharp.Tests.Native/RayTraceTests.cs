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
        Assert.True(result.DidHit());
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

        var start = pawn.AbsOrigin!;
        var end = start + new Vector(0, 0, -100);
        var result = Trace.TraceHullShape(start, end, new Vector(0, 0, 0), new Vector(32, 32, 72), ignoreEntity: pawn,
            options: new TraceOptions { InteractsWith = Masks.SolidBrushOnly, InteractsExclude = Contents.Pickup });
        Assert.True(result.DidHit());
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

        var start = pawn.AbsOrigin!;
        var end = start + new Vector(0, 0, -100);
        var result = Trace.TraceEndShape(start, end, ignoreEntity: pawn,
            options: new TraceOptions { InteractsWith = Masks.SolidBrushOnly, InteractsExclude = Contents.Pickup });
        Assert.True(result.DidHit());
        Assert.NotEqual(0ul, (ulong)result.Contents);
        Assert.True(result.Contents.HasFlag(Contents.Solid));
        Assert.True(result.Contents.HasFlag(Contents.StaticLevel));
        Assert.NotEqual(Vector.Zero, result.HitPoint);
        Assert.Equal(RayType_t.RAY_TYPE_LINE, result.RayType);
        Assert.Equal("worldent", result.HitEntity().DesignerName);
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate byte ShouldHitEntityDelegate(nint filter, nint entity);

    // Kept alive for the process: the engine may call through the fake vtable.
    private static readonly ShouldHitEntityDelegate HitEverything = (_, _) => 1;

    // A CTraceFilter and a line Ray_t built by hand, which is what a caller of TraceShapeEx has
    // to do. The filter is the one the core builds for TraceEndShape with no ignored entity
    // (natives_raytrace.cpp BuildFilter), so both traces must agree.
    [Fact]
    public async Task Trace_ShapeEx_MatchesEndShape()
    {
        await InitializeAsync();

        var start = pawn.AbsOrigin! + new Vector(0, 0, 32);
        var end = start + new Vector(0, 0, -200);
        var expected = Trace.TraceEndShape(start, end, ignoreEntity: null,
            options: new TraceOptions { InteractsWith = Masks.SolidBrushOnly });
        Assert.True(expected.DidHit());

        var hitEverything = Marshal.GetFunctionPointerForDelegate(HitEverything);
        var vtable = Marshal.AllocHGlobal(4 * nint.Size);
        var filter = Marshal.AllocHGlobal(80);
        var ray = Marshal.AllocHGlobal(64);
        try
        {
            for (var slot = 0; slot < 4; slot++) Marshal.WriteIntPtr(vtable, slot * nint.Size, hitEverything);

            for (var offset = 0; offset < 80; offset += 8) Marshal.WriteInt64(filter, offset, 0);
            Marshal.WriteIntPtr(filter, 0, vtable);
            Marshal.WriteInt64(filter, 8, (long)(ulong)Masks.SolidBrushOnly); // m_nInteractsWith
            Marshal.WriteInt32(filter, 32, -1); // m_nEntityIdsToIgnore: none
            Marshal.WriteInt32(filter, 36, -1);
            Marshal.WriteInt32(filter, 40, -1); // m_nOwnerIdsToIgnore: none
            Marshal.WriteInt32(filter, 44, -1);
            Marshal.WriteInt16(filter, 48, -1); // m_nHierarchyIds[0]
            Marshal.WriteInt16(filter, 52, -1); // m_nIncludedDetailLayers
            Marshal.WriteByte(filter, 55, 0x0F); // m_nObjectSetMask = RNQUERY_OBJECTS_ALL
            Marshal.WriteByte(filter, 56, 4); // m_nCollisionGroup = COLLISION_GROUP_DEFAULT
            Marshal.WriteByte(filter, 57, 0x49); // hit solid, ignore disabled pairs, m_unk101
            // m_bIterateEntities (58 on Linux, 64 on Windows) stays false: no ShouldHitEntity calls.

            for (var offset = 0; offset < 64; offset += 8) Marshal.WriteInt64(ray, offset, 0); // RAY_TYPE_LINE, no offset

            var actual = Trace.TraceShapeEx(start, end, filter, ray);

            Assert.True(actual.DidHit());
            Assert.Equal(expected.Fraction, actual.Fraction, 4);
            Assert.Equal(expected.EndPos.Z, actual.EndPos.Z, 2);
            Assert.Equal(RayType_t.RAY_TYPE_LINE, actual.RayType);
            Assert.Equal(expected.HitEntity().Handle, actual.HitEntity().Handle);
        }
        finally
        {
            Marshal.FreeHGlobal(ray);
            Marshal.FreeHGlobal(filter);
            Marshal.FreeHGlobal(vtable);
        }
    }

    [Fact]
    public void Trace_ShapeEx_RefusesNullPointers()
    {
        var point = new Vector(0, 0, 0);

        Assert.Throws<ArgumentNullException>(() => Trace.TraceShapeEx(point, point, nint.Zero, 1));
        Assert.Throws<ArgumentNullException>(() => Trace.TraceShapeEx(point, point, 1, nint.Zero));
    }
}
