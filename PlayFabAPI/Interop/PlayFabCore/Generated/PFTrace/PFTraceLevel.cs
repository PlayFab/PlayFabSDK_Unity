namespace PlayFab.Interop
{
    [Interop.NativeTypeName("uint32_t")]
    public enum PFTraceLevel : uint
    {
        Off = 0,
        Error = 1,
        Warning = 2,
        Important = 3,
        Information = 4,
        Verbose = 5,
    }
}
