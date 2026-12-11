namespace PlayFab.Interop
{
    public unsafe partial struct PFPlayStreamGetPlayersInSegmentExportResponse
    {
        [NativeTypeName("const char *")]
        public sbyte* indexUrl;

        [NativeTypeName("const char *")]
        public sbyte* state;
    }
}
