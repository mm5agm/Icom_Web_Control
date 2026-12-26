using System.Buffers.Binary;
using Icom_Web_Control.Services.Audio;
using NAudio.Wave;

namespace Icom_Web_Control.Services.Voice
{
    /// <summary>The radio's sound into a virtual cable on Windows (WinMM through NAudio). Opened by name only, never the default.</summary>
    public sealed class NAudioProgramSoundOutput(ILogger<NAudioProgramSoundOutput> logger) : IProgramSoundOutput, IDisposable
    {
        private readonly object _lock = new();
        private WaveOutEvent? _out;

        public string? Unavailable => null;
        public string? Error { get; private set; }
        public IReadOnlyList<string> Devices() => AudioOutput.ListOutputDevices().Select(d => d.Name).ToList();

        public string? Open(string device, SteadyBuffer source)
        {
            lock (_lock)
            {
                CloseLocked();
                Error = null;
                int index = AudioOutput.FindDeviceIndex(device);
                if (index < 0) return $"The sound device \"{device}\" isn't there. If you have just installed it, restart the computer.";
                var output = new WaveOutEvent { DeviceNumber = index, DesiredLatency = 200, NumberOfBuffers = 4 };
                try
                {
                    output.PlaybackStopped += (_, e) =>
                    {
                        if (_out != output) return;
                        if (e.Exception != null) logger.LogWarning(e.Exception, "{Device} stopped", device);
                        Error = $"The sound device \"{device}\" stopped.";
                    };
                    output.Init(new Player(source));
                    output.Play();
                    _out = output;
                    return null;
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Couldn't open {Device}", device);
                    output.Dispose();
                    return $"Couldn't open the sound device \"{device}\".";
                }
            }
        }

        public void Close() { lock (_lock) CloseLocked(); }

        private void CloseLocked()
        {
            var output = _out;
            _out = null;
            try { output?.Dispose(); } catch { /* the device may already be gone */ }
        }

        public void Dispose() => Close();

        private sealed class Player(SteadyBuffer source) : IWaveProvider
        {
            private float[] _samples = [];
            public WaveFormat WaveFormat { get; } = new(48_000, 16, 1);

            public int Read(byte[] buffer, int offset, int count)
            {
                int n = count / 2;
                if (_samples.Length < n) _samples = new float[n];
                source.Read(_samples.AsSpan(0, n));
                for (int i = 0; i < n; i++)
                    BinaryPrimitives.WriteInt16LittleEndian(buffer.AsSpan(offset + 2 * i), (short)(Math.Clamp(_samples[i], -1f, 1f) * 32767f));
                return n * 2;
            }
        }
    }
}
