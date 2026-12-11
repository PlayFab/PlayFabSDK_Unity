using System;
using System.Runtime.InteropServices;

namespace PlayFab.InteropWrapper.Shared
{
    internal sealed class InteropDisposableBuffer : IDisposable
    {
        internal InteropDisposableBuffer()
        {
            this.IntPtr = IntPtr.Zero;
            GC.SuppressFinalize(this);
        }

        internal InteropDisposableBuffer(int size)
        {
            this.IntPtr = Marshal.AllocHGlobal(size);
        }

        ~InteropDisposableBuffer()
        {
            this.Free();
        }

        internal IntPtr IntPtr { get; private set; }

        public void Dispose()
        {
            this.Free();
            GC.SuppressFinalize(this);
        }

        private void Free()
        {
            if (this.IntPtr != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(this.IntPtr);
                this.IntPtr = IntPtr.Zero;
            }
        }
    }
}
