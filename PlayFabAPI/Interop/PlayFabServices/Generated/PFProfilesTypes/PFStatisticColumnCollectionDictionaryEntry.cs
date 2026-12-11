namespace PlayFab.Interop
{
    public unsafe partial struct PFStatisticColumnCollectionDictionaryEntry
    {
        [NativeTypeName("const char *")]
        public sbyte* key;

        [NativeTypeName("const PFStatisticColumnCollection *")]
        public PFStatisticColumnCollection* value;
    }
}
