using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace PlayFab.InteropWrapper.Shared
{
    internal static class InteropConverters
    {
        internal static IntPtr Offset(this IntPtr ptr, long that)
        {
            return new IntPtr(ptr.ToInt64() + that);
        }

        internal static ClassType PtrToStruct<ClassType>(IntPtr ptr)
        {
            return (ClassType)Marshal.PtrToStructure(ptr, typeof(ClassType));
        }

        internal static IntPtr StructToPtr<InteropStructType>(
            InteropStructType interopStruct,
            InteropDisposableCollection disposableCollection)
        {
            bool isEnum = typeof(InteropStructType).IsEnum;
            int sizeOfStruct = Marshal.SizeOf(isEnum ? Enum.GetUnderlyingType(typeof(InteropStructType)) : typeof(InteropStructType));
            InteropDisposableBuffer buffer = disposableCollection.Add(new InteropDisposableBuffer(checked(sizeOfStruct)));

            object structure = isEnum ?
                Convert.ChangeType(interopStruct, Enum.GetUnderlyingType(typeof(InteropStructType))) :
                (object)interopStruct;
            Marshal.StructureToPtr(structure, buffer.IntPtr, fDeleteOld: false);
            return buffer.IntPtr;
        }

        internal static IntPtr ClassArrayToPtr<ClassType, InteropStructType>(
            ClassType[] inputTypes,
            Func<ClassType, InteropDisposableCollection, InteropStructType> converter,
            InteropDisposableCollection disposableCollection,
            out uint arrayCount)
        {
            IntPtr result = ClassArrayToPtr(inputTypes, converter, disposableCollection, out InteropSizeT count);
            arrayCount = count.ToUInt32();
            return result;
        }

        internal static IntPtr ClassArrayToPtr<ClassType, InteropStructType>(
            ClassType[] inputTypes,
            Func<ClassType, InteropDisposableCollection, InteropStructType> converter,
            InteropDisposableCollection disposableCollection,
            out InteropSizeT arrayCount)
        {
            if (inputTypes == null)
            {
                arrayCount = new InteropSizeT(0);
                return IntPtr.Zero;
            }

            bool isEnum = typeof(InteropStructType).IsEnum;
            int sizeOfStruct = Marshal.SizeOf(isEnum ? Enum.GetUnderlyingType(typeof(InteropStructType)) : typeof(InteropStructType));
            InteropDisposableBuffer buffer = disposableCollection.Add(new InteropDisposableBuffer(checked(sizeOfStruct * inputTypes.Length)));

            IntPtr currentPtr = buffer.IntPtr;
            foreach (ClassType inputType in inputTypes)
            {
                object structure = isEnum ? Convert.ChangeType(converter(inputType, disposableCollection), Enum.GetUnderlyingType(typeof(InteropStructType))) : (object)converter(inputType, disposableCollection);
                Marshal.StructureToPtr(structure, currentPtr, fDeleteOld: false);
                currentPtr = currentPtr.Offset(sizeOfStruct);
            }

            arrayCount = new InteropSizeT(inputTypes.Length);
            return buffer.IntPtr;
        }

        internal static InteropStructType[] ConvertArrayToFixedLength<ClassType, InteropStructType>(ClassType[] classes, int length, Func<ClassType, InteropStructType> ctor)
        {
            InteropStructType[] result = new InteropStructType[length];
            int minLength = Math.Min(length, classes.Length);
            for (int i = 0; i < minLength; ++i)
            {
                result[i] = ctor(classes[i]);
            }

            return result;
        }

        internal static unsafe sbyte*[] StringArrayToPtr(string[] arr, InteropDisposableCollection dc)
        {
            sbyte*[] rawPtrArray = new sbyte*[arr.Length];

            int index = 0;
            foreach (var s in arr)
            {
                rawPtrArray[index] = new InteropUTF8StringPtr(s, dc).Pointer;
                index++;
            }

            return rawPtrArray;
        }

        internal static unsafe string PtrToStringUTF8(sbyte* rawPtr)
        {
            return PtrToStringUTF8((IntPtr)rawPtr);
        }

        internal static unsafe string[] StringPtrToArray(sbyte** rawPtr, uint count)
        {
            string[] ret = new string[count];
            for (int i = 0; i < count; i++)
            {
                ret[i] = PtrToStringUTF8((IntPtr)rawPtr[i]);
            }

            return ret;
        }

        internal static InteropDisposableBuffer StringArrayToUTF8StringArray(string[] strings)
        {
            if (strings == null)
            {
                return new InteropDisposableBuffer();
            }

            List<byte[]> byteArrays = new List<byte[]>(strings.Length);
            int size = 0;
            foreach (string str in strings)
            {
                byte[] bytes = StringToNullTerminatedUTF8ByteArray(str);
                byteArrays.Add(bytes);
                if (bytes != null)
                {
                    size = checked(size + bytes.Length);
                }
            }

            int pointerSize = Marshal.SizeOf(typeof(IntPtr));
            int allPointerSizes = checked(pointerSize * strings.Length);
            size = checked(size + allPointerSizes);
            InteropDisposableBuffer result = new InteropDisposableBuffer(size);

            IntPtr currentPointerPointer = result.IntPtr;
            IntPtr currentBytePointer = currentPointerPointer.Offset(allPointerSizes);

            foreach (byte[] bytes in byteArrays)
            {
                if (bytes != null)
                {
                    Marshal.WriteIntPtr(ptr: currentPointerPointer, val: currentBytePointer);
                    Marshal.Copy(bytes, 0, destination: currentBytePointer, length: bytes.Length);
                    currentBytePointer = currentBytePointer.Offset(bytes.Length);
                }
                else
                {
                    Marshal.WriteIntPtr(ptr: currentPointerPointer, val: IntPtr.Zero);
                }

                currentPointerPointer = currentPointerPointer.Offset(pointerSize);
            }

            return result;
        }

        internal static IntPtr StringArrayToUTF8StringArray(string[] strings, InteropDisposableCollection disposableCollection, out InteropSizeT count)
        {
            if (strings == null)
            {
                count = new InteropSizeT(0);
                return IntPtr.Zero;
            }

            count = new InteropSizeT(strings.Length);
            return disposableCollection.Add(StringArrayToUTF8StringArray(strings)).IntPtr;
        }

        internal static byte[] StringToNullTerminatedUTF8ByteArray(string str)
        {
            return StringToNullTerminatedUTF8ByteArrayInternal(str, requiredByteArrayLength: -1);
        }

        internal static byte[] StringToNullTerminatedUTF8ByteArray(string str, int requiredByteArrayLength)
        {
            return StringToNullTerminatedUTF8ByteArrayInternal(str, requiredByteArrayLength);
        }

        internal static unsafe void StringToNullTerminatedUTF8FixedPointer(string str, byte* bytePointer, int length)
        {
            byte[] bytes = StringToNullTerminatedUTF8ByteArray(str, length);
            Marshal.Copy(source: bytes, startIndex: 0, destination: (IntPtr)bytePointer, length: length);
        }

        internal static unsafe string BytePointerToString(byte* bytePointer, int length)
        {
            byte[] bytes = new byte[length];
            Marshal.Copy(source: (IntPtr)bytePointer, destination: bytes, startIndex: 0, length: length);
            return ByteArrayToString(bytes);
        }

        internal static string ByteArrayToString(byte[] arr)
        {
            string str = System.Text.Encoding.UTF8.GetString(arr);
            int nullIndex = str.IndexOf('\0');
            return nullIndex >= 0 ? str.Substring(0, nullIndex) : str;
        }

        internal static string ByteArrayToString(byte[] arr, int index, int count)
        {
            return System.Text.Encoding.UTF8.GetString(arr, index, count).TrimEnd(new char[] { '\0' });
        }

        internal static unsafe string PtrToStringUTF8(IntPtr rawPtr)
        {
            if (rawPtr == IntPtr.Zero)
            {
                return null;
            }

            int length = 0;
            while (Marshal.ReadByte(rawPtr, length) != 0)
            {
                length++;
            }

            if (length == 0)
            {
                return string.Empty;
            }

            return System.Text.Encoding.UTF8.GetString((byte*)rawPtr, length);
        }

        internal static ClassType PtrToClass<ClassType, InteropStructType>(IntPtr rawPtr, Func<InteropStructType, ClassType> ctor)
            where ClassType : class
            where InteropStructType : struct
        {
            if (rawPtr == IntPtr.Zero)
            {
                return null;
            }

            return ctor((InteropStructType)Marshal.PtrToStructure(rawPtr, typeof(InteropStructType)));
        }

        internal static ClassType[] PtrToClassArray<ClassType, InteropStructType>(IntPtr rawPtr, InteropSizeT count, Func<InteropStructType, ClassType> ctor)
        {
            return PtrToClassArray(rawPtr, count.ToUInt32(), ctor);
        }

        internal static ClassType[] PtrToClassArray<ClassType, InteropStructType>(IntPtr rawPtr, uint count, Func<InteropStructType, ClassType> ctor)
        {
            ClassType[] ret = new ClassType[(int)count];

            if (IntPtr.Zero != rawPtr)
            {
                int structSize = Marshal.SizeOf(typeof(InteropStructType));
                for (int i = 0; i < count; i++)
                {
                    InteropStructType u = (InteropStructType)Marshal.PtrToStructure(rawPtr.Offset(i * structSize), typeof(InteropStructType));
                    ret[i] = ctor(u);
                }
            }

            return ret;
        }

        internal static List<ClassType> PtrToClassListFromPool<ClassType, InteropStructType>(IntPtr rawPtr, uint count, Func<InteropStructType, ClassType> ctor, InteropObjectPool objectPool)
        {
            List<ClassType> objectList = objectPool.Retrieve<List<ClassType>>();
            AddPtrToClassList(rawPtr, count, ctor, objectList);
            return objectList;
        }

        internal static void AddPtrToClassList<ClassType, InteropStructType>(IntPtr rawPtr, uint count, Func<InteropStructType, ClassType> ctor, List<ClassType> objectList)
        {
            if (IntPtr.Zero == rawPtr)
            {
                return;
            }

            int structSize = Marshal.SizeOf(typeof(InteropStructType));
            for (int i = 0; i < count; i++)
            {
                InteropStructType u = (InteropStructType)Marshal.PtrToStructure(rawPtr.Offset(i * structSize), typeof(InteropStructType));
                objectList.Add(ctor(u));
            }
        }

        private static byte[] StringToNullTerminatedUTF8ByteArrayInternal(string str, int requiredByteArrayLength)
        {
            if (str == null)
            {
                return null;
            }
            else if (requiredByteArrayLength == -1)
            {
                return System.Text.Encoding.UTF8.GetBytes(str + '\0');
            }
            else
            {
                int byteCount = System.Text.Encoding.UTF8.GetByteCount(str + '\0');
                if (byteCount > requiredByteArrayLength)
                {
                    throw new ArgumentException("The provided buffer length is insufficient for the UTF-8 encoded string.");
                }

                byte[] result = new byte[requiredByteArrayLength];
                System.Text.Encoding.UTF8.GetBytes(str + '\0', 0, str.Length + 1, result, 0);
                return result;
            }
        }
    }
}
