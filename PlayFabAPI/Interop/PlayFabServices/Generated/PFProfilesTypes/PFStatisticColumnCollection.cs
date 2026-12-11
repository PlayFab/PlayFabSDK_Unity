namespace PlayFab.Interop
{
    public unsafe partial struct PFStatisticColumnCollection
    {
        [NativeTypeName("const PFStatisticColumn *const *")]
        public PFStatisticColumn** columns;

        [NativeTypeName("uint32_t")]
        public uint columnsCount;
    }
}
