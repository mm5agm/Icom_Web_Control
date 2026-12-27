using System.Buffers.Binary;
using Icom_Web_Control.Services.Audio;
using NAudio.Wave;

namespace Icom_Web_Control.Services.Voice
{
    /// <summary>Another program's sound out of a virtual cable on Windows (WinMM through NAudio). Opened by name only, never the default.</summary>
    public sealed class NAudioProgramSoundInput(ILogger<NAudioProgramSoundInput> logger) : IProgramSoundInput, IDisposable
    {
        private readonly object _lock = new();
        private volatile WaveInEvent? _in;

        public string? Unavailable => null;
        public string? Error { get; private set; }
        public IReadOnlyList<string> Devices() => MicrophoneCapture.ListInputDevices().Select(d => d.Name).ToList();

        public string? Open(string device, Action<ReadOnlyMemory<float>> onSound)
        {
            lock (_lock)
            {
                CloseLocked();
                Error = null;
                int index = MicrophoneCapture.FindDeviceIndex(device);
                if (index < 0) return $"The sound device \"{device}\" isn't there. If you have just installed it, restart the computer.";
                var input = new WaveInEvent { DeviceNumber = index, WaveFormat = new WaveFormat(AudioConstants.SampleRate, 16, 1), BufferMilliseconds = 20, NumberOfBuffers = 5 };
                try
                {
                    var samples = Array.Empty<float>();
                    input.DataAvailable += (_, e) =>
                    {
                        if (_in != input) return;
                        int n = e.BytesRecorded / 2;
                        if (samples.Length < n) samples = new float[n];
                        for (int i = 0; i < n; i++) samples[i] = BinaryPrimitives.ReadInt16LittleEndian(e.Buffer.AsSpan(2 * i)) / 32768f;
                        onSound(samples.AsMemory(0, n));
                    };
                    input.RecordingStopped += (_, e) =>
                    {
                        if (_in != input) return;
                        if (e.Exception != null) logger.LogWarning(e.Exception, "{Device} stopped", device);
                        Error = $"The sound device \"{device}\" stopped.";
                    };
                    input.StartRecording();
                    _in = input;
                    return null;
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Couldn't open {Device}", device);
                    input.Dispose();
                    return $"Couldn't open the sound device \"{device}\".";
                }
            }
        }

        public void Close() { lock (_lock) CloseLocked(); }

        private void CloseLocked()
        {
            var input = _in;
            _in = null;
            try { input?.Dispose(); } catch { /* the device may already be gone */ }
        }

        public void Dispose() => Close();
    }
}
