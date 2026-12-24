using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

namespace CounterStrikeSharp.API.Tests;

// CHandle<T> converts implicitly to T and to uint, so a handle passed to the transmit list was
// ambiguous between the entity and the index overloads and did not compile. This file compiling
// is the test: the lambdas are never run (resolving a handle needs a server).
public class FixedBitVecOverloadTests
{
    [Fact]
    public void HandleArgumentsResolveToTheHandleOverloads()
    {
        var handle = new CHandle<CCSPlayerPawn>(0xFFFFFFFF);

        Action add = () => default(CFixedBitVecBase).Add(handle);
        Action remove = () => default(CFixedBitVecBase).Remove(handle);
        Func<bool> contains = () => default(CFixedBitVecBase).Contains(handle);

        Assert.NotNull(add);
        Assert.NotNull(remove);
        Assert.NotNull(contains);
    }
}
