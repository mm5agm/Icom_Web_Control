using System.Buffers.Binary;
using Icom_Web_Control.Services.Audio;
using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Civ.Lan;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

/// <summary>
/// Sound sent to the radio over the network is transmitted, so these pin when it may go,
/// whose it is, and what the packets look like. The radio is simulated.
/// </summary>
public class NetworkTransmitSoundTests
{
    private string? _problem;
    private bool _held, _operator, _program, _linkUp = true;
    private readonly List<short[]> _sent = new();
    private readonly NetworkTransmitSound _sound;

    public NetworkTransmitSoundTests() =>
        _sound = new(() => _problem, () => _held, () => _operator, () => _program, pcm =>
        {
            if (!_linkUp) return false;
            var s = new short[pcm.Length / 2];
            for (int i = 0; i < s.Length; i++) s[i] = BinaryPrimitives.ReadInt16LittleEndian(pcm[(2 * i)..]);
            _sent.Add(s);
            return true;
        }, NullLogger.Instance);

    internal static byte[] Wav(short[] samples, int rate = 48000, bool extra = false)
    {
        using var ms = new MemoryStream();
        var w = new BinaryWriter(ms);
        w.Write("RIFF"u8); w.Write(0); w.Write("WAVE"u8);
        w.Write("fmt "u8); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
        if (extra) { w.Write("LIST"u8); w.Write(3); w.Write(new byte[4]); }   // odd length, so padded
        w.Write("data"u8); w.Write(samples.Length * 2);
        foreach (var s in samples) w.Write(s);
        return ms.ToArray();
    }

    private static float[] Level(float v, int ms) => Enumerable.Repeat(v, 48 * ms).ToArray();
    private bool Heard(short about) => _sent.Any(b => b.Any(s => Math.Abs(s - about) < 200));

    /// <summary>Runs from one time to another, writing 20 ms from each source at each step.</summary>
    private void Run(long from, long to, float mic = 0, float program = 0)
    {
        for (long t = from; t < to; t += 20)
        {
            if (mic != 0) _sound.Write(Level(mic, 20));
            if (program != 0) _sound.WriteProgram(Level(program, 20));
            _sound.Step(t);
        }
    }

    [Fact]
    public void NothingIsSentUnlessTheRadioIsKeyed()
    {
        _sound.Open();
        _operator = _program = true;
        Run(0, 1000, mic: 0.5f, program: 0.5f);
        Assert.Empty(_sent);
    }

    [Fact]
    public void SoundFromBeforeTheRadioWasKeyedIsNeverSent()
    {
        _sound.Open();
        _operator = true;
        Run(0, 500, mic: 0.5f);
        _held = true;
        Run(500, 1500);
        Assert.False(Heard(16383));
    }

    [Fact]
    public void BlocksKeepUpWithTheClockAndALongStopIsSkipped()
    {
        _held = true;
        Run(1000, 2000);
        Assert.InRange(_sent.Count, 50, 53);
        Assert.All(_sent, b => Assert.Equal(960, b.Length));
        _sent.Clear();
        _sound.Step(5000);   // the PC was busy for 3 s
        Assert.InRange(_sent.Count, 1, 3);
    }

    [Theory]
    [InlineData(true, false, 8191)]   // the operator's own transmission: never the program's sound
    [InlineData(false, true, 16383)]  // WSJT-X's: never the microphone
    [InlineData(false, false, 0)]     // neither
    public void EachTransmissionCarriesOnlyItsOwnSound(bool operatorKeyed, bool programKeyed, short expected)
    {
        _sound.Open();
        (_operator, _program, _held) = (operatorKeyed, programKeyed, true);
        Run(0, 1000, mic: 0.25f, program: 0.5f);
        Assert.Equal(expected == 8191, Heard(8191));
        Assert.Equal(expected == 16383, Heard(16383));
        Assert.True(_sent.Count > 40);
    }

    [Fact]
    public void AClosedMicrophoneIsNotSent()
    {
        _sound.Open();
        _sound.Close();
        _operator = _held = true;
        Run(0, 1000, mic: 0.5f);
        Assert.False(Heard(16383));
    }

