using System;
using System.Runtime.InteropServices;

namespace PlayFab.InteropWrapper.Shared
{
    internal static class InteropMarshalHelpers
    {
        internal delegate TResult GetContextFunc<InteropHandle, TResult>(InteropHandle handle, out IntPtr context);

        internal delegate TResult GetHandlesFunc<InputInteropHandle, TResult>(InputInteropHandle input, out uint count, out IntPtr handles);

        internal static TResult GetCustomContext<InteropHandle, TResult>(
            GetContextFunc<InteropHandle, TResult> getContextFunc,
            Func<TResult, bool> succeeded,
            InteropHandle handle,
            out object customContext)
        {
            customContext = null;
            TResult err = getContextFunc(handle, out IntPtr contextPtr);
            if (succeeded(err) && contextPtr != IntPtr.Zero)
            {
                customContext = GCHandle.FromIntPtr(contextPtr).Target;
            }

            return err;
        }

        internal static TResult SetCustomContext<InteropHandle, TResult>(
            GetContextFunc<InteropHandle, TResult> getContextFunc,
            Func<InteropHandle, IntPtr, TResult> setContextFunc,
            Func<TResult, bool> succeeded,
            InteropHandle handle,
            object customContext)
        {
            TResult err = getContextFunc(handle, out IntPtr contextPtrOld);
            if (!succeeded(err))
            {
                return err;
            }

            IntPtr contextPtr = IntPtr.Zero;
            if (customContext != null)
            {
                contextPtr = GCHandle.ToIntPtr(GCHandle.Alloc(customContext));
            }

            err = setContextFunc(handle, contextPtr);
            IntPtr unusedContextPtr = succeeded(err) ? contextPtrOld : contextPtr;
            if (unusedContextPtr != IntPtr.Zero)
            {
                GCHandle.FromIntPtr(unusedContextPtr).Free();
            }

            return err;
        }

        internal static TResult GetArrayOfObjects<InputInteropHandle, IntermediaObject, OutputObject, TResult>(
            GetHandlesFunc<InputInteropHandle, TResult> getHandlesFunc,
            Func<IntermediaObject, OutputObject> ctorFunc,
            Func<TResult, bool> succeeded,
            InputInteropHandle inputHandle,
            out OutputObject[] outputHandles)
        {
            outputHandles = null;
            TResult err = getHandlesFunc(inputHandle, out uint handleCount, out IntPtr handles);
            if (succeeded(err))
            {
                outputHandles = InteropConverters.PtrToClassArray<OutputObject, IntermediaObject>(
                    handles,
                    handleCount,
                    ctorFunc);
            }

            return err;
        }
    }
}
