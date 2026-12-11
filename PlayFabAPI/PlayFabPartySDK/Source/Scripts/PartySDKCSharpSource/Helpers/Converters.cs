using System;
using System.Collections.Generic;
using PlayFab.InteropWrapper.Shared;

namespace PartyCSharpSDK
{
    public static class Converters
    {
        public static IntPtr OffsetPF(this IntPtr ptr, Int64 that)
        {
            return ptr.Offset(that);
        }

        public static Byte[] StringToNullTerminatedUTF8ByteArray(string str)
        {
            return InteropConverters.StringToNullTerminatedUTF8ByteArray(str);
        }

        public static Byte[] StringToNullTerminatedUTF8ByteArray(string str, int requiredByteArrayLength)
        {
            return InteropConverters.StringToNullTerminatedUTF8ByteArray(str, requiredByteArrayLength);
        }

        public static unsafe void StringToNullTerminatedUTF8FixedPointer(string str, Byte* bytePointer, Int32 length)
        {
            InteropConverters.StringToNullTerminatedUTF8FixedPointer(str, bytePointer, length);
        }

        public static unsafe string BytePointerToString(Byte* bytePointer, Int32 length)
        {
            return InteropConverters.BytePointerToString(bytePointer, length);
        }

        public static string ByteArrayToString(Byte[] arr)
        {
            return InteropConverters.ByteArrayToString(arr);
        }

        public static string ByteArrayToString(Byte[] arr, Int32 index, Int32 count)
        {
            return InteropConverters.ByteArrayToString(arr, index, count);
        }

        public static string PtrToStringUTF8(IntPtr rawPtr)
        {
            return InteropConverters.PtrToStringUTF8(rawPtr);
        }

        public static ClassType PtrToClass<ClassType, InteropStructType>(IntPtr rawPtr, Func<InteropStructType, ClassType> ctor)
            where ClassType : class
            where InteropStructType : struct
        {
            return InteropConverters.PtrToClass(rawPtr, ctor);
        }

        public static ClassType[] PtrToClassArray<ClassType, InteropStructType>(IntPtr rawPtr, SizeT count, Func<InteropStructType, ClassType> ctor)
        {
            return InteropConverters.PtrToClassArray(rawPtr, count.ToUInt32(), ctor);
        }

        public static ClassType[] PtrToClassArray<ClassType, InteropStructType>(IntPtr rawPtr, UInt32 count, Func<InteropStructType, ClassType> ctor)
        {
            return InteropConverters.PtrToClassArray(rawPtr, count, ctor);
        }

        public static List<ClassType> PtrToClassListFromPool<ClassType, InteropStructType>(IntPtr rawPtr, UInt32 count, Func<InteropStructType, ClassType> ctor, ObjectPool objectPool)
        {
            List<ClassType> objectList = objectPool.Retrieve<List<ClassType>>();
            InteropConverters.AddPtrToClassList(rawPtr, count, ctor, objectList);
            return objectList;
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
    }
}