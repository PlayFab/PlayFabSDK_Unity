namespace PlayFab.Interop.Multiplayer
{
    public static unsafe partial class Methods
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN || MICROSOFT_GDK_SUPPORT
        private const string PlayFabMultiplayerLibName = "PlayFabMultiplayer";
#elif UNITY_PS5
        private const string PlayFabMultiplayerLibName = "libPlayFabMultiplayer.prx";
#elif UNITY_SWITCH2 || UNITY_OUNCE
        private const string PlayFabMultiplayerLibName = "libPlayFabMultiplayer";
#else
        private const string PlayFabMultiplayerLibName = "Unsupported Platform";
#endif
    }
}