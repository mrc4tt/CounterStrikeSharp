using System.Runtime.InteropServices;
using CounterStrikeSharp.API.Core;

namespace CounterStrikeSharp.API.Tests;

// The primitive fast paths in ScriptContext.Push / GetResult must produce exactly the bytes and values
// the general Marshal.StructureToPtr / PtrToStructure path did, since natives read them as raw slots.
public class ScriptContextPrimitiveTests
{
    private enum IntEnum { A = -3, B = 7 }
    private enum ByteEnum : byte { A = 200 }
    private enum ULongEnum : ulong { A = ulong.MaxValue - 1 }
    private enum ShortEnum : short { A = -2 }

    public static IEnumerable<object[]> Values()
    {
        yield return new object[] { (IntPtr)0x1234_5678_9ABC };
        yield return new object[] { -42 };
        yield return new object[] { 0xFFFF_FFF0u };
        yield return new object[] { 3.5f };
        yield return new object[] { -1.25 };
        yield return new object[] { true };
        yield return new object[] { false };
        yield return new object[] { long.MinValue + 5 };
        yield return new object[] { ulong.MaxValue - 9 };
        yield return new object[] { (short)-7 };
        yield return new object[] { (ushort)65000 };
        yield return new object[] { (byte)250 };
        yield return new object[] { (sbyte)-100 };
        yield return new object[] { IntEnum.A };
        yield return new object[] { IntEnum.B };
        yield return new object[] { ByteEnum.A };
        yield return new object[] { ULongEnum.A };
        yield return new object[] { ShortEnum.A };
    }

    private static unsafe byte[] ReferenceSlot(object value)
    {
        // The pre-fast-path behaviour: enums converted to their underlying type, then StructureToPtr
        // into a zeroed 8-byte slot.
        if (value.GetType().IsEnum)
            value = Convert.ChangeType(value, value.GetType().GetEnumUnderlyingType());
        var slot = new byte[8];
        fixed (byte* p = slot)
            Marshal.StructureToPtr(value, (IntPtr)p, false);
        return slot;
    }

    [Theory]
    [MemberData(nameof(Values))]
    public unsafe void PushWritesTheSameBytesAsStructureToPtr(object value)
    {
        var context = new ScriptContext();
        context.Push(value);

        Assert.Equal(1, context.m_extContext.numArguments);
        var actual = new byte[8];
        fixed (fxScriptContext* cxt = &context.m_extContext)
            new ReadOnlySpan<byte>(cxt->functionData, 8).CopyTo(actual);

        Assert.Equal(ReferenceSlot(value), actual);
    }

    [Theory]
    [MemberData(nameof(Values))]
    [InlineData(HookResult.Continue)]
    [InlineData(HookResult.Changed)]
    [InlineData(HookResult.Handled)]
    [InlineData(HookResult.Stop)]
    public unsafe void SetResultWritesTheSameBytesAsStructureToPtr(object value)
    {
        var context = new ScriptContext();
        var actual = new byte[8];
        fixed (fxScriptContext* cxt = &context.m_extContext)
        {
            // A stale result must not leak into the bytes a narrow value leaves untouched.
            *(ulong*)cxt->result = ulong.MaxValue;
            context.SetResult(value, cxt);
            new ReadOnlySpan<byte>(cxt->result, 8).CopyTo(actual);
        }

        Assert.Equal(ReferenceSlot(value), actual);
    }

    [Fact]
    public void CrashLabelIsLaidOutLikeAnEntryWithoutItsTimeStamp()
    {
        // css_crash_context.h: plugin[48] at 8, kind[16] at 56, detail[184] at 72 of a 256-byte entry.
        var label = CrashRecorder.EncodeLabel("MyPlugin", "listener", "MyPlugin.OnTick");

        Assert.Equal(248, label.Length);
        Assert.Equal("MyPlugin", ReadCString(label, 0, 48));
        Assert.Equal("listener", ReadCString(label, 48, 16));
        Assert.Equal("MyPlugin.OnTick", ReadCString(label, 64, 184));

        // Too long: truncated to fit, still NUL-terminated inside its own field.
        var longLabel = CrashRecorder.EncodeLabel(new string('p', 100), new string('k', 100), new string('d', 500));
        Assert.Equal(new string('p', 47), ReadCString(longLabel, 0, 48));
        Assert.Equal(new string('k', 15), ReadCString(longLabel, 48, 16));
        Assert.Equal(new string('d', 183), ReadCString(longLabel, 64, 184));
    }

    private static string ReadCString(byte[] buffer, int offset, int size)
    {
        var field = buffer.AsSpan(offset, size);
        var end = field.IndexOf((byte)0);
        Assert.True(end >= 0, "field is not NUL-terminated");
        return System.Text.Encoding.UTF8.GetString(field[..end]);
    }

    [Theory]
    [MemberData(nameof(Values))]
    public unsafe void GetResultReadsTheSameValueAsPtrToStructure(object value)
    {
        if (value.GetType().IsEnum) return; // enums take the unchanged Enum.ToObject path

        var slot = ReferenceSlot(value);
        var context = new ScriptContext();
        fixed (byte* p = slot)
        {
            var expected = Marshal.PtrToStructure((IntPtr)p, value.GetType());
            var actual = context.GetResult(value.GetType(), p);
            Assert.Equal(expected, actual);
        }
    }

