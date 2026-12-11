namespace PlayFab.Interop
{
    public unsafe partial struct PFStatisticColumn
    {
        public PFStatisticAggregationMethod aggregationMethod;

        [NativeTypeName("const char *")]
        public sbyte* name;
    }
}
