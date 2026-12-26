// The source of receive audio for everything that listens: the radio's USB sound
// device or its LAN port, whichever Settings asks for. USB sound is a WinMM device on
// Windows. Elsewhere there is none yet, so the features start and say why they hear nothing.
global using ReceiveAudioSource = Icom_Web_Control.Services.Audio.SwitchedReceiveAudioSource;
#if WINDOWS
global using UsbReceiveAudioSource = Icom_Web_Control.Services.Cw.WaveInCwAudioSource;
#else
global using UsbReceiveAudioSource = Icom_Web_Control.Services.Audio.NoReceiveAudioSource;

using RadioWebControl.Core.Services.Cw;

namespace Icom_Web_Control.Services.Audio
{
    /// <summary>Stands in for the recording device where IWC has no audio yet.</summary>
    public sealed class NoReceiveAudioSource : ICwAudioSource
    {
        public const int Rate = 48_000;

        public int SampleRate => Rate;
        public bool IsRunning { get; private set; }
        public long DroppedFrames => 0;
        public bool DeviceOpen => false;
        public string? DeviceName => null;
        public string? CaptureError { get; private set; }

        public event Action<ReadOnlyMemory<float>>? FrameAvailable { add { } remove { } }

        public Task StartAsync(CancellationToken cancellationToken = default)
        {
            IsRunning = true;
            CaptureError = "The radio's USB sound isn't available on this system yet. With an IC-7300 MkII or IC-9700, Full network operation in Settings → Network → Radio Connection brings it over the network.";
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken = default)
        {
            IsRunning = false;
            return Task.CompletedTask;
        }
    }
}

namespace Icom_Web_Control.Services.Cw
{
    /// <summary>No recording devices to choose from where IWC has no audio yet.</summary>
    public static class CwAudioDevices
    {
        public sealed record Device(int Index, string Name, int Channels);

        public static IReadOnlyList<Device> List() => Array.Empty<Device>();

        public static int IndexFor(string? name) => -1;
    }
}
#endif
