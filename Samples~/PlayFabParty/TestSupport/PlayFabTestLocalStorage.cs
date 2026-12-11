#if (UNITY_SWITCH2 || UNITY_OUNCE) && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using PlayFab.Interop;

namespace PlayFab.Tests
{
    public static unsafe class PlayFabTestLocalStorage
    {
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int ReadHandler(IntPtr context, IntPtr key, XAsyncBlock* async);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int WriteHandler(IntPtr context, IntPtr key, ulong size, IntPtr data, XAsyncBlock* async);

        private static readonly Dictionary<string, byte[]> cache = new Dictionary<string, byte[]>();
        private static readonly ReadHandler read = Read;
        private static readonly WriteHandler write = Write;
        private static readonly ReadHandler clear = Clear;
        private static readonly XAsyncProvider provider = ProvideResult;
        private const int MaximumBytes = 16 * 1024 * 1024;
        private const int MaximumKeys = 128;
        private const int StorageFull = unchecked((int)0x80070070);
        private static int storedBytes;
        private static bool installed;

        public static void Install()
        {
            if (installed) return;
            var hooks = new PFLocalStorageHooks
            {
                read = (IntPtr*)Marshal.GetFunctionPointerForDelegate(read),
                write = (IntPtr*)Marshal.GetFunctionPointerForDelegate(write),
                clear = (IntPtr*)Marshal.GetFunctionPointerForDelegate(clear)
            };
            int result = Methods.PFPlatformLocalStorageSetHandlers(&hooks);
            if (result < 0)
                throw new InvalidOperationException($"Registering test local-storage handlers failed: 0x{result:X8}");
            installed = true;
        }

        [AOT.MonoPInvokeCallback(typeof(ReadHandler))]
        private static int Read(IntPtr context, IntPtr key, XAsyncBlock* async)
        {
            try
            {
                return Complete(async, () =>
                {
                    lock (cache)
                    {
                        return cache.TryGetValue(Marshal.PtrToStringUTF8(key), out byte[] bytes)
                            ? bytes : Array.Empty<byte>();
                    }
                });
            }
            catch (Exception exception) { return exception.HResult; }
        }

        [AOT.MonoPInvokeCallback(typeof(WriteHandler))]
        private static int Write(IntPtr context, IntPtr key, ulong size, IntPtr data, XAsyncBlock* async)
        {
            try
            {
                return Complete(async, () =>
                {
                    int count = checked((int)size);
                    string name = Marshal.PtrToStringUTF8(key);
                    lock (cache)
                    {
                        cache.TryGetValue(name, out byte[] previous);
                        int offset = previous?.Length ?? 0;
                        if (count > MaximumBytes - storedBytes || (previous == null && cache.Count >= MaximumKeys))
                            throw new System.IO.IOException("SDK local-storage cache is full.", StorageFull);
                        byte[] bytes = new byte[checked(offset + count)];
                        if (previous != null) Buffer.BlockCopy(previous, 0, bytes, 0, offset);
                        if (count != 0) Marshal.Copy(data, bytes, offset, count);
                        // SDK writes append, matching the native generic storage provider.
                        cache[name] = bytes;
                        storedBytes += count;
                    }
                    return Array.Empty<byte>();
                });
            }
            catch (Exception exception) { return exception.HResult; }
        }

        [AOT.MonoPInvokeCallback(typeof(ReadHandler))]
        private static int Clear(IntPtr context, IntPtr key, XAsyncBlock* async)
        {
            try
            {
                return Complete(async, () =>
                {
                    lock (cache)
                    {
                        string name = Marshal.PtrToStringUTF8(key);
                        if (cache.TryGetValue(name, out byte[] bytes))
                        {
                            storedBytes -= bytes.Length;
                            cache.Remove(name);
                        }
                    }
                    return Array.Empty<byte>();
                });
            }
            catch (Exception exception) { return exception.HResult; }
        }

        private static int Complete(XAsyncBlock* async, Func<byte[]> operation)
        {
            GCHandle handle = GCHandle.Alloc(Array.Empty<byte>());
            int result;
            try
            {
                result = Methods.XAsyncBegin(async, (void*)GCHandle.ToIntPtr(handle), null, null, provider);
            }
            catch
            {
                handle.Free();
                throw;
            }
            if (result < 0)
            {
                handle.Free();
                return result;
            }
            byte[] bytes;
            try
            {
                bytes = operation();
                handle.Target = bytes;
            }
            catch (Exception exception)
            {
                Methods.XAsyncComplete(async, exception.HResult, 0);
                return 0;
            }
            Methods.XAsyncComplete(async, 0, (ulong)bytes.Length);
            return 0;
        }

        [AOT.MonoPInvokeCallback(typeof(XAsyncProvider))]
        private static int ProvideResult(XAsyncOp op, XAsyncProviderData* data)
        {
            try
            {
                if (op == XAsyncOp.Cleanup)
                {
                    GCHandle.FromIntPtr((IntPtr)data->context).Free();
                }
                else if (op == XAsyncOp.GetResult)
                {
                    byte[] bytes = (byte[])GCHandle.FromIntPtr((IntPtr)data->context).Target;
                    if (bytes.Length != 0) Marshal.Copy(bytes, 0, (IntPtr)data->buffer, bytes.Length);
                }
                return 0;
            }
            catch (Exception exception) { return exception.HResult; }
        }
    }
}
#endif
