using FastGenericNew;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CounterStrikeSharp.API.Modules.Memory;
using CounterStrikeSharp.API.Modules.Utils;

namespace CounterStrikeSharp.API.Core;

public partial class NetworkedVector<T> : NativeObject, IReadOnlyCollection<T>
{
    public NetworkedVector(IntPtr pointer) : base(pointer)
    {
    }

    public unsafe uint Size => Unsafe.Read<uint>((void*)Handle);

    // The engine object is a CUtlVector<CEntityHandle>: int m_Size at +0, T* m_pMemory at +8.
    // Count and the indexer read it directly. Each used to be a ScriptContext native, so walking
    // a player's MyWeapons cost two native transitions per weapon, plus a reflection check.
    private const int MemoryOffset = 8;

    private static readonly bool IsHandleVector =
        typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(CHandle<>);

    public unsafe int Count
    {
        get
        {
            var vector = Handle;
            return vector == IntPtr.Zero ? NativeAPI.GetNetworkVectorSize(vector) : *(int*)vector;
        }
    }

    public unsafe T this[int index]
    {
        get
        {
            if (!IsHandleVector)
            {
                throw new NotSupportedException("Networked vectors currently only support CHandle<T>");
            }

            var vector = Handle;
            if (vector == IntPtr.Zero) return FastNew.CreateInstance<T, IntPtr>(NativeAPI.GetNetworkVectorElementAt(vector, index));

            // The native read had no bounds check and returned a pointer into whatever follows.
            if ((uint)index >= (uint)(*(int*)vector)) throw new ArgumentOutOfRangeException(nameof(index));

            var elements = *(IntPtr*)(vector + MemoryOffset);
            return FastNew.CreateInstance<T, IntPtr>(elements + index * sizeof(uint));
        }
    }

    public void RemoveAll()
    {
        NativeAPI.RemoveAllNetworkVectorElements(Handle);
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < Count; i++)
        {
            yield return this[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
