namespace PlayFab.Interop
{
    public unsafe partial struct PFAccountManagementGetPlayFabIDsFromServerCustomIDsRequest
    {
        [NativeTypeName("const char *const *")]
        public sbyte** serverCustomIds;

        [NativeTypeName("uint32_t")]
        public uint serverCustomIdsCount;
    }
}
