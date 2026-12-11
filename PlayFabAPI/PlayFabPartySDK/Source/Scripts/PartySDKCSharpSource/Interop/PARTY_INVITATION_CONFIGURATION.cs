using System;
using System.Runtime.InteropServices;
using PlayFab.InteropWrapper.Shared;

namespace PartyCSharpSDK.Interop
{
    //typedef struct PARTY_INVITATION_CONFIGURATION
    //{
    //    _Maybenull_ PartyString identifier;
    //    PARTY_INVITATION_REVOCABILITY revocability;
    //    _Field_range_(0, PARTY_MAX_INVITATION_ENTITY_ID_COUNT) uint32_t entityIdCount;
    //    _Field_size_(entityIdCount) const PartyString* entityIds;
    //} PARTY_INVITATION_CONFIGURATION;
    [StructLayout(LayoutKind.Sequential)]
    internal struct PARTY_INVITATION_CONFIGURATION
    {
        internal readonly InteropUTF8StringPtr identifier;
        internal readonly PARTY_INVITATION_REVOCABILITY revocability;
        internal readonly UInt32 entityIdCount;
        private readonly unsafe InteropUTF8StringPtr* entityIds;

        internal T[] GetEntityIds<T>(Func<InteropUTF8StringPtr,T> ctor) { unsafe { return InteropConverters.PtrToClassArray<T, InteropUTF8StringPtr>((IntPtr)this.entityIds, this.entityIdCount, ctor); } }

        internal PARTY_INVITATION_CONFIGURATION(PartyCSharpSDK.PARTY_INVITATION_CONFIGURATION publicObject, InteropDisposableCollection disposableCollection)
        {
            this.identifier = new InteropUTF8StringPtr(publicObject.Identifier, disposableCollection);
            this.revocability = publicObject.Revocability;
            unsafe
            {
                InteropSizeT size;
                this.entityIds = (InteropUTF8StringPtr*)InteropConverters.ClassArrayToPtr<string, InteropUTF8StringPtr>(
                    publicObject.EntityIds, 
                    (x, d) => new InteropUTF8StringPtr(x, d),
                    disposableCollection,
                    out size);
                this.entityIdCount = size.ToUInt32();
            }
        }
    }
}