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
