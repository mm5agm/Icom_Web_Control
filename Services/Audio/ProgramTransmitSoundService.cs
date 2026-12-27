using System.Text.RegularExpressions;

namespace Icom_Web_Control.Services.Audio
{
    /// <summary>Records from one Windows sound device, chosen by name.</summary>
    public interface IProgramSoundInput
    {
        /// <summary>Null when it works here; otherwise why not.</summary>
        string? Unavailable { get; }
        IReadOnlyList<string> Devices();
        /// <summary>Starts giving <paramref name="onSound"/> 48 kHz mono sound. Null on success, otherwise the reason.</summary>
        string? Open(string device, Action<ReadOnlyMemory<float>> onSound);
        /// <summary>Set if the device stopped by itself.</summary>
        string? Error { get; }
        void Close();
    }

    /// <summary>Where there's no sound code yet (Mac and Linux).</summary>
    public sealed class UnavailableProgramSoundInput : IProgramSoundInput
    {
        public string? Unavailable => "Taking sound from other programs works on Windows only for now.";
        public IReadOnlyList<string> Devices() => Array.Empty<string>();
        public string? Open(string device, Action<ReadOnlyMemory<float>> onSound) => Unavailable;
        public string? Error => null;
        public void Close() { }
    }

    /// <summary>
    /// WSJT-X's transmit sound, for the radio over the network: the program plays into a
    /// second virtual cable and IWC records its far end. <see cref="NetworkTransmitSound"/>
    /// sends it only while that program holds transmit.
    ///
    /// Never the cable the radio's receive sound is played into: the radio would transmit
    /// what it had just received.
    /// </summary>
    public sealed class ProgramTransmitSoundService(ISettingsService settings, IProgramSoundInput input, NetworkTransmitSound radio,
        ILogger<ProgramTransmitSoundService> logger) : BackgroundService
    {
        private static readonly TimeSpan Look = TimeSpan.FromSeconds(1);
        private static readonly TimeSpan Retry = TimeSpan.FromSeconds(5);

        private string? _device;   // open now
        private DateTime _again = DateTime.MinValue;

        public sealed record State(string? Device, bool Listening, string? Problem);

        public State Now { get; private set; } = new(null, false, null);

        public static bool IsCable(string? device) => ProgramSoundService.IsCable(device);

        /// <summary>
        /// Whether two Windows names are the two ends of one cable: "CABLE Input (VB-Audio
        /// Virtual C" and "CABLE Output (VB-Audio Virtual". When in doubt, yes.
        /// </summary>
        public static bool SameCable(string? one, string? other) =>
            CableName(one) is { Length: > 0 } a && string.Equals(a, CableName(other), StringComparison.OrdinalIgnoreCase);

        private static string CableName(string? device)
        {
            var name = (device ?? "").Split('(')[0];
            return Regex.Replace(name, @"\s+(In|Out|Input|Output)\b.*$", "", RegexOptions.IgnoreCase).Trim() is { Length: > 0 } cut ? cut : name.Trim();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Look);
            try
            {
                do
                {
                    try { await StepAsync(); }
                    catch (Exception ex) { logger.LogWarning(ex, "Taking another program's transmit sound failed"); }
                } while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException) { }
            finally { Close(); }
        }

        /// <summary>One look at the settings and the device, putting right whatever has changed.</summary>
        internal async Task StepAsync()
        {
            var s = await settings.GetSettingsAsync();
            var wanted = s.FullNetwork && s.NetworkTransmit && !string.IsNullOrWhiteSpace(s.ProgramTransmitSoundDevice)
                ? s.ProgramTransmitSoundDevice.Trim() : null;
            var wrong = wanted is null ? null
                : !IsCable(wanted) ? $"\"{wanted}\" isn't a virtual audio cable, so IWC won't transmit from it."
                : SameCable(wanted, s.ProgramSoundDevice)
                    ? "This is the cable that carries the radio's received sound, so the radio would transmit what it receives. Choose a different cable for transmitting."
                : null;

            if (_device != null && (wanted != _device || wrong != null || input.Error != null))
            {
                if (input.Error is { } error) logger.LogWarning("The transmit sound from {Device} stopped: {Error}", _device, error);
                Close();
            }
            if (wanted is null) { _again = DateTime.MinValue; Now = new(null, false, null); return; }

            if (_device is null)
            {
                if (wanted == Now.Device && wrong == Now.Problem && DateTime.UtcNow < _again) return;
                _again = DateTime.UtcNow + Retry;
                var problem = wrong ?? input.Unavailable ?? input.Open(wanted, sound => radio.WriteProgram(sound.Span));
                if (problem != null)
                {
                    if (Now.Problem != problem) logger.LogWarning("Other programs' sound can't go to the radio: {Problem}", problem);
                    Now = new(wanted, false, problem);
                    return;
                }
                _device = wanted;
                logger.LogInformation("Taking other programs' transmit sound from {Device}", wanted);
            }
            Now = new(_device, true, radio.Problem);
        }

        private void Close()
        {
            if (_device is null) return;
            _device = null;
            _again = DateTime.MinValue;
            input.Close();
            logger.LogInformation("Stopped taking other programs' transmit sound");
        }
    }
}