    [Fact]
    public async Task AMessagePlaysWholeThenEndsOnceAfterSilence()
    {
        var path = Path.GetTempFileName();
        try
        {
            await File.WriteAllBytesAsync(path, Wav(Enumerable.Repeat((short)1000, 4800).ToArray(), extra: true));
            int ended = 0;
            Assert.Contains("isn't transmitting", _sound.Play(path, () => ended++));
            _held = true;
            Assert.Null(_sound.Play(path, () => Interlocked.Increment(ref ended)));
            Run(0, 200);
            Assert.InRange(_sent.Sum(b => b.Count(s => Math.Abs(s - 1000) <= 1)), 4800, 4800);
            await Task.Delay(50);
            Assert.Equal(0, ended);
            Run(200, 1000);
            await Task.Delay(100);
            Assert.Equal(1, ended);
        }
        finally { File.Delete(path); }
    }

    [Theory]
    [InlineData("unkeyed", 1)]
    [InlineData("link lost", 1)]
    [InlineData("stopped", 0)]   // whoever stops it unkeys the radio
    public async Task AMessageThatCantGoOnEnds(string how, int times)
    {
        var path = Path.GetTempFileName();
        try
        {
            await File.WriteAllBytesAsync(path, Wav(new short[480000]));
            int ended = 0;
            _held = true;
            Assert.Null(_sound.Play(path, () => Interlocked.Increment(ref ended)));
            Run(0, 200);
            if (how == "unkeyed") _held = false;
            if (how == "link lost") _linkUp = false;
            if (how == "stopped") _sound.StopPlaying();
            Run(200, 400);
            await Task.Delay(100);
            Assert.Equal(times, ended);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void OnlyTheRightKindOfFileIsPlayed()
    {
        Assert.Equal(3, NetworkTransmitSound.ReadWav(Wav([1, 2, 3])).Length);
        Assert.Throws<InvalidDataException>(() => NetworkTransmitSound.ReadWav(Wav([1, 2, 3], rate: 44100)));
        Assert.Throws<InvalidDataException>(() => NetworkTransmitSound.ReadWav([1, 2, 3]));
    }

    [Fact]
    public void AProblemIsReportedOnceItIsNew()
    {
        _problem = "a";
        Assert.Equal("a", _sound.Open());
        Assert.Null(_sound.Error);
        _problem = "b";
        Assert.Equal("b", _sound.Error);
    }

    // ── the link ─────────────────────────────────────────────────────────

    private static byte[] Ptt(byte on) => [0xFE, 0xFE, FakeLanRadio.Address, 0xE0, 0x1C, 0x00, on, 0xFD];
    private static CivNetworkBusService Bus(LanLink link) => new(link, NullLogger<CivNetworkBusService>.Instance);

    [Fact]
    public async Task TheLinkSendsSoundOnlyWhileItHoldsPtt()
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link(audio: true, transmit: true));
        Assert.True(await bus.OpenAsync("", 0));
        Assert.Equal((1, 1), (radio.AskedReceiveAudio, radio.AskedTransmitAudio));
        Assert.Equal(0x04, radio.StreamRequest[0x73]);
        Assert.Equal(48000u, BinaryPrimitives.ReadUInt32BigEndian(radio.StreamRequest.AsSpan(0x78)));
        for (int i = 0; i < 100 && bus.TransmitSoundProblem != null; i++) await Task.Delay(20);
        Assert.Null(bus.TransmitSoundProblem);

        var pcm = new byte[1920];
        for (int i = 0; i < pcm.Length; i++) pcm[i] = (byte)i;
        Assert.False(bus.SendSound(pcm));

        Assert.NotNull(await bus.TransactAsync(Ptt(1), 0xFB));
        for (int i = 0; i < 100 && !bus.SendSound(pcm); i++) await Task.Delay(20);
        for (int i = 0; i < 100 && radio.SoundPackets.Count < 2; i++) await Task.Delay(20);
        var got = radio.SoundPackets.ToArray();
        Assert.Equal(2, got.Length);
        Assert.Equal((0x18 + 1364, 0x18 + 556), (got[0].Length, got[1].Length));
        Assert.Equal(pcm, got[0][0x18..].Concat(got[1][0x18..]));
        Assert.Equal((0, 1), (BinaryPrimitives.ReadUInt16BigEndian(got[0].AsSpan(0x12)), BinaryPrimitives.ReadUInt16BigEndian(got[1].AsSpan(0x12))));
        Assert.Equal(1364, BinaryPrimitives.ReadUInt16BigEndian(got[0].AsSpan(0x16)));
        Assert.Equal(0x0080, BinaryPrimitives.ReadUInt16LittleEndian(got[0].AsSpan(0x10)));

        Assert.NotNull(await bus.TransactAsync(Ptt(0), 0xFB));
        Assert.False(bus.PttHeld);
        Assert.False(bus.SendSound(pcm));

        // Let go without waiting for the answer, too.
        Assert.NotNull(await bus.TransactAsync(Ptt(1), 0xFB));
        await bus.SendRawAsync(Ptt(0));
        Assert.False(bus.SendSound(pcm));
        await Task.Delay(100);
        Assert.Equal(2, radio.AudioSentToRadio);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task WithEitherSwitchOffNoTransmitSoundIsAskedForOrSent(bool audio, bool transmit)
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link(audio: audio, transmit: transmit));
        Assert.True(await bus.OpenAsync("", 0));
        await bus.TransactAsync(Ptt(1), 0xFB);
        Assert.False(bus.SendSound(new byte[1920]));
        Assert.NotNull(bus.TransmitSoundProblem);
        Assert.Equal(0, radio.AskedTransmitAudio);
        Assert.Equal(0, radio.AudioSentToRadio);
        Assert.Equal(new byte[4], radio.StreamRequest[0x84..0x88]);
        await bus.TransactAsync(Ptt(0), 0xFB);
    }

    // ── another program's cable ──────────────────────────────────────────

    [Theory]
    [InlineData("CABLE Input (VB-Audio Virtual C", "CABLE Output (VB-Audio Virtual ", true)]
    [InlineData("CABLE In 16ch (VB-Audio Virtual", "CABLE Output (VB-Audio Virtual ", true)]
    [InlineData("CABLE Input (VB-Audio Virtual C", "CABLE-A Output (VB-Audio Cable A", false)]
    [InlineData("CABLE-A Input (VB-Audio Cable A", "CABLE-B Output (VB-Audio Cable B", false)]
    [InlineData("", "CABLE Output (VB-Audio Virtual ", false)]
    public void TheTwoEndsOfOneCableAreKnown(string receive, string transmit, bool same) =>
        Assert.Equal(same, ProgramTransmitSoundService.SameCable(transmit, receive));

    private sealed class FakeCable : IProgramSoundInput
    {
        public string? OpenOn;
        public Action<ReadOnlyMemory<float>>? Give;
        public string? Unavailable => null;
        public IReadOnlyList<string> Devices() => [];
        public string? Open(string device, Action<ReadOnlyMemory<float>> onSound) { (OpenOn, Give) = (device, onSound); return null; }
        public string? Error { get; set; }
        public void Close() => OpenOn = null;
    }

    [Fact]
    public async Task TheCableIsOpenedOnlyWithBothSwitchesOnAndNeverTheReceiveOne()
    {
        var settings = new TestHost.MemorySettings();
        var cable = new FakeCable();
        var service = new ProgramTransmitSoundService(settings, cable, _sound, NullLogger<ProgramTransmitSoundService>.Instance);
        var s = settings.Settings;
        const string A = "CABLE-A Output (VB-Audio Cable A";
        s.ProgramSoundDevice = "CABLE Input (VB-Audio Virtual C";
        s.ProgramTransmitSoundDevice = A;

        await service.StepAsync();
        s.FullNetwork = true;
        await service.StepAsync();
        Assert.Null(cable.OpenOn);

        s.NetworkTransmit = true;
        await service.StepAsync();
        Assert.Equal(A, cable.OpenOn);
        Assert.Equal((true, null), (service.Now.Listening, service.Now.Problem));

        s.ProgramSoundDevice = "CABLE-A Input (VB-Audio Cable A";
        await service.StepAsync();
        Assert.Null(cable.OpenOn);
        Assert.Contains("transmit what it receives", service.Now.Problem);

        s.ProgramSoundDevice = "";
        s.ProgramTransmitSoundDevice = "Microphone (USB Audio CODEC)";
        await service.StepAsync();
        Assert.Null(cable.OpenOn);
        Assert.Contains("isn't a virtual audio cable", service.Now.Problem);
    }
}
