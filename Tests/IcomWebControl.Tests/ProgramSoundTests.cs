using Icom_Web_Control.Models;
using Icom_Web_Control.Services.Audio;
using Microsoft.Extensions.Logging.Abstractions;
using RadioWebControl.Core.Services.Cw;

namespace IcomWebControl.Tests;

/// <summary>
/// The radio's network sound going to WSJT-X through a virtual cable. The sound source and
/// the Windows device are fakes: no sound is played.
/// </summary>
public class ProgramSoundTests
{
    private const string Cable = "CABLE Input (VB-Audio Virtual C";
    private readonly TestHost.MemorySettings _settings = new();
    private readonly FakeSource _usb = new(), _network = new();
    private readonly FakeOutput _output = new();
    private readonly ReceiveAudioHold _hold;
    private readonly ProgramSoundService _sound;

    public ProgramSoundTests()
    {
        var source = new SwitchedReceiveAudioSource(_settings, _usb, _network, s => new(0, s.IsRunning, ((FakeSource)s).Error, null));
        _hold = new ReceiveAudioHold(source, NullLogger<ReceiveAudioHold>.Instance);
        _sound = new ProgramSoundService(_settings, _hold, _output, NullLogger<ProgramSoundService>.Instance);
    }

    private void Choose(bool full, string? device) => (_settings.Settings.FullNetwork, _settings.Settings.ProgramSoundDevice) = (full, device);

    [Fact]
    public void ItIsOffUntilChosen() => Assert.Equal("", new ApplicationSettings().ProgramSoundDevice);

    [Theory]
    [InlineData(true, "")]
    [InlineData(true, null)]
    [InlineData(false, Cable)]   // the radio's own USB sound device does the job
    public async Task NothingIsOpenedUnlessItIsWanted(bool full, string? device)
    {
        Choose(full, device);
        await _sound.StepAsync();
        Assert.Equal((0, 0), (_output.Opened, _hold.Holds));
        Assert.Equal(new ProgramSoundService.State(null, false, null, 0), _sound.Now);
    }

    [Fact]
    public async Task TheRadiosSoundGoesToTheCableAndStopsWhenSwitchedOff()
    {
        Choose(true, Cable);
        await _sound.StepAsync();
        await _sound.StepAsync();
        Assert.Equal((1, 1, Cable), (_output.Opened, _hold.Holds, _output.Device));
        Assert.True(_sound.Now.Playing);
        _network.Give(new float[480]);
        Assert.Equal(480, _output.Source!.Waiting);

        Choose(false, Cable);
        await _sound.StepAsync();
        Assert.Equal((false, 0), (_output.IsOpen, _hold.Holds));
        Assert.False(_network.IsRunning);
        Assert.False(_sound.Now.Playing);
    }

