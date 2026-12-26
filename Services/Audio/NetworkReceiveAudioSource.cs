using System.Buffers.Binary;
using System.Threading.Channels;
using Icom_Web_Control.Services.Civ.Lan;
using RadioWebControl.Core.Services.Cw;

namespace Icom_Web_Control.Services.Audio
{
    /// <summary>
    /// The radio's receive audio from its LAN port, in the 10 ms frames the decoders,
    /// the recorder and Remote Audio take. It needs no sound device, so it works the same
    /// on Windows, macOS and Linux.
    ///
    /// Frames go through a bounded queue to a thread of their own, so a slow decoder can
    /// never hold up the network reader.
    /// </summary>
    public sealed class NetworkReceiveAudioSource(CivLinkSelector link, ILogger<NetworkReceiveAudioSource> logger) : ICwAudioSource
    {
        public const int Rate = 48_000;
        public const int FrameSamples = 480;
        private const int QueueCapacity = 100;   // one second

        private readonly object _gate = new();
        private Channel<ReadOnlyMemory<float>>? _queue;
        private Task? _pump;
        private float[] _frame = new float[FrameSamples];
        private int _filled;
        private long _dropped;

        public int SampleRate => Rate;
        public bool IsRunning { get; private set; }
        public event Action<ReadOnlyMemory<float>>? FrameAvailable;
        public long DroppedFrames => Interlocked.Read(ref _dropped);
        public bool DeviceOpen => IsRunning && link.AudioProblem is null;
        public string? CaptureError => IsRunning ? link.AudioProblem : null;
        public string? DeviceName => IsRunning ? "the radio, over the network" : null;

        public Task StartAsync(CancellationToken cancellationToken = default)
        {
            lock (_gate)
            {
                if (IsRunning) return Task.CompletedTask;
                _filled = 0;
                Interlocked.Exchange(ref _dropped, 0);
                var queue = Channel.CreateBounded<ReadOnlyMemory<float>>(
                    new BoundedChannelOptions(QueueCapacity) { FullMode = BoundedChannelFullMode.DropOldest, SingleReader = true },
                    _ => Interlocked.Increment(ref _dropped));
                _queue = queue;
                _pump = Task.Run(() => PumpAsync(queue.Reader));
                IsRunning = true;
                link.AudioReceived += OnAudio;
            }
            logger.LogInformation("Listening to the radio's sound over the network");
            return Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken = default)
        {
            Task? pump;
            lock (_gate)
            {
                if (!IsRunning) return;
                IsRunning = false;
                link.AudioReceived -= OnAudio;
                _queue?.Writer.TryComplete();
                _queue = null;
                pump = _pump;
                _pump = null;
            }
            try { if (pump != null) await pump.WaitAsync(TimeSpan.FromSeconds(2), CancellationToken.None); }
            catch (TimeoutException) { }
            logger.LogInformation("Stopped listening to the radio's sound over the network");
        }

        private void OnAudio(ReadOnlyMemory<byte> pcm)
        {
            lock (_gate)
            {
                if (_queue is not { } queue) return;
                var bytes = pcm.Span;
                for (int i = 0; i + 1 < bytes.Length; i += 2)
                {
                    _frame[_filled++] = BinaryPrimitives.ReadInt16LittleEndian(bytes[i..]) / 32768f;
                    if (_filled < FrameSamples) continue;
                    queue.Writer.TryWrite(_frame);
                    _frame = new float[FrameSamples];
                    _filled = 0;
                }
            }
        }

        private async Task PumpAsync(ChannelReader<ReadOnlyMemory<float>> frames)
        {
            await foreach (var frame in frames.ReadAllAsync())
            {
                // A decoder's fault must not stop the sound for everything else.
                try { FrameAvailable?.Invoke(frame); }
                catch (Exception ex) { logger.LogWarning(ex, "A listener failed on a frame of the radio's sound"); }
            }
        }
    }
}
