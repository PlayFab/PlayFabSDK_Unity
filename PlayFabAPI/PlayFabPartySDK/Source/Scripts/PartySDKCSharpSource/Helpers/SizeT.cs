using System;
using System.Runtime.InteropServices;
using PlayFab.InteropWrapper.Shared;

namespace PartyCSharpSDK
{
    [StructLayout(LayoutKind.Sequential)]
    public struct SizeT
    {
        public bool IsZero { get { return value.IsZero; } }

        public SizeT(Int32 length)
        {
            this.value = new InteropSizeT(length);
        }

        public SizeT(UInt32 length)
        {
            this.value = new InteropSizeT(length);
        }

        public UInt32 ToUInt32()
        {
            return value.ToUInt32();
        }

        public Int32 ToInt32()
        {
            return value.ToInt32();
        }

        private readonly InteropSizeT value;
    }
}