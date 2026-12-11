namespace PlayFab
{
    using System.Runtime.InteropServices;
    using PlayFab.InteropWrapper.Shared;

    /// <summary>
    /// Represents a null-terminated UTF-8 char* whose _pointer value_ is marshalled between managed and unmanaged code.
    /// </summary>>
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct UTF8StringPtr
    {
        private InteropUTF8StringPtr pointer;

        /// <summary>
        /// Constructor for marshaling a UTF8 char* _to_ managed code.  Requires an existing DisposableCollection to add a buffer to.
        /// </summary>
        public UTF8StringPtr(string str, DisposableCollection disposableCollection)
        {
            this.pointer = new InteropUTF8StringPtr(str, disposableCollection?.Disposables);
        }

        public sbyte* Pointer
        {
            get
            {
                return this.pointer.Pointer;
            }
        }

        public string GetString()
        {
            return this.pointer.GetString();
        }

        internal static byte[] StringToNullTerminatedUTF8ByteArray(string str)
        {
            return InteropConverters.StringToNullTerminatedUTF8ByteArray(str);
        }
    }
}