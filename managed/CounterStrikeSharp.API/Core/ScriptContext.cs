/*
 * Copyright (c) 2014 Bas Timmer/NTAuthority et al.
 *
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 *
 * The above copyright notice and this permission notice shall be included in
 * all copies or substantial portions of the Software.
 *
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
 * THE SOFTWARE.
 *
 * This file has been modified from its original form for use in this program
 * under GNU Lesser General Public License, version 2.
 */

using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;
using CounterStrikeSharp.API.Modules.Utils;
using FastGenericNew;

namespace CounterStrikeSharp.API.Core
{
    public class NativeException : Exception
    {
        public NativeException(string message) : base(message)
        {
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    [Serializable]
    public unsafe struct fxScriptContext
    {
        public int numArguments;
        public int numResults;
        public int hasError;

        public ulong nativeIdentifier;
        public fixed byte functionData[8 * 32];
        public fixed byte result[8];
    }

    public class ScriptContext
    {
        [ThreadStatic] private static ScriptContext _globalScriptContext = null!;

        public static ScriptContext GlobalScriptContext
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _globalScriptContext ?? InitGlobalScriptContext(); }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static ScriptContext InitGlobalScriptContext()
        {
            _globalScriptContext = new ScriptContext { m_stringArena = GC.AllocateUninitializedArray<byte>(StringArenaSize, pinned: true) };
            return _globalScriptContext;
        }

        public unsafe ScriptContext()
        {
        }

        // Native-to-managed callbacks used to allocate a ScriptContext each, and the object embeds the
        // 300-byte fxScriptContext: ~4 MB/min of gen0 garbage on an idle 20-bot server, more with every
        // listener, event and timer. FunctionReference.Dispatch reuses contexts for handlers that cannot
        // keep them, from a per-thread stack indexed by callback nesting depth, so a callback raised
        // while another is running (an event fired by a native the outer handler called) gets its own.
        [ThreadStatic] private static ScriptContext?[]? t_callbackContexts;
        [ThreadStatic] private static int t_callbackDepth;

        internal static unsafe ScriptContext RentCallbackContext(fxScriptContext* context)
        {
            var pool = t_callbackContexts ??= new ScriptContext?[8];
            var depth = t_callbackDepth++;
            // Callback contexts: a string result is freed by the next callback, not queued (SetResultString).
            if (depth >= pool.Length) return new ScriptContext(context) { IsCallbackContext = true };

            var scriptContext = pool[depth];
            if (scriptContext == null)
                pool[depth] = scriptContext = new ScriptContext(context) { IsCallbackContext = true };
            else
                scriptContext.m_extContext = *context;

            return scriptContext;
        }

        internal static void ReturnCallbackContext(ScriptContext scriptContext)
        {
            var depth = --t_callbackDepth;
            var pool = t_callbackContexts;
            if (pool == null || depth >= pool.Length || !ReferenceEquals(pool[depth], scriptContext)) return;

            // A context that took ownership of unmanaged strings keeps them for its own cleanup, as a
            // fresh context per callback did; it is not handed to the next callback.
            if (scriptContext.ms_finalizers is { IsEmpty: false } || scriptContext.isCleanupLocked)
                pool[depth] = null;
        }


        public unsafe ScriptContext(fxScriptContext* context)
        {
            m_extContext = *context;
        }

        // String arguments of the per-thread GlobalScriptContext are encoded into this pinned
        // buffer instead of one AllocHGlobal each. Every native that takes a name (event fields,
        // convars, schema by name, chat) paid a malloc, a ConcurrentQueue round trip, a lock and
        // a free per string. Same lifetime as before: a string stays valid until the outermost
        // Invoke() on this context returns (GlobalCleanUp), so a native that calls back into
        // managed code, whose handler calls further natives, still sees its own arguments: the
        // nested pushes land behind them and nothing is rewound until the outer call is back.
        // A string that does not fit takes the AllocHGlobal path below, as do all other contexts.
        internal const int StringArenaSize = 8192;
        private byte[]? m_stringArena;
        private int m_stringArenaUsed;

        // For tests.
        internal unsafe bool IsInStringArena(IntPtr pointer)
        {
            var arena = m_stringArena;
            if (arena == null) return false;
            var start = (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(arena));
            return (byte*)pointer >= start && (byte*)pointer < start + arena.Length;
        }

        // Every native-to-managed callback creates a context, but most marshal no
        // strings. Allocate cleanup storage only when an unmanaged string is owned.
        private ConcurrentQueue<IntPtr>? ms_finalizers;

        // Lazy: only the slow cleanup path below locks, but every native-to-managed callback
        // creates a context, and an eager `new object()` was one extra allocation per dispatch.
        private object? ms_lock;

        internal object Lock => LazyInitializer.EnsureInitialized(ref ms_lock);

        internal fxScriptContext m_extContext = new fxScriptContext();

        internal bool isCleanupLocked = false;

        // Set for the context a native-to-managed callback dispatches with. Its finalizer queue is
        // never drained (GlobalCleanUp runs from Invoke, which callbacks never call), so a string
        // result allocated into it leaked once per call. See SetResultString.
        internal bool IsCallbackContext { get; init; }

        // The string the last callback on this thread returned. Native reads a callback's result
        // right after Execute returns, before the next callback on the same thread can set one
        // (a nested callback runs before the outer one sets its result), so the previous buffer
        // is freed when the next one is made.
        [ThreadStatic] private static IntPtr t_lastCallbackResultString;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SecuritySafeCritical]
        public void Reset()
        {
            InternalReset();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SecurityCritical]
        private void InternalReset()
        {
            m_extContext.numArguments = 0;
            m_extContext.numResults = 0;
            m_extContext.hasError = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SecuritySafeCritical]
        public void Invoke()
        {
            if (!isCleanupLocked)
            {
                isCleanupLocked = true;
                InvokeNativeInternal();
                GlobalCleanUp();
                isCleanupLocked = false;
                return;
            }

            InvokeNativeInternal();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SecurityCritical]
        private void InvokeNativeInternal()
        {
            unsafe
            {
                fixed (fxScriptContext* cxt = &m_extContext)
                {
                    Helpers.InvokeNative(new IntPtr(cxt));
                }
            }
        }

