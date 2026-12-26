using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Civ.Lan;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

/// <summary>CI-V over the network, against a stand-in radio on this PC. No real radio is involved.</summary>
public class CivNetworkBusServiceTests
{
    private static readonly byte[] ReadFrequency = [0xFE, 0xFE, FakeLanRadio.Address, 0xE0, 0x03, 0xFD];
    private static byte[] Command(params byte[] body) => [0xFE, 0xFE, FakeLanRadio.Address, 0xE0, .. body, 0xFD];

    private static CivNetworkBusService Bus(LanLink link) => new(link, NullLogger<CivNetworkBusService>.Instance);

    private static async Task<bool> Until(Func<bool> done, int ms = 3000)
    {
        for (int i = 0; i < ms / 20 && !done(); i++) await Task.Delay(20);
        return done();
    }

    [Fact]
    public async Task SignsInAsksAndIsNotFooledByTheEcho()
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link());
        Assert.True(await bus.OpenAsync("127.0.0.1", 0));
        Assert.True(bus.IsOpen);
        Assert.Null(bus.LastOpenProblem);

        var reply = await bus.TransactAsync(ReadFrequency, 0x03);
        Assert.NotNull(reply);
        Assert.Equal(FakeLanRadio.Address, reply!.From);
        Assert.Equal(new byte[] { 0x00, 0x00, 0x10, 0x14, 0x00 }, reply.Data);
    }

    [Fact]
    public async Task ClosingSignsOut()
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link());
        Assert.True(await bus.OpenAsync("", 0));
        await bus.CloseAsync();
        Assert.False(bus.IsOpen);
        Assert.True(await Until(() => radio.Logouts == 1));
        Assert.True(await bus.OpenAsync("", 0));   // and it can sign in again
        Assert.Equal(2, radio.Logins);
    }

    [Fact]
    public async Task ARefusedPasswordIsSaidAndNotTriedAgain()
    {
        using var radio = new FakeLanRadio();
        var log = new Captured();
        using var bus = new CivNetworkBusService(radio.Link("wrong-one"), log);
        Assert.False(await bus.OpenAsync("", 0));
        Assert.Contains("refused the network user ID or password", bus.LastOpenProblem);
        Assert.False(await bus.OpenAsync("", 0));
        Assert.Equal(1, radio.Logins);
        Assert.DoesNotContain(log.Lines, l => l.Contains("wrong-one"));
    }

    [Theory]
    [InlineData(0x1C, 0x00, 0x01)]   // PTT on
    [InlineData(0x1C, 0x01, 0x02)]   // tuner tune
    [InlineData(0x17, 0x45, 0x45)]   // CW text
    [InlineData(0x28, 0x00, 0x01)]   // voice memory
    [InlineData(0x16, 0x46, 0x01)]   // VOX on
    public async Task NothingThatTransmitsIsSent(byte cmd, byte a, byte b)
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link());
        Assert.True(await bus.OpenAsync("", 0));
        Assert.Null(await bus.TransactAsync(Command(cmd, a, b), cmd));
        await bus.SendRawAsync(Command(cmd, a, b));

        // PTT off always goes. It is sent last, so anything before it would have arrived.
        Assert.NotNull(await bus.TransactAsync(Command(0x1C, 0x00, 0x00), 0xFB));
        Assert.Equal(Command(0x1C, 0x00, 0x00), Assert.Single(radio.CivReceived));
    }

    [Fact]
    public async Task ReceiveAudioArrivesAndTransmitAudioIsNeverAskedForOrSent()
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link(audio: true));
        int samples = 0;
        bool right = true;
        bus.AudioReceived += pcm =>
        {
            right &= System.Buffers.Binary.BinaryPrimitives.ReadInt16LittleEndian(pcm.Span) == 1000;
            Interlocked.Add(ref samples, pcm.Length / 2);
        };
        Assert.True(await bus.OpenAsync("", 0));
        Assert.True(await Until(() => Volatile.Read(ref samples) > 4800));
        Assert.True(right);
        Assert.Null(bus.AudioProblem);
        Assert.Contains("sound packets", bus.LinkQuality);
        Assert.Equal((1, 0), (radio.AskedReceiveAudio, radio.AskedTransmitAudio));
        Assert.Equal(0, radio.AudioSentToRadio);

        // Transmitting stays refused with the sound on, and CI-V works alongside it.
        Assert.Null(await bus.TransactAsync(Command(0x1C, 0x00, 0x01), 0xFB));
        Assert.NotNull(await bus.TransactAsync(ReadFrequency, 0x03));
        Assert.Equal(ReadFrequency, Assert.Single(radio.CivReceived));
    }

    [Fact]
    public async Task WithoutFullNetworkNoAudioIsAskedFor()
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link());
        bool any = false;
        bus.AudioReceived += _ => any = true;
        Assert.True(await bus.OpenAsync("", 0));
        await Task.Delay(300);
        Assert.False(any);
        Assert.Equal((0, 0), (radio.AskedReceiveAudio, radio.AskedTransmitAudio));
        Assert.Contains("is off", bus.AudioProblem);
    }

    [Fact]
    public async Task ARadioThatSendsNoSoundIsStillControlled()
    {
        using var radio = new FakeLanRadio { Silent = true };
        using var bus = Bus(radio.Link(audio: true));
        Assert.True(await bus.OpenAsync("", 0));
        Assert.True(await Until(() => bus.AudioProblem?.Contains("isn't sending") == true, 7000));
        Assert.True(bus.IsOpen);
        Assert.NotNull(await bus.TransactAsync(ReadFrequency, 0x03));
        radio.Silent = false;
        Assert.True(await Until(() => bus.AudioProblem == null));
        radio.Silent = true;
        Assert.True(await Until(() => bus.AudioProblem?.Contains("stopped sending") == true, 4000));
        Assert.True(bus.IsOpen);
    }

    [Fact]
    public async Task WhatTheRadioVolunteersIsPassedOn()
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link());
        CivFrame? heard = null;
        bus.UnsolicitedFrame += (_, f) => heard = f;
        Assert.True(await bus.OpenAsync("", 0));
        await bus.TransactAsync(ReadFrequency, 0x03);
        radio.SendCiv([0xFE, 0xFE, 0x00, FakeLanRadio.Address, 0x00, 0x00, 0x00, 0x10, 0x14, 0x00, 0xFD]);
        Assert.True(await Until(() => heard != null));
        Assert.Equal(0x00, heard!.Cmd);
    }

    [Fact]
    public async Task TheRadioEndingTheSessionClosesTheLinkAndItCanReopen()
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link());
        Assert.True(await bus.OpenAsync("", 0));
        radio.SayGoodbye();
        Assert.True(await Until(() => !bus.IsOpen));
        Assert.Null(await bus.TransactAsync(ReadFrequency, 0x03));
        Assert.True(await bus.OpenAsync("", 0));
        Assert.NotNull(await bus.TransactAsync(ReadFrequency, 0x03));
    }

    [Fact]
    public async Task AStreamLeftByACrashIsClosedAndOpenedAfresh()
    {
        using var radio = new FakeLanRadio();
        radio.LeaveStreamOpen();
        using var bus = Bus(radio.Link());
        Assert.True(await bus.OpenAsync("", 0));
        Assert.NotNull(await bus.TransactAsync(ReadFrequency, 0x03));
        Assert.Equal(1, radio.Logins);
    }

    [Fact]
    public async Task ARadioThatGoesQuietReadsAsClosed()
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link());
        Assert.True(await bus.OpenAsync("", 0));
        radio.Gone = true;
        Assert.True(await Until(() => !bus.IsOpen, CivNetworkBusService.SilentMs + 4000));
    }

    [Fact]
    public async Task NoAnswerAtAllIsSaid()
    {
        using var radio = new FakeLanRadio { Gone = true };
        using var bus = Bus(radio.Link());
        Assert.False(await bus.OpenAsync("", 0));
        Assert.Contains("no answer from the radio", bus.LastOpenProblem);
    }

    [Fact]
    public async Task AnUnansweredQuestionTimesOut()
    {
        using var radio = new FakeLanRadio { Mute = true };
        using var bus = Bus(radio.Link());
        Assert.True(await bus.OpenAsync("", 0));
        Assert.Null(await bus.TransactAsync(ReadFrequency, 0x03, 100));
    }

    [Fact]
    public async Task TheLoginIsNeverSentToAnInternetAddress()
    {
        using var bus = Bus(new LanLink { Host = "203.0.113.9", User = "tester", Password = "right-one" });
        Assert.False(await bus.OpenAsync("", 0));
        Assert.Contains("internet address", bus.LastOpenProblem);
    }

    [Fact]
    public async Task ALinkThrownAwayStaysClosed()
    {
        using var radio = new FakeLanRadio();
        var bus = Bus(radio.Link());
        bus.Dispose();
        Assert.False(await bus.OpenAsync("", 0));
        Assert.Equal(0, radio.Logins);
    }

    [Fact]
    public async Task TheFrameGuardPassesOnTheAddressAndTheReason()
    {
        using var radio = new FakeLanRadio();
        using var bus = Bus(radio.Link("wrong-one"));
        ICivClient guard = new CivFrameGuard(bus, () => null, NullLogger.Instance);
        Assert.False(await guard.OpenAsync("", 0));
        Assert.Equal("127.0.0.1", guard.NetworkAddress);
        Assert.Equal(bus.LastOpenProblem, guard.LastOpenProblem);
        Assert.NotNull(guard.LastOpenProblem);
    }

    private sealed class Captured : ILogger<CivNetworkBusService>
    {
        public List<string> Lines { get; } = new();
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? ex, Func<TState, Exception?, string> text)
        { lock (Lines) Lines.Add(text(state, ex)); }
    }
}
