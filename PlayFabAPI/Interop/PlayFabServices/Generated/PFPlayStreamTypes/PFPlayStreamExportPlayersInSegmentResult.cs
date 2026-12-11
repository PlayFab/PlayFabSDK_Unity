namespace PlayFab.Interop
{
    public unsafe partial struct PFPlayStreamExportPlayersInSegmentResult
    {
        [NativeTypeName("const char *")]
        public sbyte* exportId;

        [NativeTypeName("const char *")]
        public sbyte* segmentId;
    }
}
