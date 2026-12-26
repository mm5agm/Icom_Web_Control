namespace Icom_Web_Control.Services.Audio
{
    /// <summary>Plays to one Windows sound device, chosen by name.</summary>
    public interface IProgramSoundOutput
    {
        /// <summary>Null when it works here; otherwise why not.</summary>
        string? Unavailable { get; }
        IReadOnlyList<string> Devices();
        /// <summary>Starts playing <paramref name="source"/>. Null on success, otherwise the reason.</summary>
        string? Open(string device, SteadyBuffer source);
        /// <summary>Set if the device stopped by itself.</summary>
        string? Error { get; }
        void Close();
    }

    /// <summary>Where there's no sound code yet (Mac and Linux).</summary>
    public sealed class UnavailableProgramSoundOutput : IProgramSoundOutput
    {
        public string? Unavailable => "Sending the radio's sound to other programs works on Windows only for now.";
        public IReadOnlyList<string> Devices() => Array.Empty<string>();
        public string? Open(string device, SteadyBuffer source) => Unavailable;
        public string? Error => null;
        public void Close() { }
    }

    /// <summary>
    /// The radio's receive sound for WSJT-X and other programs, when it comes over the
    /// network and there is no USB sound device for them to listen to. It is played into a
    /// virtual audio cable, and the other program records from the cable's far end.
    ///
    /// Only virtual cables are ever opened. A radio's own USB sound device is a playback
    /// device too, and sound sent there could be transmitted.
    /// </summary>
    public sealed class ProgramSoundService(ISettingsService settings, ReceiveAudioHold audio, IProgramSoundOutput output,
        ILogger<ProgramSoundService> logger) : BackgroundService
    {
        private static readonly TimeSpan Look = TimeSpan.FromSeconds(1);
        private static readonly TimeSpan Retry = TimeSpan.FromSeconds(5);

        private SteadyBuffer? _buffer;
        private string? _device;
        private DateTime _again = DateTime.MinValue;

        public sealed record State(string? Device, bool Playing, string? Problem, long Gaps);

        public State Now { get; private set; } = new(null, false, null, 0);

        /// <summary>
        /// Whether a playback device is a virtual cable, by its Windows name: VB-CABLE,
        /// Voicemeeter, Virtual Audio Cable. RS-BA1's virtual device leads to an Icom's
        /// transmitter, so nothing with Icom in its name counts.
        /// </summary>
        public static bool IsCable(string? device) =>
            !string.IsNullOrWhiteSpace(device)
            && !device.Contains("icom", StringComparison.OrdinalIgnoreCase)
            && new[] { "VB-Audio", "VoiceMeeter", "CABLE Input", "Virtual Audio Cable", "Virtual Cable" }
                .Any(n => device.Contains(n, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// The cable to choose when there are several: VB-CABLE's ordinary two-channel end.
        /// It also adds "CABLE In 16ch", the same cable with 16 channels, which isn't needed.
        /// </summary>
        public static bool IsTheOneToChoose(string? device) =>
            device?.TrimStart().StartsWith("CABLE Input", StringComparison.OrdinalIgnoreCase) == true && IsCable(device);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Look);
            try
            {
                do
                {
                    try { await StepAsync(); }
                    catch (Exception ex) { logger.LogWarning(ex, "Sending the radio's sound to other programs failed"); }
                } while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException) { }
            finally { await CloseAsync(); }
        }

        /// <summary>One look at the settings and the device, putting right whatever has changed.</summary>
        internal async Task StepAsync()
        {
            var s = await settings.GetSettingsAsync();
            var wanted = s.FullNetwork && !string.IsNullOrWhiteSpace(s.ProgramSoundDevice) ? s.ProgramSoundDevice.Trim() : null;

            if (_buffer != null && (wanted != _device || output.Error != null))
            {
                if (output.Error is { } error) logger.LogWarning("The radio's sound to {Device} stopped: {Error}", _device, error);
                await CloseAsync();
            }
            if (wanted is null) { _again = DateTime.MinValue; Now = new(null, false, null, 0); return; }

            if (_buffer is null)
            {
                if (wanted == Now.Device && DateTime.UtcNow < _again) return;
                _again = DateTime.UtcNow + Retry;
                var buffer = new SteadyBuffer();
                var problem = output.Unavailable
                    ?? (IsCable(wanted) ? output.Open(wanted, buffer) : $"\"{wanted}\" isn't a virtual audio cable, so IWC won't play the radio's sound into it.");
                if (problem != null)
                {
                    if (Now.Problem != problem) logger.LogWarning("The radio's sound isn't going to other programs: {Problem}", problem);
                    Now = new(wanted, false, problem, 0);
                    return;
                }
                try { await audio.AcquireAsync(); }
                catch { output.Close(); throw; }
                _buffer = buffer;
                _device = wanted;
                audio.Source.FrameAvailable += OnFrame;
                logger.LogInformation("Sending the radio's sound to {Device}", wanted);
            }
            var noSound = audio.Source.CaptureError;
            Now = new(_device, noSound is null, noSound, _buffer.Gaps);
        }

        private void OnFrame(ReadOnlyMemory<float> frame) => _buffer?.Write(frame.Span);

        private async Task CloseAsync()
        {
            if (_buffer is null) return;
            audio.Source.FrameAvailable -= OnFrame;
            _buffer = null;
            _device = null;
            _again = DateTime.MinValue;
            try { output.Close(); }
            finally { await audio.ReleaseAsync(); }
            logger.LogInformation("Stopped sending the radio's sound to other programs");
        }
    }
}
