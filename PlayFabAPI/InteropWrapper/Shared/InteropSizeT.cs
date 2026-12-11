using System;
using System.Runtime.InteropServices;

namespace PlayFab.InteropWrapper.Shared
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct InteropSizeT
    {
        private readonly UIntPtr value;

        internal InteropSizeT(int length)
        {
            if (length < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative.");
            }

            this.value = new UIntPtr(Convert.ToUInt64(length));
        }

        internal InteropSizeT(uint length)
        {
            this.value = new UIntPtr(Convert.ToUInt64(length));
        }

        internal bool IsZero
        {
            get
            {
                return this.value == UIntPtr.Zero;
            }
        }

        internal uint ToUInt32()
        {
            return Convert.ToUInt32(this.value.ToUInt64());
        }

        internal int ToInt32()
        {
            return Convert.ToInt32(this.value.ToUInt64());
        }
    }
}
