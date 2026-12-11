using System;
using System.Runtime.InteropServices;

namespace PlayFab.InteropWrapper.Shared
{
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct InteropUTF8StringPtr
    {
        private IntPtr pointer;

        internal InteropUTF8StringPtr(string str, InteropDisposableCollection disposableCollection)
        {
            if (str == null)
            {
                this.pointer = IntPtr.Zero;
            }
            else
            {
                byte[] utf8Bytes = InteropConverters.StringToNullTerminatedUTF8ByteArray(str);
                InteropDisposableBuffer buffer = disposableCollection.Add(new InteropDisposableBuffer(utf8Bytes.Length));
                Marshal.Copy(source: utf8Bytes, startIndex: 0, destination: buffer.IntPtr, length: utf8Bytes.Length);
                this.pointer = buffer.IntPtr;
            }
        }

        internal sbyte* Pointer
        {
            get
            {
                return (sbyte*)this.pointer.ToPointer();
            }
        }

        internal string GetString()
        {
            if (this.pointer == IntPtr.Zero)
            {
                return null;
            }

            return InteropConverters.PtrToStringUTF8(this.pointer);
        }
    }
}
