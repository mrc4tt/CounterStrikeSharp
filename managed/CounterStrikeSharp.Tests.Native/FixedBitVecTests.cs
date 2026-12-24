using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Xunit;

namespace NativeTestsPlugin;

// The transmit list (CheckTransmit's TransmitEntities) took an entity or an index. A CHandle
// converts implicitly to both, so Remove(player.Pawn) was ambiguous and did not compile.
public class FixedBitVecTests
{
    [Fact]
    public async Task HandleOverloads_AddressTheHandlesEntity()
    {
        var pawn = (await EnsureAliveBot()).PlayerPawn.Value!;
        var handle = new CHandle<CCSPlayerPawn>(pawn.EntityHandle.Raw);
        // Same index, another serial number: an entity that is gone.
        var stale = new CHandle<CCSPlayerPawn>(pawn.EntityHandle.Raw ^ 0x40000000);

        // A CFixedBitVecBase is one pointer to the bits; 4 KiB covers every edict.
        var bits = Marshal.AllocHGlobal(4096);
        try
        {
            unsafe
            {
                new Span<byte>((void*)bits, 4096).Clear();
                var list = *(CFixedBitVecBase*)&bits;

                Assert.False(list.Contains(handle));

                list.Add(handle);
                Assert.True(list.Contains(handle));
                Assert.True(list.Contains(pawn));
                Assert.True(list.Contains(pawn.Index));
                Assert.False(list.Contains(stale));

                list.Remove(stale);
                Assert.True(list.Contains(pawn));

                list.Remove(handle);
                Assert.False(list.Contains(pawn));

                list.Add(stale);
                Assert.False(list.Contains(pawn));
            }
        }
        finally
        {
            Marshal.FreeHGlobal(bits);
        }
    }
}
