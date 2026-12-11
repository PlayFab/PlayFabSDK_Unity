namespace PlayFab.Interop
{
    public unsafe partial struct PFPlayStreamExportPlayersInSegmentRequest
    {
        [NativeTypeName("const char *")]
        public sbyte* segmentId;
    }
}
