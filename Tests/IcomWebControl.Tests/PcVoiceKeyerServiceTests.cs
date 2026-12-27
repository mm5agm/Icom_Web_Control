using System.Reflection;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.VoiceKeyer;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

/// <summary>
/// The PC voice keyer keys the radio, so these pin when it may and when it
/// must let go. A fake radio records every key and unkey; a fake sound device
/// plays nothing.
/// </summary>
public class PcVoiceKeyerServiceTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "IcomWebControl.Tests", "pcvk-" + Guid.NewGuid().ToString("N"));
    private readonly FakeAudio _audio = new();
    private readonly FakeRadio _radio;
    private readonly IRadioController _radioProxy;
    private readonly RadioStateService _state;
    private readonly TestHost.MemorySettings _settings;
    private readonly PcVoiceMessageStore _store;
    private readonly PcVoiceKeyerService _keyer;

    public PcVoiceKeyerServiceTests()
    {
        var (_, state, settings, _) = TestHost.NewControllerWithHub(new ReplayCivClient(CivRecording.Load()));
        _state = state;
        _settings = settings;
        _state.ModeA = "USB";
        _state.ActiveVfo = 0;
        _radioProxy = FakeRadio.Create(out _radio);
        _store = new PcVoiceMessageStore(_dir);
        _keyer = new PcVoiceKeyerService(_radioProxy, _state, _settings, _store, _audio, NullLogger<PcVoiceKeyerService>.Instance,
            () => _inTheIcom);
    }

    // What Windows says is inside the Icom (by USB hub). The fake audio's
    // "Speakers (USB Audio CODEC)" is the Icom's unless a test changes this.
    private Icom_Web_Control.Services.Audio.RadioAudioDevices.Found _inTheIcom = Icom(
        outputs: new[] { "Speakers (USB Audio CODEC)" }, inputs: new[] { "Microphone (2- USB Audio CODEC )" });

    private static Icom_Web_Control.Services.Audio.RadioAudioDevices.Found Icom(string[] outputs, string[] inputs) =>
        new(new HashSet<string>(inputs, StringComparer.OrdinalIgnoreCase),
            new HashSet<string>(outputs, StringComparer.OrdinalIgnoreCase));

    public void Dispose()
    {
        try { Directory.Delete(_dir, true); } catch { }
    }

    private async Task<string> RecordOne(double seconds = 2)
    {
        _audio.NextSeconds = seconds;
        Assert.True((await _keyer.StartRecordingAsync()).Ok);
        var m = await _keyer.StopRecordingAsync("CQ");
        Assert.NotNull(m);
        return m!.Id;
    }

    [Fact]
    public async Task RecordingNeverKeysTheRadio()
    {
        await RecordOne();
        Assert.Empty(_radio.Transmits);
        Assert.Single(_store.List());
    }

    // The sound would go nowhere, so the radio isn't keyed either.
    [Fact]
    public async Task NothingIsKeyedWithFullNetworkOperation()
    {
        var id = await RecordOne();
        _settings.Settings.FullNetwork = true;
        var (ok, _, error) = await _keyer.PlayAsync(id, default);
        Assert.False(ok);
        Assert.Contains("over the network", error);
        Assert.Empty(_radio.Transmits);
    }

    [Fact]
    public async Task WithTransmittingOverTheNetworkAMessageGoesThereAndLetsGoAtTheEnd()
    {
        var id = await RecordOne();
        await File.WriteAllBytesAsync(_store.PathFor(id), NetworkTransmitSoundTests.Wav(new short[4800]));
        _settings.Settings.FullNetwork = true;
        string? problem = "The network is down.";
        var network = new Icom_Web_Control.Services.Audio.NetworkTransmitSound(() => problem, () => _radio.Transmits.LastOrDefault(),
            () => false, () => false, _ => true, NullLogger.Instance);
        var keyer = new PcVoiceKeyerService(_radioProxy, _state, _settings, _store, _audio, NullLogger<PcVoiceKeyerService>.Instance, () => _inTheIcom, network);

        Assert.Equal(problem, (await keyer.PlayAsync(id, default)).Error);
        Assert.Empty(_radio.Transmits);

        problem = null;
        var (ok, _, error) = await keyer.PlayAsync(id, default);
        Assert.True(ok, error);
        Assert.Null(_audio.PlayedTo);
        Assert.Equal(new[] { true }, _radio.Transmits);
        for (long t = 0; t <= 500; t += 20) network.Step(t);
        await WaitFor(() => _radio.Transmits.Count == 2);
        Assert.Equal(new[] { true, false }, _radio.Transmits);
    }

    [Fact]
    public async Task PlayKeysThenPlaysToTheRadioDeviceAndUnkeysWhenTheSoundEnds()
    {
        var id = await RecordOne();
        var (ok, _, error) = await _keyer.PlayAsync(id, default);
        Assert.True(ok, error);
        Assert.Equal(new[] { true }, _radio.Transmits);
        Assert.Equal("Speakers (USB Audio CODEC)", _audio.PlayedTo);
        Assert.Equal(id, _keyer.PlayingId);

        _audio.End();
        await WaitFor(() => _radio.Transmits.Count == 2);
        Assert.Equal(new[] { true, false }, _radio.Transmits);
        Assert.Null(_keyer.PlayingId);
    }

    [Fact]
    public async Task ClosingWithTheShutdownDeadlinePassedStillUnkeysAndDoesNotThrow()
    {
        // The host cancels the StopAsync token after 2 s. That used to make
        // the gate wait throw "A task was canceled" (shown as a Startup Error)
        // and skip the unkey.
        var id = await RecordOne();
        Assert.True((await _keyer.PlayAsync(id, default)).Ok);

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await ((Microsoft.Extensions.Hosting.IHostedService)_keyer).StopAsync(cts.Token);

        Assert.Equal(new[] { true, false }, _radio.Transmits);
        Assert.Null(_keyer.PlayingId);
    }

    [Theory]
    [InlineData("CW")]
    [InlineData("RTTY")]
    [InlineData("USB-D")]
    [InlineData("")]
    public async Task NeverKeysOutsideAPhoneMode(string mode)
    {
        var id = await RecordOne();
        _state.ModeA = mode;
        var (ok, status, _) = await _keyer.PlayAsync(id, default);
        Assert.False(ok);
        Assert.Equal(409, status);
        Assert.Empty(_radio.Transmits);
        Assert.Null(_audio.PlayedTo);
    }

    [Fact]
    public async Task UsesTheTransmitVfoInSplit()
    {
        var id = await RecordOne();
        _state.ModeA = "USB";
        _state.ModeB = "CW";
        _state.SplitMode = 1;
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        Assert.Empty(_radio.Transmits);
    }

    [Fact]
    public async Task RefusesWhenTheRadioIsNotConnected()
    {
        var id = await RecordOne();
        _radio.Connected = false;
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        Assert.Empty(_radio.Transmits);
    }

    [Fact]
    public async Task RefusesAndPlaysNothingWhenTheLinkCantTransmit()
    {
        // Playing anyway would transmit by VOX if the USB lead is in too.
        var id = await RecordOne();
        _radio.Refusal = "Not over the network yet.";
        var (ok, _, error) = await _keyer.PlayAsync(id, default);
        Assert.False(ok);
        Assert.Equal("Not over the network yet.", error);
        Assert.Empty(_radio.Transmits);
    }

    [Fact]
    public async Task RefusesWhileTheRadioIsAlreadyTransmitting()
    {
        var id = await RecordOne();
        _state.IsTransmitting = true;
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        Assert.Empty(_radio.Transmits);
    }

    [Fact]
    public async Task RefusesWithNoRadioSoundDeviceRatherThanPlayingToTheSpeakers()
    {
        var id = await RecordOne();
        _audio.Outputs = new[] { "Speakers (Realtek Audio)" };
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        Assert.Empty(_radio.Transmits);
        Assert.Null(_audio.PlayedTo);
    }

    [Fact]
    public async Task ASavedDeviceThatIsUnpluggedIsRefusedNotSwappedForAnother()
    {
        var id = await RecordOne();
        _settings.Settings.PcVoiceKeyerOutputDeviceName = "Speakers (2- USB Audio CODEC)";
        Assert.Null(await _keyer.OutputDeviceAsync());
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        Assert.Empty(_radio.Transmits);
    }

    [Theory]
    [InlineData((byte)0x00, false)]  // MIC
    [InlineData((byte)0x02, false)]  // ACC
    [InlineData((byte)0x01, true)]   // USB
    [InlineData((byte)0x03, true)]   // MIC,USB
    public async Task OnTheMkIIDataOffModMustIncludeUsb(byte dataOffMod, bool plays)
    {
        var id = await RecordOne();
        _radio.Model = "IC-7300MK2";
        _radio.Menu[84] = new[] { dataOffMod };
        _radio.Menu[85] = new byte[] { 0x01 };
        Assert.Equal(plays, (await _keyer.PlayAsync(id, default)).Ok);
        Assert.Equal(plays ? new[] { true } : Array.Empty<bool>(), _radio.Transmits);
        await _keyer.StopAsync();
    }

    [Fact]
    public async Task AnUnreadableDataOffModIsRefused()
    {
        var id = await RecordOne();
        _radio.Model = "IC-7300MK2";
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        Assert.Empty(_radio.Transmits);
    }

    [Fact]
    public async Task StopUnkeys()
    {
        var id = await RecordOne();
        Assert.True((await _keyer.PlayAsync(id, default)).Ok);
        await _keyer.StopAsync();
        Assert.Equal(new[] { true, false }, _radio.Transmits);
        Assert.True(_audio.Stopped);
        // The sound ending afterwards doesn't unkey a second time.
        _audio.End();
        await Task.Delay(100);
        Assert.Equal(new[] { true, false }, _radio.Transmits);
    }

    [Fact]
    public async Task TheWatchdogUnkeysIfTheSoundNeverEnds()
    {
        var id = await RecordOne(seconds: 0.4);
        Assert.True((await _keyer.PlayAsync(id, default)).Ok);
        await WaitFor(() => _radio.Transmits.Count == 2, TimeSpan.FromSeconds(0.4 + PcVoiceKeyerService.WatchdogMarginSeconds + 3));
        Assert.Equal(new[] { true, false }, _radio.Transmits);
        Assert.Null(_keyer.PlayingId);
    }

    [Fact]
    public async Task ASoundDeviceErrorUnkeysAtOnce()
    {
        var id = await RecordOne();
        _audio.PlayError = "The sound device isn't plugged in.";
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        Assert.Equal(new[] { true, false }, _radio.Transmits);
        Assert.Null(_keyer.PlayingId);
    }

    [Fact]
    public async Task ClosingIwcUnkeys()
    {
        var id = await RecordOne();
        Assert.True((await _keyer.PlayAsync(id, default)).Ok);
        await ((IHostedService)_keyer).StopAsync(default);
        Assert.Equal(new[] { true, false }, _radio.Transmits);
    }

    [Fact]
    public async Task OnlyOneMessageAtATimeAndNoneWhileRecording()
    {
        var id = await RecordOne();
        Assert.True((await _keyer.PlayAsync(id, default)).Ok);
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        Assert.False((await _keyer.StartRecordingAsync()).Ok);
        await _keyer.StopAsync();

        Assert.True((await _keyer.StartRecordingAsync()).Ok);
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        await _keyer.StopAsync();
        Assert.Equal(new[] { true, false }, _radio.Transmits);
    }

    [Fact]
    public async Task APlayingMessageCannotBeDeleted()
    {
        var id = await RecordOne();
        Assert.True((await _keyer.PlayAsync(id, default)).Ok);
        Assert.False(_keyer.Delete(id));
        await _keyer.StopAsync();
        Assert.True(_keyer.Delete(id));
        Assert.Empty(_store.List());
    }

    [Fact]
    public async Task TheRadiosCodecIsNeverOfferedAsAMicrophone()
    {
        Assert.Equal(new[] { "Microphone (Webcam)" }, _keyer.Microphones());
        await RecordOne();
        Assert.Equal("Microphone (Webcam)", _audio.RecordedFrom);
    }

    // Colin's shack, 2026-12-05: the IC-7300MK2's sound card is a C-Media
    // "USB Audio Device"; the "USB AUDIO  CODEC" is the FTdx101MP's. Playing
    // Mary to the first CODEC keyed the MK2 with no audio.
    [Fact]
    public async Task PlaysToTheSoundDeviceInsideTheIcomNotAYaesusCodec()
    {
        _audio.Outputs = new[] { "Speakers (USB AUDIO  CODEC)", "Speakers (3- USB Audio Device)", "Speakers (QSB)" };
        _inTheIcom = Icom(outputs: new[] { "Speakers (3- USB Audio Device)" }, inputs: new[] { "Microphone (3- USB Audio Device)" });
        Assert.Equal("Speakers (3- USB Audio Device)", await _keyer.OutputDeviceAsync());
    }

    [Fact]
    public async Task ACodecThatIsNotInsideTheIcomIsNeverChosenOnItsOwn()
    {
        var id = await RecordOne();
        _audio.Outputs = new[] { "Speakers (Realtek Audio)", "Speakers (USB AUDIO  CODEC)" };
        _inTheIcom = Icom(outputs: Array.Empty<string>(), inputs: Array.Empty<string>());
        Assert.Null(await _keyer.OutputDeviceAsync());
        Assert.False((await _keyer.PlayAsync(id, default)).Ok);
        Assert.Empty(_radio.Transmits);
    }

    [Fact]
    public async Task ACodecChosenUnderSetupIsStillUsed()
    {
        _audio.Outputs = new[] { "Speakers (USB AUDIO  CODEC)", "Speakers (3- USB Audio Device)" };
        _inTheIcom = Icom(outputs: new[] { "Speakers (3- USB Audio Device)" }, inputs: Array.Empty<string>());
        _settings.Settings.PcVoiceKeyerOutputDeviceName = "Speakers (USB AUDIO  CODEC)";
        Assert.Equal("Speakers (USB AUDIO  CODEC)", await _keyer.OutputDeviceAsync());
    }

    [Fact]
    public void NeitherTheIcomsSoundDeviceNorAnyCodecIsOfferedAsAMicrophone()
    {
        _audio.Inputs = new[] { "Microphone (UGREEN Camera Audio)", "Line (USB AUDIO  CODEC)", "Microphone (3- USB Audio Device)" };
        _inTheIcom = Icom(outputs: Array.Empty<string>(), inputs: new[] { "Microphone (3- USB Audio Device)" });
        Assert.Equal(new[] { "Microphone (UGREEN Camera Audio)" }, _keyer.Microphones());
    }

    [Fact]
    public void AShortenedWindowsNameStillMatches()
    {
        var found = Icom(outputs: new[] { "Speakers (3- USB Audio Device) [Icom IC-7300MK2]" }, inputs: Array.Empty<string>());
        Assert.True(found.IsRadio("Speakers (3- USB Audio Device) [I", input: false));
        Assert.False(found.IsRadio("Speakers", input: false));
    }

    [Fact]
    public async Task WithOnlyTheRadiosCodecThereIsNothingToRecordFrom()
    {
        _audio.Inputs = new[] { "Microphone (USB Audio CODEC)" };
        var (ok, _, error) = await _keyer.StartRecordingAsync();
        Assert.False(ok);
        Assert.Contains("browser", error);
        Assert.Null(_audio.RecordedFrom);
    }

    [Fact]
    public async Task ASavedMicrophoneThatIsUnpluggedIsNotSwappedForAnother()
    {
        _settings.Settings.PcVoiceKeyerInputDeviceName = "Headset Microphone";
        Assert.Null(await _keyer.MicrophoneAsync());
        Assert.False((await _keyer.StartRecordingAsync()).Ok);
    }

    [Fact]
    public async Task AVeryShortRecordingIsNotKept()
    {
        _audio.NextSeconds = 0.1;
        Assert.True((await _keyer.StartRecordingAsync()).Ok);
        Assert.Null(await _keyer.StopRecordingAsync("x"));
        Assert.Empty(_store.List());
        Assert.Empty(Directory.GetFiles(_dir, "*.wav"));
    }

    [Fact]
    public async Task WithNoSoundOnThisComputerNothingKeys()
    {
        var store = new PcVoiceMessageStore(_dir);
        var keyer = new PcVoiceKeyerService(_radioProxy, _state, _settings, store, new UnavailablePcVoiceAudio(),
            NullLogger<PcVoiceKeyerService>.Instance);
        var (_, _, refusal) = keyer.Check();
        Assert.NotNull(refusal);
        Assert.False((await keyer.StartRecordingAsync()).Ok);
        Assert.Empty(_radio.Transmits);
        await Task.CompletedTask;
    }

    private static async Task WaitFor(Func<bool> condition, TimeSpan? limit = null)
    {
        var until = DateTime.UtcNow + (limit ?? TimeSpan.FromSeconds(3));
        while (!condition() && DateTime.UtcNow < until) await Task.Delay(20);
        Assert.True(condition());
    }

    private sealed class FakeAudio : IPcVoiceAudio
    {
        private Action? _ended;
        private string? _recordPath;
        public double NextSeconds = 2;
        public string? PlayError;
        public string? PlayedTo;
        public bool Stopped;
        public IReadOnlyList<string> Outputs = new[] { "Speakers (Realtek Audio)", "Speakers (USB Audio CODEC)" };

        public string? Unavailable => null;
        public IReadOnlyList<string> Inputs = new[] { "Microphone (2- USB Audio CODEC )", "Microphone (Webcam)" };
        public string? RecordedFrom;
        public IReadOnlyList<string> InputDevices() => Inputs;
        public IReadOnlyList<string> OutputDevices() => Outputs;
        public double RecordLevel => 0;
        public bool Recording => _recordPath is not null;

        public string? StartRecording(string? inputDevice, string path) { RecordedFrom = inputDevice; _recordPath = path; return null; }

        public RecordedSound? StopRecording()
        {
            if (_recordPath is null) return null;
            File.WriteAllBytes(_recordPath, new byte[] { 1, 2, 3 });
            _recordPath = null;
            return new RecordedSound(NextSeconds, -6);
        }

        public (RecordedSound? Sound, string? Error) Import(Stream wav, string path, double maxSeconds) => (null, "not in tests");

        public string? Play(string path, string outputDevice, Action ended)
        {
            if (PlayError is not null) return PlayError;
            PlayedTo = outputDevice;
            _ended = ended;
            Stopped = false;
            return null;
        }

        public void StopPlaying() => Stopped = true;

        public void End() => _ended?.Invoke();
    }

    /// <summary>
    /// A radio with only what the voice keyer uses; every other member returns
    /// its default. It has no bus, so nothing can reach a real radio.
    /// </summary>
    public class FakeRadio : DispatchProxy
    {
        public bool Connected = true;
        public string? Model;
        public string? Refusal;
        public readonly Dictionary<int, byte[]> Menu = new();
        private readonly List<bool> _transmits = new();
        public List<bool> Transmits { get { lock (_transmits) return _transmits.ToList(); } }

        public static IRadioController Create(out FakeRadio fake)
        {
            var proxy = DispatchProxy.Create<IRadioController, FakeRadio>();
            fake = (FakeRadio)(object)proxy;
            return proxy;
        }

        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            switch (method!.Name)
            {
                case "get_IsConnected": return Connected;
                case "get_ModelId": return Model;
                case "get_TransmitRefusal": return Refusal;
                case nameof(IRadioController.SetTransmitAsync):
                    lock (_transmits) _transmits.Add((bool)args![0]!);
                    return Task.CompletedTask;
                case nameof(IRadioController.ReadMenuItemAsync):
                    return Task.FromResult(Menu.TryGetValue((int)args![0]!, out var v) ? v : null);
            }
            var type = method.ReturnType;
            if (type == typeof(Task)) return Task.CompletedTask;
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Task<>))
            {
                var inner = type.GetGenericArguments()[0];
                var value = inner.IsValueType ? Activator.CreateInstance(inner) : null;
                return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(inner).Invoke(null, new[] { value });
            }
            return type.IsValueType && type != typeof(void) ? Activator.CreateInstance(type) : null;
        }
    }
}
