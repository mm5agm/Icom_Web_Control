namespace Icom_Web_Control.Services.Audio
{
    /// <summary>Constants of the /audio WebSocket, the same as YWC's: both speak core/js/audio.</summary>
    public static class AudioConstants
    {
        public const int SampleRate = 48_000;
        public const int Channels = 1;
        /// <summary>10 ms at 48 kHz: one PCM packet, one Opus encode frame.</summary>
        public const int FrameSamples = 480;
        /// <summary>The longest Opus packet (120 ms). Browsers send 20 ms unless told otherwise.</summary>
        public const int OpusDecodeMaxSamples = 5760;
        public const int OpusBitrate = 32_000;

        public const byte MsgOpusRx = 0x01;
        public const byte MsgOpusTx = 0x02;
        public const byte MsgPcmRx = 0x03;
        public const byte MsgPcmTx = 0x04;
        public const byte MsgControl = 0x10;

        public const string CodecOpus = "opus";
        public const string CodecPcm16 = "pcm16";

        public const float MinGain = 0.05f;
        public const float MaxGain = 4f;
    }
}
