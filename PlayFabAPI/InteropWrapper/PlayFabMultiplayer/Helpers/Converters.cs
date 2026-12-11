namespace PlayFab.InteropWrapper.Multiplayer
{
    using System;
    using PlayFab.InteropWrapper.Shared;

    public static class Converters
    {
        public static ClassType PtrToStruct<ClassType>(IntPtr ptr)
        {
            return InteropConverters.PtrToStruct<ClassType>(ptr);
        }

        public static IntPtr ClassArrayToPtr<ClassType, InteropStructType>(
            ClassType[] inputTypes,
            Func<ClassType, DisposableCollection, InteropStructType> converter,
            DisposableCollection disposableCollection,
            out uint arrayCount)
        {
            return InteropConverters.ClassArrayToPtr<ClassType, InteropStructType>(
                inputTypes,
                (inputType, disposables) => converter(inputType, disposableCollection),
                disposableCollection?.Disposables,
                out arrayCount);
        }

        public static IntPtr StructToPtr<InteropStructType>(
            InteropStructType interopStruct,
            DisposableCollection disposableCollection)
        {
            return InteropConverters.StructToPtr(interopStruct, disposableCollection.Disposables);
        }

        public static IntPtr ClassArrayToPtr<ClassType, InteropStructType>(
            ClassType[] inputTypes,
            Func<ClassType, DisposableCollection, InteropStructType> converter,
            DisposableCollection disposableCollection,
            out SizeT arrayCount)
        {
            IntPtr result = InteropConverters.ClassArrayToPtr<ClassType, InteropStructType>(
                inputTypes,
                (inputType, disposables) => converter(inputType, disposableCollection),
                disposableCollection?.Disposables,
                out InteropSizeT count);
            arrayCount = new SizeT(count.ToUInt32());
            return result;
        }

        public static InteropStructType[] ConvertArrayToFixedLength<ClassType, InteropStructType>(ClassType[] classes, int length, Func<ClassType, InteropStructType> ctor)
        {
            return InteropConverters.ConvertArrayToFixedLength(classes, length, ctor);
        }

        internal static unsafe sbyte*[] StringArrayToPtr(string[] arr, DisposableCollection dc)
        {
            return InteropConverters.StringArrayToPtr(arr, dc?.Disposables);
        }

        internal static unsafe string PtrToStringUTF8(sbyte* rawPtr)
        {
            return InteropConverters.PtrToStringUTF8(rawPtr);
        }

        internal static unsafe string[] StringPtrToArray(sbyte** rawPtr, uint count)
        {
            return InteropConverters.StringPtrToArray(rawPtr, count);
        }

        internal static IntPtr Offset(this IntPtr ptr, long that)
        {
            return InteropConverters.Offset(ptr, that);
        }

        internal static PlayFab.Multiplayer.DisposableBuffer StringArrayToUTF8StringArray(string[] strings)
        {
            return new PlayFab.Multiplayer.DisposableBuffer(InteropConverters.StringArrayToUTF8StringArray(strings));
        }

        internal static IntPtr StringArrayToUTF8StringArray(string[] strings, DisposableCollection disposableCollection, out SizeT count)
        {
            IntPtr result = InteropConverters.StringArrayToUTF8StringArray(strings, disposableCollection?.Disposables, out InteropSizeT interopCount);
            count = new SizeT(interopCount.ToUInt32());
            return result;
        }

        internal static byte[] StringToNullTerminatedUTF8ByteArray(string str)
        {
            return InteropConverters.StringToNullTerminatedUTF8ByteArray(str);
        }

        internal static byte[] StringToNullTerminatedUTF8ByteArray(string str, int requiredByteArrayLength)
        {
            return InteropConverters.StringToNullTerminatedUTF8ByteArray(str, requiredByteArrayLength);
        }

        internal static unsafe void StringToNullTerminatedUTF8FixedPointer(string str, byte* bytePointer, int length)
        {
            InteropConverters.StringToNullTerminatedUTF8FixedPointer(str, bytePointer, length);
        }

        internal static unsafe string BytePointerToString(byte* bytePointer, int length)
        {
            return InteropConverters.BytePointerToString(bytePointer, length);
        }

        internal static string ByteArrayToString(byte[] arr)
        {
            return InteropConverters.ByteArrayToString(arr);
        }

        internal static string ByteArrayToString(byte[] arr, int index, int count)
        {
            return InteropConverters.ByteArrayToString(arr, index, count);
        }

        internal static string PtrToStringUTF8(IntPtr rawPtr)
        {
            return InteropConverters.PtrToStringUTF8(rawPtr);
        }

        internal static ClassType PtrToClass<ClassType, InteropStructType>(IntPtr rawPtr, Func<InteropStructType, ClassType> ctor)
            where ClassType : class
            where InteropStructType : struct
        {
            return InteropConverters.PtrToClass(rawPtr, ctor);
        }

        internal static ClassType[] PtrToClassArray<ClassType, InteropStructType>(IntPtr rawPtr, SizeT count, Func<InteropStructType, ClassType> ctor)
        {
            return InteropConverters.PtrToClassArray(rawPtr, count.ToUInt32(), ctor);
        }

        internal static ClassType[] PtrToClassArray<ClassType, InteropStructType>(IntPtr rawPtr, uint count, Func<InteropStructType, ClassType> ctor)
        {
            return InteropConverters.PtrToClassArray(rawPtr, count, ctor);
        }
    }
}