    [Theory]
    [InlineData("CABLE Input (VB-Audio Virtual C", true)]
    [InlineData("CABLE In 16ch (VB-Audio Virtual", true)]
    [InlineData("CABLE-A Input (VB-Audio Cable A", true)]
    [InlineData("VoiceMeeter Input (VB-Audio Voi", true)]
    [InlineData("Line 1 (Virtual Audio Cable)", true)]
    [InlineData("Speakers (USB Audio CODEC)", false)]
    [InlineData("Speakers (USB Audio Device)", false)]
    [InlineData("PHL 275E1 (NVIDIA High Definiti", false)]
    [InlineData("ICOM VAUDIO-1 (Virtual Audio Cable)", false)]
    [InlineData("Speakers (Radio cable)", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void OnlyVirtualCablesCount(string? device, bool cable) => Assert.Equal(cable, ProgramSoundService.IsCable(device));

    [Theory]
    [InlineData("CABLE Input (VB-Audio Virtual C", true)]
    [InlineData("CABLE In 16ch (VB-Audio Virtual", false)]
    [InlineData("CABLE-A Input (VB-Audio Cable A", false)]
    [InlineData("VoiceMeeter Input (VB-Audio Voi", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void TheOrdinaryCableIsTheOneToChoose(string? device, bool choose) =>
        Assert.Equal(choose, ProgramSoundService.IsTheOneToChoose(device));

    [Fact]
    public async Task ARadiosSoundDeviceIsNeverOpened()
    {
        Choose(true, "Speakers (USB Audio CODEC)");
        await _sound.StepAsync();
        Assert.Equal((0, 0), (_output.Opened, _hold.Holds));
        Assert.Contains("isn't a virtual audio cable", _sound.Now.Problem);
    }

    [Fact]
    public async Task AMissingCableIsSaidAndNotTriedEverySecond()
    {
        Choose(true, Cable);
        _output.Refusal = "It isn't there.";
        await _sound.StepAsync();
        await _sound.StepAsync();
        Assert.Equal((1, 0), (_output.Opened, _hold.Holds));
        Assert.Equal("It isn't there.", _sound.Now.Problem);

        // Another choice is tried at once.
        _output.Refusal = null;
        Choose(true, "Line 1 (Virtual Audio Cable)");
        await _sound.StepAsync();
        Assert.True(_sound.Now.Playing);
    }

    [Fact]
    public async Task ACableThatStopsIsOpenedAgain()
    {
        Choose(true, Cable);
        await _sound.StepAsync();
        _output.Error = "stopped";
        await _sound.StepAsync();
        Assert.Equal((2, 1), (_output.Opened, _hold.Holds));
        Assert.True(_sound.Now.Playing);
    }

    [Fact]
    public async Task NoSoundFromTheRadioIsSaid()
    {
        Choose(true, Cable);
        _network.Error = "The radio's sound stopped.";
        await _sound.StepAsync();
        Assert.Equal((false, "The radio's sound stopped."), (_sound.Now.Playing, _sound.Now.Problem));
        _network.Error = null;
        await _sound.StepAsync();
        Assert.True(_sound.Now.Playing);
    }

    // ── the buffer between the radio's clock and the computer's ────────────────

    // Ten minutes with the clocks 100 parts in a million apart, either way: no gap, and the
    // amount waiting settles instead of running away.
    [Theory]
    [InlineData(1.0001)]
    [InlineData(0.9999)]
    [InlineData(1.0)]
    public void ClocksThatDifferNeverMakeAGap(double radioSpeed)
    {
        var buffer = new SteadyBuffer();
        var frame = new float[960];
        var output = new float[2400];   // 50 ms, as the Windows device asks
        double owed = 0;
        for (int i = 0; i < 12_000; i++)
        {
            for (owed += 2400 * radioSpeed; owed >= 960; owed -= 960) buffer.Write(frame);
            buffer.Read(output);
        }
        Assert.Equal(0, buffer.Gaps);
        Assert.InRange(buffer.Waiting, 48 * 80, 48 * 220);
        Assert.InRange(Math.Abs(buffer.Trim), 0, SteadyBuffer.MaxTrim);
    }

    [Fact]
    public void AToneComesOutCleanAndOnFrequency()
    {
        var buffer = new SteadyBuffer();
        var heard = new List<float>();
        var output = new float[2400];
        long n = 0;
        for (int i = 0; i < 600; i++)
        {
            // The radio a little fast, so it is correcting all the time.
            var frame = new float[2400 + (i % 4 == 0 ? 1 : 0)];
            for (int k = 0; k < frame.Length; k++) frame[k] = (float)(0.5 * Math.Sin(2 * Math.PI * 1500 * n++ / 48000.0));
            buffer.Write(frame);
            buffer.Read(output);
            if (i >= 300) heard.AddRange(output);
        }
        Assert.Equal(0, buffer.Gaps);
        // Within one second, a pure tone is one sine: take the best-fitting one away and
        // what is left is what the buffer added.
        var second = heard.GetRange(0, 48_000);
        double best = double.MaxValue, at = 0;
        for (double f = 1499; f <= 1501; f += 0.01)
        {
            double s = 0, c = 0, all = 0;
            for (int k = 0; k < second.Count; k++)
            {
                double w = 2 * Math.PI * f * k / 48000;
                s += second[k] * Math.Sin(w); c += second[k] * Math.Cos(w); all += second[k] * second[k];
            }
            double left = (all - 2 * (s * s + c * c) / second.Count) / all;
            if (left < best) (best, at) = (left, f);
        }
        Assert.InRange(at, 1499.2, 1500.8);
        Assert.True(10 * Math.Log10(best) < -50, $"what it added is only {-10 * Math.Log10(best):F0} dB down");
    }

    [Fact]
    public void ItWaitsForSomeSoundBeforePlayingAndAgainAfterRunningOut()
    {
        var buffer = new SteadyBuffer();
        var ones = new float[48 * 100];
        Array.Fill(ones, 1f);
        var output = new float[2400];
        buffer.Write(ones);
        buffer.Read(output);
        Assert.All(output, s => Assert.Equal(0f, s));   // 100 ms isn't enough yet
        buffer.Write(ones);
        buffer.Read(output);
        Assert.Equal(1f, output[1200], 3);
        for (int i = 0; i < 5; i++) buffer.Read(output);
        Assert.Equal(1, buffer.Gaps);
        Assert.Equal(0f, output[^1]);
    }

    [Fact]
    public void WhenNothingPlaysOnlyTheNewestSoundIsKept()
    {
        var buffer = new SteadyBuffer();
        for (int i = 0; i < 1000; i++) buffer.Write(new float[960]);
        Assert.InRange(buffer.Waiting, 48 * 149, 48 * 601);
        Assert.Equal(0, buffer.Gaps);
    }

    private sealed class FakeSource : ICwAudioSource
    {
        public string? Error;
        public int SampleRate => 48_000;
        public bool IsRunning { get; private set; }
        public event Action<ReadOnlyMemory<float>>? FrameAvailable;
        public void Give(float[] frame) => FrameAvailable?.Invoke(frame);
        public Task StartAsync(CancellationToken cancellationToken = default) { IsRunning = true; return Task.CompletedTask; }
        public Task StopAsync(CancellationToken cancellationToken = default) { IsRunning = false; return Task.CompletedTask; }
    }

    private sealed class FakeOutput : IProgramSoundOutput
    {
        public int Opened;
        public bool IsOpen;
        public string? Refusal, Device;
        public SteadyBuffer? Source;
        public string? Unavailable => null;
        public string? Error { get; set; }
        public IReadOnlyList<string> Devices() => [Cable];
        public string? Open(string device, SteadyBuffer source)
        {
            Opened++;
            if (Refusal is not null) return Refusal;
            (IsOpen, Error, Device, Source) = (true, null, device, source);
            return null;
        }
        public void Close() => IsOpen = false;
    }
}
