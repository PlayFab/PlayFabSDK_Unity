using System;
using PlayFab.InteropWrapper.Shared;

namespace PartyCSharpSDK
{
    public class DisposableBuffer : IDisposable
    {
        private readonly InteropDisposableBuffer buffer;

        public DisposableBuffer()
        {
            this.buffer = new InteropDisposableBuffer();
        }

        public DisposableBuffer(Int32 size)
        {
            this.buffer = new InteropDisposableBuffer(size);
        }

        public void Dispose()
        {
            this.buffer.Dispose();
        }

        public IntPtr IntPtr
        {
            get { return this.buffer.IntPtr; }
        }
    }
}