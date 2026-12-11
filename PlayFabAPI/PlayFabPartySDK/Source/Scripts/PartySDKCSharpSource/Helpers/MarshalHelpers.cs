using System;
using PlayFab.InteropWrapper.Shared;

namespace PartyCSharpSDK
{
    public static class MarshalHelpers
    {
        public delegate UInt32 GetContextFunc<InteropHandle>(InteropHandle handle, out IntPtr context);
        public static UInt32 GetCustomContext<InteropHandle>(
            GetContextFunc<InteropHandle> getContextFunc,
            InteropHandle handle,
            out Object customContext)
        {
            return InteropMarshalHelpers.GetCustomContext<InteropHandle, UInt32>(
                getContextFunc.Invoke,
                PartyError.IsSuccess,
                handle,
                out customContext);
        }

        public static UInt32 SetCustomContext<InteropHandle>(
            GetContextFunc<InteropHandle> getContextFunc,
            Func<InteropHandle, IntPtr, UInt32> setContextFunc,
            InteropHandle handle,
            Object customContext)
        {
            return InteropMarshalHelpers.SetCustomContext<InteropHandle, UInt32>(
                getContextFunc.Invoke,
                setContextFunc,
                PartyError.IsSuccess,
                handle,
                customContext);
        }

        public delegate UInt32 GetHandlesFun<InputInteropHandle>(InputInteropHandle input, out UInt32 count, out IntPtr handles);
        public static UInt32 GetArrayOfObjects<InputInteropHandle, IntermediaObject, OutputObject>(
            GetHandlesFun<InputInteropHandle> getHandlesFun,
            Func<IntermediaObject, OutputObject> ctorFun,
            InputInteropHandle inputHandle,
            out OutputObject[] outputHandles)
        {
            return InteropMarshalHelpers.GetArrayOfObjects<InputInteropHandle, IntermediaObject, OutputObject, UInt32>(
                getHandlesFun.Invoke,
                ctorFun,
                PartyError.IsSuccess,
                inputHandle,
                out outputHandles);
        }
    }
}