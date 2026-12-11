namespace PlayFab.Interop
{
    public unsafe partial struct PFPlayStreamGetSegmentPlayerCountRequest
    {
        [NativeTypeName("const char *")]
        public sbyte* segmentId;
    }
}
