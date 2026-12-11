namespace PlayFab.Interop
{
    [Interop.NativeTypeName("uint32_t")]
    public enum PFStatisticAggregationMethod : uint
    {
        Last,
        Min,
        Max,
        Sum,
    }
}
