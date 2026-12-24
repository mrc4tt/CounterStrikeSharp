using System.Runtime.InteropServices;
using CounterStrikeSharp.API.Core;

namespace CounterStrikeSharp.API.Tests;

// String arguments of the per-thread GlobalScriptContext go into a pinned arena instead of one
// AllocHGlobal each. What must hold: the bytes native reads are the same, a string stays valid
// until the outermost Invoke returns (also across nested native calls), and anything that does not
// fit still works through the heap path.
public class ScriptContextStringArenaTests
{
    private static unsafe IntPtr Argument(ScriptContext context, int index)
    {
        fixed (fxScriptContext* cxt = &context.m_extContext)
            return *(IntPtr*)(&cxt->functionData[8 * index]);
    }

    private static ScriptContext FreshGlobal()
    {
        var context = ScriptContext.GlobalScriptContext;
        context.isCleanupLocked = false;
        context.GlobalCleanUp();
        context.Reset();
        return context;
    }

    [Fact]
    public void StringsAreEncodedBackToBackAndNulTerminated()
    {
        var context = FreshGlobal();
        context.PushString("sv_cheats");
        context.PushString("");
        context.PushString("héllo wörld ✓");
        context.PushString(null);

        var first = Argument(context, 0);
        var second = Argument(context, 1);
        var third = Argument(context, 2);

        Assert.True(context.IsInStringArena(first));
        Assert.True(context.IsInStringArena(second));
        Assert.True(context.IsInStringArena(third));
        Assert.Equal(IntPtr.Zero, Argument(context, 3));

        Assert.Equal("sv_cheats", Marshal.PtrToStringUTF8(first));
        Assert.Equal("", Marshal.PtrToStringUTF8(second));
        Assert.Equal("héllo wörld ✓", Marshal.PtrToStringUTF8(third));

        // Tight packing: the next string starts right after the previous terminator.
        Assert.Equal(first + "sv_cheats".Length + 1, second);
        Assert.Equal(second + 1, third);

        context.GlobalCleanUp();
    }

    [Fact]
    public void CleanupRewindsTheArena()
    {
        var context = FreshGlobal();
        context.PushString("first call");
        var first = Argument(context, 0);

        context.GlobalCleanUp();
        context.Reset();
        context.PushString("second call");

        Assert.Equal(first, Argument(context, 0));
        Assert.Equal("second call", Marshal.PtrToStringUTF8(Argument(context, 0)));
        context.GlobalCleanUp();
    }

    [Fact]
    public void NestedCallsDoNotDisturbTheOuterCallsStrings()
    {
        // Outer native is running (cleanup locked); a handler it called back into calls more
        // natives on the same context. Their Invoke must not free or overwrite the outer strings.
        var context = FreshGlobal();
        context.PushString("outer argument");
        var outer = Argument(context, 0);
        context.isCleanupLocked = true;
        try
        {
            for (var i = 0; i < 100; i++)
            {
                context.Reset();
                context.PushString($"nested {i}");
                Assert.NotEqual(outer, Argument(context, 0));
                Assert.Equal($"nested {i}", Marshal.PtrToStringUTF8(Argument(context, 0)));
                // A nested Invoke() does no cleanup while the outer one holds the lock.
            }

            Assert.Equal("outer argument", Marshal.PtrToStringUTF8(outer));
        }
        finally
        {
            context.isCleanupLocked = false;
            context.GlobalCleanUp();
        }
    }

    [Fact]
    public void AStringThatDoesNotFitUsesTheHeap()
    {
        var context = FreshGlobal();
        var big = new string('x', ScriptContext.StringArenaSize);
        context.PushString("small");
        context.PushString(big);
        context.PushString("after");

        Assert.True(context.IsInStringArena(Argument(context, 0)));
        Assert.False(context.IsInStringArena(Argument(context, 1)));
        Assert.True(context.IsInStringArena(Argument(context, 2)));
        Assert.Equal(big, Marshal.PtrToStringUTF8(Argument(context, 1)));
        Assert.Equal("after", Marshal.PtrToStringUTF8(Argument(context, 2)));

        context.GlobalCleanUp(); // frees the heap string
    }

    [Fact]
    public void AFullArenaFallsBackToTheHeapUntilCleanup()
    {
        var context = FreshGlobal();
        context.isCleanupLocked = true;
        try
        {
            var chunk = new string('y', 500);
            var sawHeap = false;
            for (var i = 0; i < 40; i++)
            {
                context.Reset();
                context.PushString(chunk);
                var pointer = Argument(context, 0);
                Assert.Equal(chunk, Marshal.PtrToStringUTF8(pointer));
                if (!context.IsInStringArena(pointer)) sawHeap = true;
                else Assert.False(sawHeap, "the arena was used again before cleanup rewound it");
            }

            Assert.True(sawHeap);
        }
        finally
        {
            context.isCleanupLocked = false;
            context.GlobalCleanUp();
        }

        context.Reset();
        context.PushString("fits again");
        Assert.True(context.IsInStringArena(Argument(context, 0)));
        context.GlobalCleanUp();
    }

    [Fact]
    public void OtherContextsKeepUsingTheHeap()
    {
        var context = new ScriptContext();
        context.PushString("not the global context");

        var pointer = Argument(context, 0);
        Assert.False(context.IsInStringArena(pointer));
        Assert.False(ScriptContext.GlobalScriptContext.IsInStringArena(pointer));
        Assert.Equal("not the global context", Marshal.PtrToStringUTF8(pointer));
        context.GlobalCleanUp();
    }
}
