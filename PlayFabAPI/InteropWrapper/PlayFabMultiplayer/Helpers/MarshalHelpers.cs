namespace PlayFab.InteropWrapper.Multiplayer
{
    using System;
    using PlayFab.InteropWrapper.Shared;
    using PlayFab.Multiplayer;

    public static class MarshalHelpers
    {
        public delegate int GetContextFunc<InteropHandle>(InteropHandle handle, out IntPtr context);

        public delegate int GetHandlesFun<InputInteropHandle>(InputInteropHandle input, out uint count, out IntPtr handles);

        public static int GetCustomContext<InteropHandle>(
            GetContextFunc<InteropHandle> getContextFunc,
            InteropHandle handle,
            out object customContext)
        {
            return InteropMarshalHelpers.GetCustomContext<InteropHandle, int>(
                getContextFunc.Invoke,
                LobbyError.IsSuccess,
                handle,
                out customContext);
        }

        public static int SetCustomContext<InteropHandle>(
            GetContextFunc<InteropHandle> getContextFunc,
            Func<InteropHandle, IntPtr, int> setContextFunc,
            InteropHandle handle,
            object customContext)
        {
            return InteropMarshalHelpers.SetCustomContext<InteropHandle, int>(
                getContextFunc.Invoke,
                setContextFunc,
                LobbyError.IsSuccess,
                handle,
                customContext);
        }

        public static int GetArrayOfObjects<InputInteropHandle, IntermediaObject, OutputObject>(
            GetHandlesFun<InputInteropHandle> getHandlesFun,
            Func<IntermediaObject, OutputObject> ctorFun,
            InputInteropHandle inputHandle,
            out OutputObject[] outputHandles)
        {
            return InteropMarshalHelpers.GetArrayOfObjects<InputInteropHandle, IntermediaObject, OutputObject, int>(
                getHandlesFun.Invoke,
                ctorFun,
                LobbyError.IsSuccess,
                inputHandle,
                out outputHandles);
        }
    }
}