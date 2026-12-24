using System;
using CounterStrikeSharp.API.Core;

namespace CounterStrikeSharp.API.Modules.Memory.DynamicFunctions;

public class DynamicHook : NativeObject
{
    public DynamicHook(IntPtr pointer) : base(pointer)
    {
    }

    // ToValidDataType is two dictionary probes plus IsAssignableFrom for an entity type, and ran
    // for every parameter or return value a hook handler touched. Resolved once per T; an
    // unsupported T is resolved again on each use so it keeps throwing NotSupportedException.
    private static class DataTypeOf<T>
    {
        private static readonly int? Cached = typeof(T).ToDataTypeOrNull() is { } type ? (int)type : null;

        public static int Value => Cached ?? (int)typeof(T).ToValidDataType();
    }

    public T GetParam<T>(int index)
    {
        return NativeAPI.DynamicHookGetParam<T>(Handle, DataTypeOf<T>.Value, index);
    }

    [Obsolete("Use GetReturn<T>() instead")]
    public T GetReturn<T>(int index)
    {
        return GetReturn<T>();
    }
    
    public T GetReturn<T>()
    {
        return NativeAPI.DynamicHookGetReturn<T>(Handle, DataTypeOf<T>.Value);
    }

    public void SetParam<T>(int index, T value)
    {
        NativeAPI.DynamicHookSetParam(Handle, DataTypeOf<T>.Value, index, value);
    }

    public void SetReturn<T>(T value)
    {
        NativeAPI.DynamicHookSetReturn(Handle, DataTypeOf<T>.Value, value);
    }
}
