using System;
using PartyCSharpSDK.Interop;
using PlayFab.InteropWrapper.Shared;

namespace PartyCSharpSDK
{
    public class PARTY_AUDIO_MANIPULATION_SOURCE_STREAM_CONFIGURATION
    {
        internal PARTY_AUDIO_MANIPULATION_SOURCE_STREAM_CONFIGURATION(Interop.PARTY_AUDIO_MANIPULATION_SOURCE_STREAM_CONFIGURATION interopStruct)
        {
            this.Format = InteropConverters.PtrToClass<PARTY_AUDIO_FORMAT, Interop.PARTY_AUDIO_FORMAT>(
                interopStruct.format, format => new PARTY_AUDIO_FORMAT(format));
            this.MaxTotalAudioBufferSizeInMilliseconds = interopStruct.maxTotalAudioBufferSizeInMilliseconds;
        }

        public PARTY_AUDIO_FORMAT Format { get; }
        public UInt32 MaxTotalAudioBufferSizeInMilliseconds { get; }
    }
}