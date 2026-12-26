using Icom_Web_Control.Services.Audio;
using RadioWebControl.Core.Services.Cw;

namespace IcomWebControl.Tests;

/// <summary>Which of the two sources of receive audio is used. Both are fakes.</summary>
public class SwitchedReceiveAudioSourceTests
{
    private readonly TestHost.MemorySettings _settings = new();
    private readonly Fake _usb = new(), _network = new();
    private readonly SwitchedReceiveAudioSource _audio;
    private int _heard;

    public SwitchedReceiveAudioSourceTests()
    {
        _audio = new SwitchedReceiveAudioSource(_settings, _usb, _network, s => new(0, s.IsRunning, ((Fake)s).Error, null));
        _audio.FrameAvailable += _ => _heard++;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OnlyTheChosenOneIsOpened(bool network)
    {
        _settings.Settings.FullNetwork = network;
        await _audio.StartAsync();
        Assert.Equal((!network, network), (_usb.IsRunning, _network.IsRunning));
        _usb.Give();
        _network.Give();
        Assert.Equal(1, _heard);
        await _audio.StopAsync();
        Assert.False(_usb.IsRunning || _network.IsRunning || _audio.IsRunning);
    }

    [Fact]
    public async Task ChangingTheSwitchMovesWhoeverIsListening()
    {
        await _audio.StartAsync();
        _settings.Settings.FullNetwork = true;
        await _audio.ApplySettingsAsync();
        Assert.Equal((false, true), (_usb.IsRunning, _network.IsRunning));
        _settings.Settings.FullNetwork = false;
        await _audio.ApplySettingsAsync();
        Assert.Equal((true, false), (_usb.IsRunning, _network.IsRunning));
        Assert.True(_audio.IsRunning);
    }

    [Fact]
    public async Task ChangingItWithNobodyListeningOpensNothing()
    {
        _settings.Settings.FullNetwork = true;
        await _audio.ApplySettingsAsync();
        Assert.False(_usb.IsRunning || _network.IsRunning);
    }

    [Fact]
    public async Task NoSoundOverTheNetworkIsSaidAndUsbStaysShut()
    {
        _settings.Settings.FullNetwork = true;
        _network.Error = "no sound";
        await _audio.StartAsync();
        Assert.Equal("no sound", _audio.CaptureError);
        Assert.False(_usb.IsRunning);
    }

    private sealed class Fake : ICwAudioSource
    {
        public string? Error;
        public int SampleRate => 48_000;
        public bool IsRunning { get; private set; }
        public event Action<ReadOnlyMemory<float>>? FrameAvailable;
        public void Give() => FrameAvailable?.Invoke(new float[480]);
        public Task StartAsync(CancellationToken cancellationToken = default) { IsRunning = true; return Task.CompletedTask; }
        public Task StopAsync(CancellationToken cancellationToken = default) { IsRunning = false; return Task.CompletedTask; }
    }
}
