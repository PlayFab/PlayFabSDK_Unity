namespace PlayFab.Interop
{
    public unsafe partial struct PFUserPsnInfo
    {
        [NativeTypeName("const int32_t *")]
        public int* issuerId;

        [NativeTypeName("const char *")]
        public sbyte* psnAccountId;

        [NativeTypeName("const char *")]
        public sbyte* psnOnlineId;

        [NativeTypeName("const char *")]
        public sbyte* psnSandboxId;
    }
}
