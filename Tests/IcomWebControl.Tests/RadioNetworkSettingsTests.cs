using System.Net;
using System.Text.Json;
using Icom_Web_Control.Controllers;
using Icom_Web_Control.Models;
using Icom_Web_Control.Pages;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Civ.Lan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

/// <summary>
/// Reaching the radio over its LAN port, as the Settings page sets it up: which link is
/// used, where the user ID and password go, and finding the radio.
/// </summary>
public sealed class RadioNetworkSettingsTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "IcomWebControl.Tests", Guid.NewGuid().ToString("N"));
    private readonly TestHost.MemorySettings _settings = new();
    private readonly RadioNetworkLoginStore _login;
    private readonly FakeUsb _usb = new();
    private readonly FakeLanRadio _radio = new();
    private readonly CapturedLogs _logs = new();
    private readonly CivLinkSelector _link;

    private const string Home = "127.0.0.1";
    private static readonly byte[] ReadFrequency = CivProtocol.BuildFrame(FakeLanRadio.Address, CivProtocol.ControllerAddress, 0x03);

    public RadioNetworkSettingsTests()
    {
        _login = new RadioNetworkLoginStore(_folder);
        _link = new CivLinkSelector(_settings, _login, _logs, _usb);
        _settings.Settings.RadioModel = "IC-7300MK2";
        _settings.Settings.NetworkControlPort = _radio.Port;
    }

    public void Dispose()
    {
        _link.Dispose();
        _radio.Dispose();
        if (Directory.Exists(_folder)) Directory.Delete(_folder, true);
    }

    private void Use(string mode, string host = Home, string password = FakeLanRadio.Password)
    {
        _settings.Settings.ConnectionMode = mode;
        _settings.Settings.NetworkHost = host;
        _login.Save(new(host, FakeLanRadio.User, password));
    }

    private async Task<bool> Connect()
    {
        // It stops waiting at the first answer, so the longer wait costs no time.
        _link.ProbeWaitMs = _radio.Gone ? CivLinkSelector.ProbeMs : 10_000;
        await _link.ChooseLinkAsync();
        return await _link.OpenAsync("COM8", 19200);
    }

    // ── Which link ─────────────────────────────────────────────────────

    [Fact]
    public async Task WithNothingFilledInItIsUsbAsBefore()
    {
        Assert.Equal("Auto", new ApplicationSettings().ConnectionMode);
        Assert.True(await Connect());
        Assert.Null(_link.NetworkAddress);
        Assert.Equal(1, _usb.Opens);
    }

    [Fact]
    public async Task AutoUsesTheNetworkWhenTheRadioAnswersThere()
    {
        Use("Auto");
        Assert.True(await Connect());
        Assert.Equal(Home, _link.NetworkAddress);
        Assert.Equal(0, _usb.Opens);
        Assert.NotNull(await _link.TransactAsync(ReadFrequency, 0x03));
        Assert.Contains("lost 0", _link.LinkQuality);
    }

    [Fact]
    public async Task AutoUsesUsbWhenTheNetworkDoesntAnswerAndTheNetworkOnceItDoes()
    {
        Use("Auto");
        _radio.Gone = true;
        Assert.True(await Connect());
        Assert.Null(_link.NetworkAddress);
        await _link.CloseAsync();
        _radio.Gone = false;
        Assert.True(await Connect());
        Assert.Equal(Home, _link.NetworkAddress);
    }

    [Fact]
    public async Task OnceTheRadioHasAnsweredTheLinkIsKept()
    {
        Use("Auto");
        _radio.Gone = true;
        Assert.True(await Connect());
        Assert.NotNull(await _link.TransactAsync(ReadFrequency, 0x03));
        await _link.CloseAsync();
        _radio.Gone = false;
        Assert.True(await Connect());
        Assert.Null(_link.NetworkAddress);
        Assert.Equal(2, _usb.Opens);
    }

    [Fact]
    public async Task ARefusedPasswordIsSaidRatherThanHiddenByUsb()
    {
        Use("Auto", password: "wrong-one");
        Assert.False(await Connect());
        Assert.False(await Connect());
        Assert.Equal(0, _usb.Opens);
        Assert.Contains("refused", _link.LastOpenProblem);
        Assert.Equal(1, _radio.Logins);

        // Typed again in Settings: tried afresh, with no restart.
        Use("Auto");
        Assert.True(await Connect());
    }

    [Fact]
    public async Task NetworkOnlyNeverFallsBackToUsb()
    {
        Use("Network");
        _radio.Gone = true;
        Assert.False(await Connect());
        Assert.Equal(0, _usb.Opens);
        Assert.Contains("Network Control is ON", _link.LastOpenProblem);
    }

    [Fact]
    public async Task NetworkOnlyWithoutALoginSaysWhatIsMissing()
    {
        _settings.Settings.ConnectionMode = "Network";
        Assert.False(await Connect());
        Assert.Contains("no address", _link.LastOpenProblem);
        _settings.Settings.NetworkHost = Home;
        Assert.False(await Connect());
        Assert.Contains("no user ID and password", _link.LastOpenProblem);
        Assert.Equal(0, _usb.Opens);
        Assert.NotNull(_link.NetworkAddress);
    }

    [Fact]
    public async Task ChangingToUsbClosesTheNetworkLink()
    {
        Use("Network");
        Assert.True(await Connect());
        _settings.Settings.ConnectionMode = "Serial";
        Assert.True(await Connect());
        Assert.Null(_link.NetworkAddress);
        Assert.Equal(1, _usb.Opens);
        for (int i = 0; i < 50 && _radio.Logouts == 0; i++) await Task.Delay(50);
        Assert.Equal(1, _radio.Logouts);
    }

    // ── Full network operation ─────────────────────────────────────────

    [Theory]
    [InlineData("Serial")]
    [InlineData("Auto")]
    [InlineData("Network")]
    public async Task FullNetworkUsesOnlyTheNetworkWhateverIsChosenUnderIt(string mode)
    {
        Assert.False(new ApplicationSettings().FullNetwork);
        Use(mode);
        _settings.Settings.FullNetwork = true;
        _radio.Gone = true;
        Assert.False(await Connect());
        _radio.Gone = false;
        Assert.True(await Connect());
        Assert.Equal(Home, _link.NetworkAddress);
        Assert.Equal(1, _radio.AskedReceiveAudio);
        Assert.Equal(0, _radio.AskedTransmitAudio);
        Assert.Equal(0, _usb.Opens);
    }

    // The link can only key the radio when Settings says so, so changing that means a new link.
    [Fact]
    public async Task SwitchingTransmitOnOrOffSignsInAgain()
    {
        Assert.False(new ApplicationSettings().NetworkTransmit);
        Use("Network");
        byte[] key = [0xFE, 0xFE, FakeLanRadio.Address, 0xE0, 0x1C, 0x00, 0x01, 0xFD];
        Assert.True(await Connect());
        Assert.Null(await _link.TransactAsync(key, CivProtocol.AckOk));
        Assert.False(_radio.Keyed);

        _settings.Settings.NetworkTransmit = true;
        Assert.True(await Connect());
        Assert.NotNull(await _link.TransactAsync(key, CivProtocol.AckOk));
        Assert.True(_radio.Keyed);

        _settings.Settings.NetworkTransmit = false;
        Assert.True(await Connect());
        for (int i = 0; i < 50 && _radio.Keyed; i++) await Task.Delay(50);
        Assert.False(_radio.Keyed);     // let go when the old link was closed
        Assert.Null(await _link.TransactAsync(key, CivProtocol.AckOk));
        Assert.Equal(2, _radio.Logouts);
        Assert.False(_radio.Keyed);
    }

    [Fact]
    public async Task SwitchingFullNetworkOffGoesBackToWhatWasThere()
    {
        Use("Serial");
        int changes = 0;
        _link.LinkChanged += () => changes++;
        _settings.Settings.FullNetwork = true;
        Assert.True(await Connect());
        Assert.True(await Connect());
        Assert.Equal(1, changes);
        _settings.Settings.FullNetwork = false;
        Assert.True(await Connect());
        Assert.Equal(2, changes);
        Assert.Null(_link.NetworkAddress);
        Assert.Equal(1, _usb.Opens);
    }

    [Fact]
    public async Task TheRadiosSoundComesInTenMillisecondFrames()
    {
        Use("Auto");
        _settings.Settings.FullNetwork = true;
        var sound = new Icom_Web_Control.Services.Audio.NetworkReceiveAudioSource(_link,
            NullLogger<Icom_Web_Control.Services.Audio.NetworkReceiveAudioSource>.Instance);
        int frames = 0;
        bool right = true;
        sound.FrameAvailable += f => { right &= f.Length == 480 && f.Span[7] == 1000 / 32768f; Interlocked.Increment(ref frames); };
        await sound.StartAsync();
        Assert.Contains("isn't connected", sound.CaptureError);
        Assert.True(await Connect());
        for (int i = 0; i < 200 && Volatile.Read(ref frames) < 20; i++) await Task.Delay(20);
        Assert.True(frames >= 20);
        Assert.True(right);
        Assert.Null(sound.CaptureError);
        await sound.StopAsync();
        Assert.False(sound.IsRunning);
    }

    // ── The login ──────────────────────────────────────────────────────

    [Fact]
    public void TheLoginIsKeptEncryptedAndReadBack()
    {
        _login.Save(new(Home, "operator", "S3cret-pass"));
        foreach (var f in Directory.EnumerateFiles(_folder, "*", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(f);
            Assert.DoesNotContain("operator", text);
            Assert.DoesNotContain("S3cret", text);
        }
        var again = new RadioNetworkLoginStore(_folder).For(Home);
        Assert.Equal(("operator", "S3cret-pass"), (again!.User, again.Password));
        Assert.DoesNotContain("S3cret", $"{again}");
        _login.Clear();
        Assert.Null(new RadioNetworkLoginStore(_folder).For(Home));
    }

    [Fact]
    public async Task AChangedAddressDoesntGetTheSavedLogin()
    {
        Use("Network");
        _settings.Settings.NetworkHost = "localhost";   // as an imported settings file could do
        Assert.False(await Connect());
        Assert.Equal(0, _radio.Logins);
        Assert.Null(_login.Resolve("localhost", "", "").Login);
        Assert.Null(_login.Resolve("localhost", FakeLanRadio.User, "").Login);
        Assert.Null(_login.Resolve("localhost", "", "something").Login);
    }

    [Fact]
    public void ABlankBoxKeepsWhatWasSavedForThatAddress()
    {
        _login.Save(new(Home, "one", "password-one"));
        Assert.Equal("password-one", _login.Resolve(Home, "", "").Login!.Password);
        Assert.Equal("one", _login.Resolve(Home, "", "password-two").Login!.User);
        Assert.NotNull(_login.Resolve(Home, "two", "").Problem);
    }

    [Theory]
    [InlineData("me", "pass word")]
    [InlineData("me", "back\\slash")]
    [InlineData("seventeen-letters", "password1")]
    public void WhatTheRadioCantTakeIsSaidWithoutRepeatingIt(string user, string password)
    {
        var problem = RadioNetworkLoginStore.Problem(user, password);
        Assert.NotNull(problem);
        Assert.DoesNotContain(password, problem);
    }

    [Fact]
    public async Task TheLoginIsInNoLogNoSettingsFileAndNoAnswer()
    {
        Use("Network");
        Assert.True(await Connect());
        await _link.TransactAsync(ReadFrequency, 0x03);
        await _link.CloseAsync();
        var api = new RadioNetworkController(_link, _login, null!);
        var answer = Body(await api.Test(new() { Host = Home, Port = _radio.Port }));
        Assert.True(answer.GetProperty("success").GetBoolean(), answer.ToString());
        var everything = string.Join("\n", _logs.Lines) + answer + JsonSerializer.Serialize(_settings.Settings);
        Assert.NotEmpty(_logs.Lines);
        Assert.DoesNotContain(FakeLanRadio.User, everything);
        Assert.DoesNotContain(FakeLanRadio.Password, everything);
    }

    [Fact]
    public void AFullBackupLeavesTheLoginOut()
    {
        var allowed = (IEnumerable<string>)typeof(BackupController)
            .GetField("AllowedFiles", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.GetValue(null)!;
        Assert.DoesNotContain(allowed, n => n.StartsWith("radio-network", StringComparison.OrdinalIgnoreCase));
    }

    // ── The Test button ────────────────────────────────────────────────

    [Fact]
    public async Task TheTestSignsInReadsTheFrequencyAndSignsOut()
    {
        var api = new RadioNetworkController(_link, _login, null!);
        var r = Body(await api.Test(new() { Host = Home, Port = _radio.Port, User = FakeLanRadio.User, Password = FakeLanRadio.Password }));
        Assert.True(r.GetProperty("success").GetBoolean(), r.ToString());
        Assert.Contains("14.1", r.GetProperty("message").GetString());
        for (int i = 0; i < 50 && _radio.Logouts == 0; i++) await Task.Delay(50);
        Assert.Equal(1, _radio.Logouts);
        Assert.Null(_login.For(Home));   // testing saves nothing
    }

    [Theory]
    [InlineData(Home, "wrong-one", "refused")]
    [InlineData("8.8.8.8", FakeLanRadio.Password, "internet address")]
    [InlineData("", FakeLanRadio.Password, "address first")]
    [InlineData("not an address", FakeLanRadio.Password, "isn't a network address")]
    [InlineData(Home, "", "Enter both")]
    public async Task TheTestSaysWhatIsWrong(string host, string password, string says)
    {
        var api = new RadioNetworkController(_link, _login, null!);
        var r = Body(await api.Test(new() { Host = host, Port = _radio.Port, User = FakeLanRadio.User, Password = password }));
        Assert.False(r.GetProperty("success").GetBoolean());
        Assert.Contains(says, r.GetProperty("message").GetString());
    }

    // ── Finding the radio ──────────────────────────────────────────────

    [Fact]
    public async Task FindingItNeedsNoLogin()
    {
        var found = await IcomFinder.AskAsync([IPAddress.Parse("127.0.0.2"), IPAddress.Loopback], _radio.Port, 2, TimeSpan.FromMilliseconds(200));
        Assert.Equal(IPAddress.Loopback, Assert.Single(found));
        Assert.Equal(0, _radio.Logins);
        // And it doesn't stop the app signing in afterwards.
        Use("Network");
        Assert.True(await Connect());
    }

    [Theory]
    [InlineData("192.168.4.60", true)]
    [InlineData("10.1.2.3", true)]
    [InlineData("172.31.0.1", true)]
    [InlineData("172.32.0.1", false)]
    [InlineData("8.8.8.8", false)]
    [InlineData("0.0.0.5", false)]
    [InlineData("203.0.113.40", true)]     // on this PC's own public network
    [InlineData("203.0.114.40", false)]
    public void OnlyTheHomeNetworkCounts(string address, bool home) =>
        Assert.Equal(home, HomeNetwork.Contains(IPAddress.Parse(address), [new(IPAddress.Parse("203.0.113.7"), 24)]));

    [Fact]
    public void TheSearchCoversTheHomeNetworkAndNothingElse()
    {
        var home = HomeNetwork.Neighbours([new(IPAddress.Parse("192.168.4.52"), 22), new(IPAddress.Parse("203.0.113.7"), 24)]);
        Assert.Equal(1021, home.Count);
        Assert.Contains(IPAddress.Parse("192.168.7.254"), home);
        Assert.DoesNotContain(IPAddress.Parse("192.168.4.52"), home);
        Assert.Equal(253, HomeNetwork.Neighbours([new(IPAddress.Parse("10.0.5.9"), 8)]).Count);
    }

    // ── The Settings page's save ───────────────────────────────────────

    private SettingsModel.NetworkFields Read(string mode, string host, string? user = null, string? password = null, bool clear = false, string model = "IC-7300MK2", bool full = false) =>
        SettingsModel.ReadNetworkFields(_settings.Settings, _login,
            new ApplicationSettings { ConnectionMode = mode, NetworkHost = host, NetworkControlPort = 50001, RadioModel = model, FullNetwork = full }, user, password, clear);

    [Fact]
    public void SavingChecksTheNetworkFields()
    {
        Assert.NotNull(Read("Network", "").Problem);
        Assert.NotNull(Read("Network", "192.168.1.5").Problem);
        Assert.NotNull(Read("Network", "8.8.8.8", "me", "password1").Problem);
        Assert.NotNull(Read("Network", "192.168.1.5", "me", "password1", model: "IC-7300").Problem);

        var ok = Read("Network", " 192.168.1.5 ", "me", "password1");
        Assert.Null(ok.Problem);
        Assert.True(ok.Ready);
        Assert.Equal("192.168.1.5", ok.NewLogin!.Host);
    }

    [Theory]
    [InlineData("Auto")]
    [InlineData("Serial")]
    public void FullNetworkNeedsTheNetworkFieldsAndKeepsTheChoiceUnderIt(string mode)
    {
        Assert.NotNull(Read(mode, "", full: true).Problem);
        Assert.NotNull(Read(mode, "192.168.1.5", full: true).Problem);
        Assert.NotNull(Read(mode, "8.8.8.8", "me", "password1", full: true).Problem);
        var ok = Read(mode, "192.168.1.5", "me", "password1", full: true);
        Assert.Null(ok.Problem);
        Assert.True(ok.Full && ok.Ready);
        Assert.Equal(mode, ok.Mode);
        Assert.NotNull(ok.NewLogin);
        // A radio without a network socket can't have it on.
        Assert.False(Read("Serial", "", model: "IC-7300", full: true).Full);
        Assert.Null(Read("Serial", "", model: "IC-7300", full: true).Problem);
    }

    [Fact]
    public void AutoWithTheNetworkUnfinishedStillSaves()
    {
        Assert.Null(Read("Auto", "").Problem);
        var half = Read("Auto", "192.168.1.5");
        Assert.Null(half.Problem);
        Assert.False(half.Ready);
        Assert.Contains("USB until", half.Note);
    }

    [Fact]
    public void UsbOnlyIgnoresWhatABrowserFilledIn()
    {
        _settings.Settings.NetworkHost = "192.168.1.5";
        var r = Read("Serial", "junk junk", "me", "x");
        Assert.Null(r.Problem);
        Assert.Null(r.NewLogin);
        Assert.Equal("192.168.1.5", r.Host);
    }

    // ── The wizard ─────────────────────────────────────────────────────

    [Fact]
    public async Task TheWizardOffersTheNetworkToRadiosThatHaveIt()
    {
        var wizard = new SetupWizardController(_settings, null, NullLogger<SetupWizardController>.Instance, _login);
        var ports = Body(wizard.Ports()).GetProperty("ports").EnumerateArray().Select(p => p.GetString()).ToList();
        Assert.Equal(SetupWizardController.NetworkPort, ports[^1]);
        Assert.IsType<BadRequestObjectResult>(await wizard.Radio(new("IC-7300", SetupWizardController.NetworkPort, 19200), default));

        var saved = Body(await wizard.Radio(new("IC-7300MK2", SetupWizardController.NetworkPort, 19200), default));
        Assert.Contains("network address", saved.GetProperty("notReady").GetString());
        Assert.Equal("Network", _settings.Settings.ConnectionMode);
        Assert.Equal("COM8", _settings.Settings.SerialPort);
        Assert.Equal(SetupWizardController.NetworkPort, Body(await wizard.State()).GetProperty("serialPort").GetString());

        // Full network operation is kept with the network, and ends when a COM port is chosen.
        _settings.Settings.FullNetwork = true;
        await wizard.Radio(new("IC-7300MK2", SetupWizardController.NetworkPort, 19200), default);
        Assert.True(_settings.Settings.FullNetwork);
        await wizard.Radio(new("IC-7300MK2", "COM9", 19200), default);
        Assert.False(_settings.Settings.FullNetwork);
        Assert.Equal("Serial", _settings.Settings.ConnectionMode);
        Assert.Equal("COM9", _settings.Settings.SerialPort);
    }

    private static JsonElement Body(IActionResult r) =>
        JsonSerializer.SerializeToElement(Assert.IsType<OkObjectResult>(r).Value);

    private sealed class FakeUsb : ICivClient
    {
        public int Opens;
        public bool IsOpen { get; private set; }
        public string? PortName => IsOpen ? "COM8" : null;
        public ConnectFailure LastOpenFailure => ConnectFailure.None;
        public event EventHandler<CivFrame>? UnsolicitedFrame { add { } remove { } }
        public Task<bool> OpenAsync(string portName, int baudRate) { Opens++; IsOpen = true; return Task.FromResult(true); }
        public Task CloseAsync() { IsOpen = false; return Task.CompletedTask; }
        public Task<CivFrame?> TransactAsync(byte[] frame, byte expectedCmd, int timeoutMs, CancellationToken ct) =>
            Task.FromResult<CivFrame?>(new CivFrame { To = CivProtocol.ControllerAddress, From = FakeLanRadio.Address, Body = [expectedCmd, 0, 0, 0x10, 0x14, 0] });
        public Task SendRawAsync(byte[] bytes, CancellationToken ct) => Task.CompletedTask;
        public void SetDtr(bool on) { }
        public string RecentReceivedHex() => "nothing";
    }

    private sealed class CapturedLogs : ILoggerFactory, ILogger
    {
        public readonly System.Collections.Concurrent.ConcurrentQueue<string> Lines = new();
        public ILogger CreateLogger(string categoryName) => this;
        public void AddProvider(ILoggerProvider provider) { }
        public void Dispose() { }
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Lines.Enqueue(formatter(state, exception) + exception);
    }
}
