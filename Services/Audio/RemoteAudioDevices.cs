namespace Icom_Web_Control.Services.Audio
{
    /// <summary>The radio's receive audio, as Remote Audio needs it.</summary>
    public interface IRemoteAudioInput
    {
        /// <summary>Starts 10 ms, 48 kHz frames. Returns why it couldn't, or null.</summary>
        Task<string?> StartAsync(Action<ReadOnlyMemory<float>> onFrame);
        Task StopAsync();
        /// <summary>Set when the device failed after it opened (unplugged).</summary>
        string? Error { get; }
    }

    /// <summary>
    /// Where the browser's microphone goes: the radio's USB sound device, by
    /// name. A device that isn't there is an error, never the Windows default,
    /// or the operator's voice would come out of the PC's speakers.
    /// </summary>
    public interface IRemoteAudioOutput
    {
        string? Open(string device);
        void Write(ReadOnlySpan<float> samples);
        void Close();
        string? Error { get; }

        /// <summary>Windows' own volume for that playback device; null when it can't be read. Only reads it.</summary>
        PlaybackVolume? VolumeOf(string device) => null;
    }

    /// <summary>A playback device's volume as Windows' Sound settings show it.</summary>
    public sealed record PlaybackVolume(int Percent, bool Muted)
    {
        /// <summary>At or under this, speech into the radio's USB input makes little or no power.</summary>
        public const int LowPercent = 10;

        /// <summary>What to tell the operator, or null when the volume is high enough to be heard.</summary>
        public string? Warning(string device) =>
            Muted ? $"Windows has \"{device}\" muted, so your voice won't reach the radio. Unmute it in Windows under Settings, System, Sound."
            : Percent <= LowPercent ? $"Windows has the volume of \"{device}\" at {Percent}%, so your voice may make little or no power. Turn it up in Windows under Settings, System, Sound. FT8 programs use the same volume, so note the old setting first."
            : null;
    }

    /// <summary>The shared receive capture: the CW reader, RTTY and the recorder can run at the same time.</summary>
    public sealed class SharedReceiveInput(ReceiveAudioHold hold) : IRemoteAudioInput
    {
        private Action<ReadOnlyMemory<float>>? _onFrame;

        public string? Error => _onFrame is null ? null : hold.Source.CaptureError;

        public async Task<string?> StartAsync(Action<ReadOnlyMemory<float>> onFrame)
        {
            // The hold is taken even when the device won't open, so it is always given back.
            var error = await hold.AcquireAsync();
            if (error is not null)
            {
                await hold.ReleaseAsync();
                return error;
            }
            _onFrame = onFrame;
            hold.Source.FrameAvailable += onFrame;
            return null;
        }

        public async Task StopAsync()
        {
            if (_onFrame is null) return;
            hold.Source.FrameAvailable -= _onFrame;
            _onFrame = null;
            await hold.ReleaseAsync();
        }
    }

    /// <summary>Where IWC has no sound yet (macOS, Linux).</summary>
    public sealed class UnavailableRemoteAudioOutput : IRemoteAudioOutput
    {
        public string? Error => null;
        public string? Open(string device) => "Transmit audio isn't available on this system yet.";
        public void Write(ReadOnlySpan<float> samples) { }
        public void Close() { }
    }
}
