namespace PlayFab.Multiplayer
{
    using System;
    using PlayFab.InteropWrapper.Shared;

    public class DisposableBuffer : IDisposable
    {
        private readonly InteropDisposableBuffer buffer;

        public DisposableBuffer()
        {
            this.buffer = new InteropDisposableBuffer();
        }

        public DisposableBuffer(int size)
        {
            this.buffer = new InteropDisposableBuffer(size);
        }

        internal DisposableBuffer(InteropDisposableBuffer buffer)
        {
            this.buffer = buffer;
        }

        public IntPtr IntPtr
        {
            get { return this.buffer.IntPtr; }
        }

        public void Dispose()
        {
            this.buffer.Dispose();
        }
    }
}