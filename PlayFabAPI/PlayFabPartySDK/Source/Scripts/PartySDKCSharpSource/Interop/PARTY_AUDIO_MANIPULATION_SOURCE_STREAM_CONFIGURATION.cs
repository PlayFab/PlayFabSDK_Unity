using System;
using System.Runtime.InteropServices;
using PlayFab.InteropWrapper.Shared;

namespace PartyCSharpSDK.Interop
{
    //typedef struct PARTY_AUDIO_MANIPULATION_SOURCE_STREAM_CONFIGURATION
    //{
    //    _Maybenull_ PARTY_AUDIO_FORMAT* format;
    //    uint32_t maxTotalAudioBufferSizeInMilliseconds;
    //} PARTY_AUDIO_MANIPULATION_SOURCE_STREAM_CONFIGURATION;
    [StructLayout(LayoutKind.Sequential)]
    internal struct PARTY_AUDIO_MANIPULATION_SOURCE_STREAM_CONFIGURATION
    {
        internal readonly IntPtr format;
        internal readonly UInt32 maxTotalAudioBufferSizeInMilliseconds;

        internal PARTY_AUDIO_MANIPULATION_SOURCE_STREAM_CONFIGURATION(PartyCSharpSDK.PARTY_AUDIO_MANIPULATION_SOURCE_STREAM_CONFIGURATION publicObject, InteropDisposableCollection disposableCollection)
        {
            this.format = IntPtr.Zero;
            if (publicObject.Format != null)
            {
                var buffer = disposableCollection.Add(new InteropDisposableBuffer(Marshal.SizeOf(typeof(PARTY_AUDIO_FORMAT))));
                Marshal.StructureToPtr(new PARTY_AUDIO_FORMAT(publicObject.Format), buffer.IntPtr, false);
                this.format = buffer.IntPtr;
            }
            this.maxTotalAudioBufferSizeInMilliseconds = publicObject.MaxTotalAudioBufferSizeInMilliseconds;
        }
    }
}