namespace PlayFab
{
    using System.Runtime.InteropServices;
    using PlayFab.InteropWrapper.Shared;

    [StructLayout(LayoutKind.Sequential)]
    public struct SizeT
    {
        private readonly InteropSizeT value;

        public SizeT(int length)
        {
            this.value = new InteropSizeT(length);
        }

        public SizeT(uint length)
        {
            this.value = new InteropSizeT(length);
        }

        public bool IsZero
        {
            get
            {
                return this.value.IsZero;
            }
        }

        public uint ToUInt32()
        {
            return this.value.ToUInt32();
        }

        public int ToInt32()
        {
            return this.value.ToInt32();
        }
    }
}