    [Fact]
    public unsafe void GetResultReadsANullableValueTypeAsItsUnderlyingType()
    {
        var context = new ScriptContext();
        var slot = stackalloc byte[8];
        *(long*)slot = 0;
        *(int*)slot = -42;

        Assert.Equal(-42, context.GetResult(typeof(int?), slot));

        *(long*)slot = 0x1234_5678_9ABC;
        Assert.Equal((IntPtr)0x1234_5678_9ABC, context.GetResult(typeof(IntPtr?), slot));
    }

    // fxScriptContext is exactly what native allocates: the string result used to be written 8 bytes
    // past its end, with the result slot left untouched.
    [Fact]
    public unsafe void SetResultStringWritesThePointerIntoTheResultSlot()
    {
        var block = (byte*)NativeMemory.AllocZeroed((nuint)(sizeof(fxScriptContext) + 8));
        try
        {
            var guard = (ulong*)(block + sizeof(fxScriptContext));
            *guard = 0xDEAD_BEEF_CAFE_F00D;

            var native = (fxScriptContext*)block;
            var context = new ScriptContext(native) { IsCallbackContext = true };
            context.SetResultString(native, "héllo");

            Assert.Equal(0xDEAD_BEEF_CAFE_F00D, *guard);
            var pointer = *(IntPtr*)native->result;
            Assert.NotEqual(IntPtr.Zero, pointer);
            Assert.Equal("héllo", Marshal.PtrToStringUTF8(pointer));
        }
        finally
        {
            NativeMemory.Free(block);
        }
    }
}

// A callback's arguments are decoded by a reader built once per parameter. It must return what
// GetArgument(type, index) returns for every type a handler can declare.
public class ScriptContextArgumentReaderTests
{
    private enum IntEnum { A = -3, B = 7 }

    private sealed class Wrapper : NativeObject
    {
        public Wrapper(IntPtr pointer) : base(pointer) { }
    }

    private abstract class AbstractWrapper : NativeObject
    {
        protected AbstractWrapper(IntPtr pointer) : base(pointer) { }
    }

    public static IEnumerable<object[]> Cases()
    {
        yield return new object[] { typeof(IntPtr), (IntPtr)0x1234_5678_9ABC };
        yield return new object[] { typeof(IntPtr?), (IntPtr)0x1234 };
        yield return new object[] { typeof(int), -42 };
        yield return new object[] { typeof(int?), 17 };
        yield return new object[] { typeof(uint), 0xFFFF_FFF0u };
        yield return new object[] { typeof(float), 3.5f };
        yield return new object[] { typeof(double), -1.25 };
        yield return new object[] { typeof(bool), true };
        yield return new object[] { typeof(bool), false };
        yield return new object[] { typeof(long), long.MinValue + 5 };
        yield return new object[] { typeof(ulong), ulong.MaxValue - 9 };
        yield return new object[] { typeof(IntEnum), IntEnum.B };
        yield return new object[] { typeof(short), (short)-7 };
        yield return new object[] { typeof(System.Drawing.Color), System.Drawing.Color.FromArgb(10, 20, 30, 40) };
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void ReaderMatchesGetArgument(Type type, object value)
    {
        var context = new ScriptContext();
        context.Push(0); // slot 0 is something else: the reader must honour the index
        context.Push(value);

        var expected = context.GetArgument(type, 1);
        var actual = context.ReadArgument(ScriptContext.CreateArgumentReader(type), 1);

        Assert.Equal(expected, actual);
        Assert.Equal(expected.GetType(), actual.GetType());
    }

    [Fact]
    public void ReaderBuildsNativeObjectWrappers()
    {
        var context = new ScriptContext();
        context.Push((IntPtr)0x4242);

        var expected = Assert.IsType<Wrapper>(context.GetArgument(typeof(Wrapper), 0));
        var actual = Assert.IsType<Wrapper>(context.ReadArgument(ScriptContext.CreateArgumentReader(typeof(Wrapper)), 0));

        Assert.Equal((IntPtr)0x4242, actual.Handle);
        Assert.Equal(expected.Handle, actual.Handle);
        Assert.NotSame(expected, actual);
    }

    [Fact]
    public void ReaderForATypeThatCannotBeBuiltFailsOnTheCallNotOnCreation()
    {
        var context = new ScriptContext();
        context.Push((IntPtr)0x4242);

        var reader = ScriptContext.CreateArgumentReader(typeof(AbstractWrapper)); // must not throw
        Assert.ThrowsAny<Exception>(() => context.GetArgument(typeof(AbstractWrapper), 0));
        Assert.ThrowsAny<Exception>(() => context.ReadArgument(reader, 0));
    }

    [Fact]
    public void ReaderReadsStrings()
    {
        var context = new ScriptContext();
        context.PushString("héllo");
        context.PushString(null);

        Assert.Equal("héllo", context.ReadArgument(ScriptContext.CreateArgumentReader(typeof(string)), 0));
        Assert.Null(context.ReadArgument(ScriptContext.CreateArgumentReader(typeof(string)), 1));
        context.GlobalCleanUp();
    }
}
