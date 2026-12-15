using Icom_Web_Control.Services.Audio;
using NAudio.Wave;

namespace Icom_Web_Control.Services.Voice
{
    /// <summary>
    /// Remote Audio's way into the radio on Windows (WinMM through NAudio).
    /// Plays silence until it's written to. Opened by name only.
    /// </summary>
    public sealed class NAudioRemoteAudioOutput(ILogger<NAudioRemoteAudioOutput> logger) : IRemoteAudioOutput, IDisposable
    {
        // Network audio comes in clumps: hold a little before playing, and
        // never let more than this pile up, or the operator's voice runs late.
        private const int PrefillMs = 40;
        private const int MaxBufferedMs = 250;

        private static readonly WaveFormat Format = new(AudioConstants.SampleRate, 16, 1);

        private readonly object _lock = new();
        private WaveOutEvent? _out;
        private BufferedWaveProvider? _buffer;

        public string? Error { get; private set; }

        public string? Open(string device)
        {
            lock (_lock)
            {
                CloseLocked();
                Error = null;
                int index = AudioOutput.FindDeviceIndex(device);
                if (index < 0) return $"The sound device \"{device}\" isn't plugged in.";
                WaveOutEvent? output = null;
                try
                {
                    var buffer = new BufferedWaveProvider(Format)
                    {
                        BufferDuration = TimeSpan.FromSeconds(1),
                        DiscardOnBufferOverflow = true,
                        ReadFully = true,
                    };
                    output = new WaveOutEvent { DeviceNumber = index, DesiredLatency = 120 };
                    output.Init(buffer);
                    output.PlaybackStopped += (_, e) =>
                    {
                        if (e.Exception is null) return;
                        logger.LogWarning(e.Exception, "Remote audio: the radio's sound device stopped");
                        Error = "The radio's USB sound device stopped. Is it still plugged in?";
                    };
                    output.Play();
                    _out = output;
                    _buffer = buffer;
                    return null;
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Remote audio: couldn't open {Device}", device);
                    output?.Dispose();
                    return $"Couldn't open the sound device \"{device}\".";
                }
            }
        }

        public PlaybackVolume? VolumeOf(string device)
        {
            try { return EndpointVolume.Read(AudioOutput.FindDeviceIndex(device)); }
            catch (Exception ex)
            {
                logger.LogDebug(ex, "Remote audio: couldn't read the volume of {Device}", device);
                return null;
            }
        }

        public void Write(ReadOnlySpan<float> samples)
        {
            lock (_lock)
            {
                if (_buffer is null || samples.IsEmpty) return;
                if (_buffer.BufferedDuration.TotalMilliseconds > MaxBufferedMs) _buffer.ClearBuffer();
                if (_buffer.BufferedBytes == 0)
                {
                    var quiet = new byte[Format.AverageBytesPerSecond / 1000 * PrefillMs];
                    _buffer.AddSamples(quiet, 0, quiet.Length);
                }
                var bytes = new byte[samples.Length * 2];
                for (int i = 0; i < samples.Length; i++)
                {
                    short v = (short)(Math.Clamp(samples[i], -1f, 1f) * 32767f);
                    bytes[2 * i] = (byte)v;
                    bytes[2 * i + 1] = (byte)(v >> 8);
                }
                _buffer.AddSamples(bytes, 0, bytes.Length);
            }
        }

        public void Close() { lock (_lock) CloseLocked(); }

        private void CloseLocked()
        {
            var output = _out;
            _out = null;
            _buffer = null;
            try { output?.Dispose(); } catch { /* the device may already be gone */ }
        }

        public void Dispose() => Close();
    }
}
