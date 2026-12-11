using System.Runtime.InteropServices;
using PlayFab.InteropWrapper.Shared;

namespace PartyCSharpSDK
{
    /// <summary>
    /// Represents a null-terminated UTF-8 char* whose _pointer value_ is marshalled between managed and unmanaged code.
    /// </summary>>
    [StructLayout(LayoutKind.Sequential)]
    public struct UTF8StringPtr
    {
        /// <summary>
        /// Constructor for marshaling a UTF8 char* _to_ managed code.  Requires an existing DisposableCollection to add a buffer to.
        /// </summary>
        public UTF8StringPtr(string str, DisposableCollection disposableCollection)
        {
            this.pointer = new InteropUTF8StringPtr(str, disposableCollection?.Disposables);
        }

        public string GetString()
        {
            return this.pointer.GetString();
        }

        private InteropUTF8StringPtr pointer;
    }
}