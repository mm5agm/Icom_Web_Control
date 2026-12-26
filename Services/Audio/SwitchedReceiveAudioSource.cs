using RadioWebControl.Core.Services.Cw;

namespace Icom_Web_Control.Services.Audio
{
    /// <summary>
    /// The one source of receive audio: the radio's USB sound device, or with full network
    /// operation on, the radio's LAN port. Everything that listens uses this, so none of it
    /// needs to know which. It never falls back from one to the other.
    /// </summary>
    public sealed class SwitchedReceiveAudioSource : ICwAudioSource, IDisposable
    {
        public const int Rate = 48_000;

        private readonly ISettingsService _settings;
        private readonly ICwAudioSource _usb, _network;
        private readonly Func<ICwAudioSource, Status> _status;
        private readonly SemaphoreSlim _changing = new(1, 1);
        private volatile ICwAudioSource _current;
        private volatile bool _running;

        /// <summary>What the two sources say about themselves beyond ICwAudioSource.</summary>
        internal readonly record struct Status(long DroppedFrames, bool DeviceOpen, string? CaptureError, string? DeviceName);

        public SwitchedReceiveAudioSource(ISettingsService settings, UsbReceiveAudioSource usb, NetworkReceiveAudioSource network,
            Icom_Web_Control.Services.Civ.Lan.CivLinkSelector link, ILogger<SwitchedReceiveAudioSource> logger)
            : this(settings, usb, network, source => source == network
                ? new(network.DroppedFrames, network.DeviceOpen, network.CaptureError, network.DeviceName)
                : new(usb.DroppedFrames, usb.DeviceOpen, usb.CaptureError, usb.DeviceName))
        {
            link.LinkChanged += () => _ = Task.Run(async () =>
            {
                try { await ApplySettingsAsync(); }
                catch (Exception ex) { logger.LogWarning(ex, "Changing where the radio's sound comes from failed"); }
            });
        }

        internal SwitchedReceiveAudioSource(ISettingsService settings, ICwAudioSource usb, ICwAudioSource network, Func<ICwAudioSource, Status> status)
        {
            _settings = settings;
            _usb = usb;
            _network = network;
            _status = status;
            _current = usb;
            _usb.FrameAvailable += FromUsb;
            _network.FrameAvailable += FromNetwork;
        }

        public int SampleRate => Rate;
        public bool IsRunning => _running;
        public event Action<ReadOnlyMemory<float>>? FrameAvailable;
        public long DroppedFrames => _status(_current).DroppedFrames;
        public bool DeviceOpen => _status(_current).DeviceOpen;
        public string? CaptureError => _status(_current).CaptureError;
        public string? DeviceName => _status(_current).DeviceName;

        // Only the one in use is running, but a last frame can still arrive from the other.
        private void FromUsb(ReadOnlyMemory<float> frame) { if (_current == _usb) FrameAvailable?.Invoke(frame); }
        private void FromNetwork(ReadOnlyMemory<float> frame) { if (_current == _network) FrameAvailable?.Invoke(frame); }

        private async Task<ICwAudioSource> WantedAsync() => (await _settings.GetSettingsAsync()).FullNetwork ? _network : _usb;

        public async Task StartAsync(CancellationToken cancellationToken = default)
        {
            await _changing.WaitAsync(cancellationToken);
            try
            {
                if (_running) return;
                _current = await WantedAsync();
                await _current.StartAsync(cancellationToken);
                _running = true;
            }
            finally { _changing.Release(); }
        }

        public async Task StopAsync(CancellationToken cancellationToken = default)
        {
            await _changing.WaitAsync(CancellationToken.None);
            try
            {
                if (!_running) return;
                _running = false;
                await _current.StopAsync(cancellationToken);
            }
            finally { _changing.Release(); }
        }

        /// <summary>After the settings change: anything listening now moves to the source it asks for.</summary>
        public async Task ApplySettingsAsync()
        {
            await _changing.WaitAsync();
            try
            {
                var wanted = await WantedAsync();
                if (!_running || wanted == _current) return;
                await _current.StopAsync();
                _current = wanted;
                await wanted.StartAsync();
            }
            finally { _changing.Release(); }
        }

        public void Dispose()
        {
            _usb.FrameAvailable -= FromUsb;
            _network.FrameAvailable -= FromNetwork;
        }
    }
}