        public unsafe byte[] GetBytes()
        {
            fixed (fxScriptContext* context = &m_extContext)
            {
                byte[] arr = new byte[8 * 32];
                Marshal.Copy((IntPtr)context->functionData, arr, 0, 8 * 32);

                return arr;
            }
        }

        public unsafe IntPtr GetContextUnderlyingAddress()
        {
            fixed (fxScriptContext* context = &m_extContext)
            {
                return (IntPtr)context;
            }
        }

        [SecuritySafeCritical]
        public void Push(object? arg)
        {
            PushInternal(arg);
        }

        [SecuritySafeCritical]
        public unsafe void SetResult(object arg, fxScriptContext* cxt)
        {
            SetResultInternal(cxt, arg);
        }

        [SecurityCritical]
        private unsafe void PushInternal(object? arg)
        {
            fixed (fxScriptContext* context = &m_extContext)
            {
                Push(context, arg);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SecurityCritical]
        public unsafe void SetIdentifier(ulong arg)
        {
            fixed (fxScriptContext* context = &m_extContext)
            {
                context->nativeIdentifier = arg;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe void CheckErrors()
        {
            if (m_extContext.hasError != 0)
            {
                string error = GetResult<string>();
                Reset();
                throw new NativeException(error);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void PushRaw<T>(fxScriptContext* context, T value) where T : unmanaged
        {
            byte* slot = &context->functionData[8 * context->numArguments];
            *(long*)slot = 0;
            *(T*)slot = value;
            context->numArguments++;
        }

        // Writes the common primitive types straight into the argument slot, with the same bytes
        // Marshal.StructureToPtr produced (bool as a 4-byte BOOL), but without the reflection,
        // Marshal.SizeOf and enum Convert.ChangeType of the general path. Returns false for
        // anything else (strings, char, structs, native objects...).
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe bool TryPushPrimitive(fxScriptContext* context, object arg)
        {
            switch (arg)
            {
                case IntPtr p: PushRaw(context, p); return true;
                case int i: PushRaw(context, i); return true;
                case uint u: PushRaw(context, u); return true;
                case float f: PushRaw(context, f); return true;
                case bool b: PushRaw(context, b ? 1 : 0); return true;
                case long l: PushRaw(context, l); return true;
                case ulong ul: PushRaw(context, ul); return true;
                case double d: PushRaw(context, d); return true;
                case UIntPtr up: PushRaw(context, up); return true;
                case short sh: PushRaw(context, sh); return true;
                case ushort ush: PushRaw(context, ush); return true;
                case byte by: PushRaw(context, by); return true;
                case sbyte sb: PushRaw(context, sb); return true;
                case Enum:
                    switch (Type.GetTypeCode(arg.GetType()))
                    {
                        case TypeCode.Int32: PushRaw(context, (int)arg); return true;
                        case TypeCode.UInt32: PushRaw(context, (uint)arg); return true;
                        case TypeCode.Int64: PushRaw(context, (long)arg); return true;
                        case TypeCode.UInt64: PushRaw(context, (ulong)arg); return true;
                        case TypeCode.Int16: PushRaw(context, (short)arg); return true;
                        case TypeCode.UInt16: PushRaw(context, (ushort)arg); return true;
                        case TypeCode.Byte: PushRaw(context, (byte)arg); return true;
                        case TypeCode.SByte: PushRaw(context, (sbyte)arg); return true;
                    }
                    return false;
                default:
                    return false;
            }
        }

        [SecurityCritical]
        internal unsafe void Push(fxScriptContext* context, object? arg)
        {
            if (arg == null)
            {
                arg = 0;
            }

            if (TryPushPrimitive(context, arg))
            {
                return;
            }

            if (arg.GetType().IsEnum)
            {
                arg = Convert.ChangeType(arg, arg.GetType().GetEnumUnderlyingType());
            }

            if (arg is string)
            {
                var str = (string)Convert.ChangeType(arg, typeof(string));
                PushString(context, str);

                return;
            }
            else if (arg is InputArgument ia)
            {
                Push(context, ia.Value);

                return;
            }
            else if (arg is Color color)
            {
                Push(context, ColorMarshaler.Pack(color));

                return;
            }
            else if (arg is IMarshalToNative marshalToNative)
            {
                foreach (var value in marshalToNative.GetNativeObject())
                {
                    Push(context, value);
                }

                return;
            }
            else if (arg is NativeObject nativeObject)
            {
                Push(context, (InputArgument)nativeObject);
                return;
            }
            else if (arg is NativeEntity nativeValue)
            {
                Push(context, (InputArgument)nativeValue);
                return;
            }

            if (Marshal.SizeOf(arg.GetType()) <= 8)
            {
                PushUnsafe(context, arg);
            }

            context->numArguments++;
        }

        [SecurityCritical]
        internal unsafe void SetResultInternal(fxScriptContext* context, object arg)
        {
            if (arg == null)
            {
                arg = 0;
            }

            // A callback's return value (HookResult, bool, int, ...) is by far the common case:
            // write it straight into the result slot instead of Convert.ChangeType +
            // Marshal.SizeOf + Marshal.StructureToPtr, which ran on every dispatch.
            if (TrySetResultPrimitive(context, arg))
            {
                return;
            }

            if (arg.GetType().IsEnum)
            {
                arg = Convert.ChangeType(arg, arg.GetType().GetEnumUnderlyingType());
            }

            if (arg is string)
            {
                var str = (string)Convert.ChangeType(arg, typeof(string));
                SetResultString(context, str);

                return;
            }
            else if (arg is InputArgument ia)
            {
                SetResultInternal(context, ia.Value);

                return;
            }
            else if (arg is Color color)
            {
                SetResultInternal(context, ColorMarshaler.Pack(color));

                return;
            }

            if (Marshal.SizeOf(arg.GetType()) <= 8)
            {
                SetResultUnsafe(context, arg);
            }
        }

        /// <summary>
        /// Writes a value into the result slot without boxing or Marshal.StructureToPtr.
        /// The slot is zeroed first, so a value narrower than 8 bytes reads the same as before.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static unsafe void SetResultRaw<T>(fxScriptContext* cxt, T value) where T : unmanaged
        {
            *(long*)(&cxt->result[0]) = 0;
            *(T*)(&cxt->result[0]) = value;
        }

        // Mirrors TryPushPrimitive. bool is written as a 4-byte 1/0, which is what
        // Marshal.StructureToPtr produced for a boxed bool.
        private static unsafe bool TrySetResultPrimitive(fxScriptContext* context, object arg)
        {
            switch (arg)
            {
                case HookResult hookResult: SetResultRaw(context, (int)hookResult); return true;
                case IntPtr p: SetResultRaw(context, p); return true;
                case int i: SetResultRaw(context, i); return true;
                case uint u: SetResultRaw(context, u); return true;
                case float f: SetResultRaw(context, f); return true;
                case bool b: SetResultRaw(context, b ? 1 : 0); return true;
                case long l: SetResultRaw(context, l); return true;
                case ulong ul: SetResultRaw(context, ul); return true;
                case double d: SetResultRaw(context, d); return true;
                case UIntPtr up: SetResultRaw(context, up); return true;
                case short sh: SetResultRaw(context, sh); return true;
                case ushort ush: SetResultRaw(context, ush); return true;
                case byte by: SetResultRaw(context, by); return true;
                case sbyte sb: SetResultRaw(context, sb); return true;
                case Enum:
                    switch (Type.GetTypeCode(arg.GetType()))
                    {
                        case TypeCode.Int32: SetResultRaw(context, (int)arg); return true;
                        case TypeCode.UInt32: SetResultRaw(context, (uint)arg); return true;
                        case TypeCode.Int64: SetResultRaw(context, (long)arg); return true;
                        case TypeCode.UInt64: SetResultRaw(context, (ulong)arg); return true;
                        case TypeCode.Int16: SetResultRaw(context, (short)arg); return true;
                        case TypeCode.UInt16: SetResultRaw(context, (ushort)arg); return true;
                        case TypeCode.Byte: SetResultRaw(context, (byte)arg); return true;
                        case TypeCode.SByte: SetResultRaw(context, (sbyte)arg); return true;
                    }

                    return false;
                default:
                    return false;
            }
        }

        [SecurityCritical]
        internal unsafe void PushUnsafe(fxScriptContext* cxt, object arg)
        {
            *(long*)(&cxt->functionData[8 * cxt->numArguments]) = 0;
            Marshal.StructureToPtr(arg, new IntPtr(cxt->functionData + (8 * cxt->numArguments)), true);
        }

        /// <summary>
        /// Pushes a primitive/unmanaged value directly into the context's function
        /// data buffer without boxing or Marshal.StructureToPtr overhead.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe void PushPrimitive<T>(T value) where T : unmanaged
        {
            fixed (fxScriptContext* cxt = &m_extContext)
            {
                *(long*)(&cxt->functionData[8 * cxt->numArguments]) = 0;
                *(T*)(&cxt->functionData[8 * cxt->numArguments]) = value;
                cxt->numArguments++;
            }
        }

        [SecurityCritical]
        internal unsafe void SetResultUnsafe(fxScriptContext* cxt, object arg)
        {
            *(long*)(&cxt->result[0]) = 0;
            Marshal.StructureToPtr(arg, new IntPtr(cxt->result), true);
        }

        [SecurityCritical]
        internal unsafe void PushString(string? str)
        {
            fixed (fxScriptContext* cxt = &m_extContext)
            {
                PushString(cxt, str);
            }
        }

        [SecurityCritical]
        internal unsafe void PushString(fxScriptContext* cxt, string? str)
        {
            if (str == null)
            {
                *(IntPtr*)(&cxt->functionData[8 * cxt->numArguments]) = IntPtr.Zero;
                cxt->numArguments++;
                return;
            }

            int maxBytes = Encoding.UTF8.GetMaxByteCount(str.Length);

            var arena = m_stringArena;
            if (arena != null && maxBytes + 1 <= arena.Length - m_stringArenaUsed)
            {
                // Pinned array: the address is stable for the array's lifetime.
                var start = (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(arena)) + m_stringArenaUsed;
                int length = Encoding.UTF8.GetBytes(str, new Span<byte>(start, maxBytes));
                start[length] = 0;
                m_stringArenaUsed += length + 1;

                *(IntPtr*)(&cxt->functionData[8 * cxt->numArguments]) = (IntPtr)start;
                cxt->numArguments++;
                return;
            }

            var ptr = Marshal.AllocHGlobal(maxBytes + 1);

            var dest = new Span<byte>((void*)ptr, maxBytes + 1);
            int written = Encoding.UTF8.GetBytes(str, dest);
            dest[written] = 0;

            LazyInitializer.EnsureInitialized(ref ms_finalizers).Enqueue(ptr);

            *(IntPtr*)(&cxt->functionData[8 * cxt->numArguments]) = ptr;
            cxt->numArguments++;
        }

        [SecurityCritical]
        internal unsafe void SetResultString(fxScriptContext* cxt, string str)
        {
            if (str == null)
            {
                *(IntPtr*)(&cxt->result[0]) = IntPtr.Zero;
                return;
            }

            int maxBytes = Encoding.UTF8.GetMaxByteCount(str.Length);
            var ptr = Marshal.AllocHGlobal(maxBytes + 1);

            var dest = new Span<byte>((void*)ptr, maxBytes + 1);
            int written = Encoding.UTF8.GetBytes(str, dest);
            dest[written] = 0;

            if (IsCallbackContext)
            {
                var previous = t_lastCallbackResultString;
                t_lastCallbackResultString = ptr;
                if (previous != IntPtr.Zero) Marshal.FreeHGlobal(previous);
            }
            else
            {
                LazyInitializer.EnsureInitialized(ref ms_finalizers).Enqueue(ptr);
            }

            // result is the last 8 bytes of fxNativeContext. This wrote at result[8], past the end of
            // the struct, and left the real result slot unset.
            *(IntPtr*)(&cxt->result[0]) = ptr;
        }

        [SecuritySafeCritical]
        public T GetArgument<T>(int index)
        {
            return (T)GetArgument(typeof(T), index);
        }

        /// <summary>
        /// Reads one argument slot as a fixed type. Built once per callback parameter by
        /// <see cref="CreateArgumentReader"/>, so a dispatch does not walk GetResult's chain of
        /// type tests (and, for an entity or event argument, IsAssignableFrom plus a weak-table
        /// lookup for the wrapper factory) for every argument of every event, hook and listener.
        /// </summary>
        internal unsafe delegate object ArgumentReader(ScriptContext context, byte* slot);

        /// <summary>A reader that returns exactly what <c>GetArgument(type, index)</c> returns.</summary>
        internal static unsafe ArgumentReader CreateArgumentReader(Type type)
        {
            var declared = type;
            type = Nullable.GetUnderlyingType(type) ?? type;

            if (type == typeof(IntPtr)) return static (_, slot) => *(IntPtr*)slot;
            if (type == typeof(int)) return static (_, slot) => *(int*)slot;
            if (type == typeof(uint)) return static (_, slot) => *(uint*)slot;
            if (type == typeof(float)) return static (_, slot) => *(float*)slot;
            if (type == typeof(bool)) return static (_, slot) => *(int*)slot != 0;
            if (type == typeof(long)) return static (_, slot) => *(long*)slot;
            if (type == typeof(ulong)) return static (_, slot) => *(ulong*)slot;
            if (type == typeof(double)) return static (_, slot) => *(double*)slot;

            if (type != typeof(string) && typeof(NativeObject).IsAssignableFrom(type))
            {
                // The factory is held by the reader, which lives as long as the callback that owns
                // it: the plugin's own FunctionReference, dropped when the plugin unloads.
                // A type the factory cannot be built for (abstract, no IntPtr constructor) keeps
                // failing where it did before: on the call, not on registration.
                Func<IntPtr, object>? factory = null;
                try
                {
                    factory = NativeObjectFactory(type);
                }
                catch (Exception)
                {
                }

                if (factory != null) return (_, slot) => factory(*(IntPtr*)slot);
            }

            // Strings, Color, CEntityHandle, enums, small structs: the general path, unchanged.
            return (context, slot) => context.GetResult(declared, slot);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal unsafe object ReadArgument(ArgumentReader reader, int index)
        {
            fixed (fxScriptContext* cxt = &m_extContext)
            {
                return reader(this, &cxt->functionData[index * 8]);
            }
        }

        [SecuritySafeCritical]
        public object GetArgument(Type type, int index)
        {
            return GetArgumentHelper(type, index);
        }

        [SecurityCritical]
        internal unsafe object GetArgument(fxScriptContext* cxt, Type type, int index)
        {
            return GetArgumentHelper(cxt, type, index);
        }

        [SecurityCritical]
        private unsafe object GetArgumentHelper(Type type, int index)
        {
            fixed (fxScriptContext* cxt = &m_extContext)
            {
                return GetArgumentHelper(cxt, type, index);
            }
        }

        [SecurityCritical]
        private unsafe object GetArgumentHelper(fxScriptContext* context, Type type, int index)
        {
            return GetResult(type, &context->functionData[index * 8]);
        }

        [SecuritySafeCritical]
        public T GetResult<T>()
        {
            return (T)GetResult(typeof(T));
        }

        [SecuritySafeCritical]
        public object GetResult(Type type)
        {
            return GetResultHelper(type);
        }

        [SecurityCritical]
        internal unsafe object GetResult(fxScriptContext* cxt, Type type)
        {
            return GetResultHelper(cxt, type);
        }

        [SecurityCritical]
        private unsafe object GetResultHelper(Type type)
        {
            fixed (fxScriptContext* cxt = &m_extContext)
            {
                return GetResultHelper(cxt, type);
            }
        }

        [SecurityCritical]
        private unsafe object GetResultHelper(fxScriptContext* context, Type type)
        {
            return GetResult(type, &context->result[0]);
        }

        [SecurityCritical]
        // Returns can legitimately be null (null string ptr, type==object, unhandled
        // size). The public GetResult/GetResult<T> contract is non-null, so the null
        // paths are asserted with null!/! rather than widening the signature.
        internal unsafe object GetResult(Type type, byte* ptr)
        {
            // Common primitive results without Marshal.PtrToStructure. Same values it returned:
            // bool reads the 4-byte BOOL the marshaller used.
            // A nullable value type (int?, IntPtr?) is accepted as an argument type, so read it as its
            // underlying type here too; Marshal.SizeOf below throws for a generic type.
            type = Nullable.GetUnderlyingType(type) ?? type;
            if (type == typeof(IntPtr)) return *(IntPtr*)ptr;
            if (type == typeof(int)) return *(int*)ptr;
            if (type == typeof(uint)) return *(uint*)ptr;
            if (type == typeof(float)) return *(float*)ptr;
            if (type == typeof(bool)) return *(int*)ptr != 0;
            if (type == typeof(long)) return *(long*)ptr;
            if (type == typeof(ulong)) return *(ulong*)ptr;
            if (type == typeof(double)) return *(double*)ptr;

            if (type == typeof(string))
            {
                var nativeUtf8 = *(byte**)ptr;

                if (nativeUtf8 == null)
                {
                    return null!;
                }

                return Marshal.PtrToStringUTF8((IntPtr)nativeUtf8)!;
            }

            if (typeof(NativeObject).IsAssignableFrom(type))
            {
                var pointer = (IntPtr)GetResult(typeof(IntPtr), ptr);
                return NativeObjectFactory(type)(pointer);
            }

            // Color maps to DATA_TYPE_UINT (DataType.cs), so natives, virtual functions and hook
            // params hand back the packed value itself, not a pointer to it.
            if (type == typeof(Color))
            {
                return ColorMarshaler.Unpack((uint)GetResult(typeof(uint), ptr));
            }

            // this one only works if the 'Raw'/uint is passed
            // maybe do this with a marshaler?!
            if (type == typeof(CEntityHandle))
            {
                return new CEntityHandle((uint)GetResult(typeof(uint), ptr));
            }

            if (type == typeof(object))
            {
                return null!;
            }

            if (type.IsEnum)
            {
                return Enum.ToObject(type, GetResult(type.GetEnumUnderlyingType(), ptr));
            }

            if (Marshal.SizeOf(type) <= 8)
            {
                return GetResultInternal(type, ptr);
            }

            return null!;
        }

        // Compiled `new T(IntPtr)` per NativeObject type. Every event handler argument (GameEvent,
        // entities) came through Activator.CreateInstance(type, ptr): reflection lookup plus an
        // object[] on each argument of each event. ConditionalWeakTable so a type from a plugin's
        // collectible ALC is not pinned by this cache after the plugin unloads.
        private static readonly ConditionalWeakTable<Type, Func<IntPtr, object>> NativeObjectFactories = new();

        private static Func<IntPtr, object> NativeObjectFactory(Type type)
        {
            return NativeObjectFactories.GetValue(type, static t =>
            {
                var ctor = t.GetConstructor(new[] { typeof(IntPtr) });
                if (ctor == null)
                    return pointer => Activator.CreateInstance(t, pointer)!; // keeps the old error for odd types

                var parameter = System.Linq.Expressions.Expression.Parameter(typeof(IntPtr), "pointer");
                var body = System.Linq.Expressions.Expression.Convert(
                    System.Linq.Expressions.Expression.New(ctor, parameter), typeof(object));
                return System.Linq.Expressions.Expression.Lambda<Func<IntPtr, object>>(body, parameter).Compile();
            });
        }

        [SecurityCritical]
        private unsafe object GetResultInternal(Type type, byte* ptr)
        {
            var obj = Marshal.PtrToStructure(new IntPtr(ptr), type);
            return obj!;
        }

        [SecurityCritical]
        internal unsafe string GetResultString()
        {
            fixed (fxScriptContext* cxt = &m_extContext)
            {
                var nativeUtf8 = *(byte**)(&cxt->result[0]);

                if (nativeUtf8 == null)
                {
                    return null!;
                }

                return Marshal.PtrToStringUTF8((IntPtr)nativeUtf8)!;
            }
        }

        /// <summary>
        /// Reads a primitive/unmanaged result directly from the context's result
        /// buffer without Marshal.PtrToStructure or boxing overhead.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe T GetResultPrimitive<T>() where T : unmanaged
        {
            fixed (fxScriptContext* cxt = &m_extContext)
            {
                return *(T*)(&cxt->result[0]);
            }
        }

        // Generic Push(object) without the box: the typeof(T) checks fold away per instantiation, so a
        // primitive argument compiles to one slot write. Bytes match TryPushPrimitive (bool as a 4-byte
        // BOOL). Reference types reach Push(object) unboxed; other value types (enums, Color, structs)
        // still take the boxing path, unchanged.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void PushArg<T>(T arg)
        {
            if (typeof(T) == typeof(IntPtr)) PushPrimitive(Unsafe.As<T, IntPtr>(ref arg));
            else if (typeof(T) == typeof(int)) PushPrimitive(Unsafe.As<T, int>(ref arg));
            else if (typeof(T) == typeof(uint)) PushPrimitive(Unsafe.As<T, uint>(ref arg));
            else if (typeof(T) == typeof(float)) PushPrimitive(Unsafe.As<T, float>(ref arg));
            else if (typeof(T) == typeof(bool)) PushPrimitive(Unsafe.As<T, bool>(ref arg) ? 1 : 0);
            else if (typeof(T) == typeof(long)) PushPrimitive(Unsafe.As<T, long>(ref arg));
            else if (typeof(T) == typeof(ulong)) PushPrimitive(Unsafe.As<T, ulong>(ref arg));
            else if (typeof(T) == typeof(double)) PushPrimitive(Unsafe.As<T, double>(ref arg));
            else if (typeof(T) == typeof(UIntPtr)) PushPrimitive(Unsafe.As<T, UIntPtr>(ref arg));
            else if (typeof(T) == typeof(short)) PushPrimitive(Unsafe.As<T, short>(ref arg));
            else if (typeof(T) == typeof(ushort)) PushPrimitive(Unsafe.As<T, ushort>(ref arg));
            else if (typeof(T) == typeof(byte)) PushPrimitive(Unsafe.As<T, byte>(ref arg));
            else if (typeof(T) == typeof(sbyte)) PushPrimitive(Unsafe.As<T, sbyte>(ref arg));
            else Push(arg);
        }

        // Generic (T)GetResult(typeof(T)) without the box, for the primitives GetResult(Type, byte*)
        // reads directly. Anything else goes through it unchanged.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal T GetResultArg<T>()
        {
            if (typeof(T) == typeof(IntPtr)) { var v = GetResultPrimitive<IntPtr>(); return Unsafe.As<IntPtr, T>(ref v); }
            if (typeof(T) == typeof(int)) { var v = GetResultPrimitive<int>(); return Unsafe.As<int, T>(ref v); }
            if (typeof(T) == typeof(uint)) { var v = GetResultPrimitive<uint>(); return Unsafe.As<uint, T>(ref v); }
            if (typeof(T) == typeof(float)) { var v = GetResultPrimitive<float>(); return Unsafe.As<float, T>(ref v); }
            if (typeof(T) == typeof(bool)) { var v = GetResultPrimitive<int>() != 0; return Unsafe.As<bool, T>(ref v); }
            if (typeof(T) == typeof(long)) { var v = GetResultPrimitive<long>(); return Unsafe.As<long, T>(ref v); }
            if (typeof(T) == typeof(ulong)) { var v = GetResultPrimitive<ulong>(); return Unsafe.As<ulong, T>(ref v); }
            if (typeof(T) == typeof(double)) { var v = GetResultPrimitive<double>(); return Unsafe.As<double, T>(ref v); }
            return (T)GetResult(typeof(T));
        }

        /// <summary>
        /// Reads a pointer result from the context and creates a NativeObject-derived
        /// instance using FastGenericNew. Avoids Activator.CreateInstance overhead.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe T GetResultNativeObject<T>()
        {
            fixed (fxScriptContext* cxt = &m_extContext)
            {
                var pointer = *(IntPtr*)(&cxt->result[0]);
                return FastNew.CreateInstance<T, IntPtr>(pointer);
            }
        }


        [SecurityCritical]
        internal unsafe string ErrorHandler(byte* error)
        {
            if (error != null)
            {
                var errorStart = error;
                int length = 0;

                for (var p = errorStart; *p != 0; p++)
                {
                    length++;
                }

                return Encoding.UTF8.GetString(errorStart, length);
            }

            return "Native invocation failed.";
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void GlobalCleanUp()
        {
            m_stringArenaUsed = 0;

            var finalizers = ms_finalizers;
            if (finalizers != null && !finalizers.IsEmpty)
            {
                GlobalCleanUpSlow(finalizers);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GlobalCleanUpSlow(ConcurrentQueue<IntPtr> finalizers)
        {
            lock (Lock)
            {
                while (finalizers.TryDequeue(out var ptr))
                {
                    Marshal.FreeHGlobal(ptr);
                }
            }
        }

        public override string ToString()
        {
            return $"ScriptContext{{numArgs={m_extContext.numArguments}}}";
        }
    }
}
