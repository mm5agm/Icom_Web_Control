using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Icom_Web_Control.Services.Civ.Lan;

/// <summary>What Settings can ask for (ApplicationSettings.ConnectionMode).</summary>
public static class ConnectionModes
{
    public const string Auto = "Auto", Serial = "Serial", Network = "Network";

    /// <summary>Anything else, as from a hand-edited file, reads as Auto.</summary>
    public static string Clean(string? mode) => mode is Serial or Network ? mode : Auto;
}

/// <summary>
/// The one CI-V link the app uses, over USB or the radio's LAN port, whichever Settings
/// asks for. Chosen at each connect until the radio has answered, then kept until the
/// settings change: a link that swapped by itself in the middle of a session would
/// hide a cable or network fault.
/// </summary>
public sealed class CivLinkSelector : ICivClient, IDisposable
{
    /// <summary>How long Auto waits for the radio's network port before using USB.</summary>
    internal const int ProbeMs = 500;
    /// <summary>Tests whose radio does answer allow longer, for a busy build machine.</summary>
    internal int ProbeWaitMs { get; set; } = ProbeMs;

    private readonly ISettingsService _settings;
    private readonly RadioNetworkLoginStore _login;
    private readonly ILoggerFactory _loggers;
    private readonly ILogger _logger;
    private readonly ICivClient _usb;
    private readonly SemaphoreSlim _choosing = new(1, 1);
    /// <summary>One sign-in at a time: the connect loop's and the Settings page's test.</summary>
    private readonly SemaphoreSlim _signingIn = new(1, 1);

    private CivNetworkBusService? _lan;
    private volatile ICivClient _current;
    private volatile bool _settled;
    /// <summary>Why no link can be tried at all, for Network only with something missing.</summary>
    private volatile string? _missing;
    private Wanted? _wanted;
    private bool _saidUsb;

    private sealed record Wanted(string Mode, string Host, int Port, int Login, bool Audio, bool Transmit)
    {
        public static readonly Wanted Usb = new(ConnectionModes.Serial, "", 0, 0, false, false);
    }

    public CivLinkSelector(ISettingsService settings, RadioNetworkLoginStore login, ILoggerFactory loggers)
        : this(settings, login, loggers, new CivBusService(loggers.CreateLogger<CivBusService>())) { }

    internal CivLinkSelector(ISettingsService settings, RadioNetworkLoginStore login, ILoggerFactory loggers, ICivClient usb)
    {
        _settings = settings;
        _login = login;
        _loggers = loggers;
        _logger = loggers.CreateLogger<CivLinkSelector>();
        _usb = usb;
        _current = usb;
        _usb.UnsolicitedFrame += Forward;
    }

    public event EventHandler<CivFrame>? UnsolicitedFrame;
    private void Forward(object? sender, CivFrame frame) => UnsolicitedFrame?.Invoke(this, frame);

    /// <summary>The radio's receive audio over the network, with full network operation on.</summary>
    public event Action<ReadOnlyMemory<byte>>? AudioReceived;
    private void ForwardAudio(ReadOnlyMemory<byte> pcm) => AudioReceived?.Invoke(pcm);
    /// <summary>Settings now ask for another link than before. Raised with nothing locked against it.</summary>
    public event Action? LinkChanged;

    /// <summary>Why there is no sound over the network, or null while it is coming.</summary>
    public string? AudioProblem => _missing ?? (_lan is { } lan ? lan.AudioProblem : "IWC isn't connected to the radio over the network yet.");

    /// <summary>Why sound can't be sent to the radio over the network, or null when it can.</summary>
    public string? TransmitSoundProblem => _missing ?? (_lan is { } lan ? lan.TransmitSoundProblem : "IWC isn't connected to the radio over the network yet.");

    /// <summary>IWC holds the radio in transmit over the network now.</summary>
    public bool PttHeld => _lan is { PttHeld: true };

    /// <summary>Sound for the radio to transmit: see <see cref="CivNetworkBusService.SendSound"/>.</summary>
    public bool SendSound(ReadOnlySpan<byte> pcm) => _lan is { } lan && lan.SendSound(pcm);

    public bool IsOpen => _current.IsOpen;
    public string? PortName => _current.PortName;
    public string RecentReceivedHex() => _current.RecentReceivedHex();
    public void SetDtr(bool on) => _current.SetDtr(on);
    public ConnectFailure LastOpenFailure => _missing is null ? _current.LastOpenFailure : ConnectFailure.Other;
    public string? NetworkAddress => _missing is null ? _current.NetworkAddress : "(network)";
    public string? LastOpenProblem => _missing ?? _current.LastOpenProblem;
    public string? LinkQuality => _current.LinkQuality;
    public Task CloseAsync() => _current.CloseAsync();

    public async Task ChooseLinkAsync()
    {
        bool changed = false;
        await _choosing.WaitAsync();
        try
        {
            var s = await _settings.GetSettingsAsync();
            // Full network operation never uses USB, whatever is chosen under it.
            var mode = s.FullNetwork ? ConnectionModes.Network : ConnectionModes.Clean(s.ConnectionMode);
            var host = (s.NetworkHost ?? "").Trim();
            // Auto with nothing filled in is USB, so nothing changes for anyone who only uses USB.
            var want = mode == ConnectionModes.Serial || mode == ConnectionModes.Auto && _login.For(host) is null
                ? Wanted.Usb : new Wanted(mode, host, s.NetworkControlPort, _login.Version, s.FullNetwork, s.NetworkTransmit);

            if (want != _wanted)
            {
                if (_wanted != null) await _current.CloseAsync();
                _settled = false;
                _saidUsb = false;
                _missing = null;
                _current = _usb;
                if (_lan != null) { _lan.UnsolicitedFrame -= Forward; _lan.AudioReceived -= ForwardAudio; _lan.Dispose(); _lan = null; }
                _wanted = want;
                changed = true;
                if (want != Wanted.Usb)
                {
                    if (host.Length == 0)
                        _missing = "IWC is set to reach the radio over the network, but has no address for it. Enter it in Settings → Network → Radio Connection, or choose USB there.";
                    else if (_login.For(host) is not { } login)
                        _missing = "IWC is set to reach the radio over the network, but has no user ID and password for it. Enter them in Settings → Network → Radio Connection, or choose USB there.";
                    else
                    {
                        _lan = Lan(new LanLink { Host = host, User = login.User, Password = login.Password, ControlPort = want.Port, ReceiveAudio = want.Audio, Transmit = want.Transmit });
                        _lan.UnsolicitedFrame += Forward;
                        _lan.AudioReceived += ForwardAudio;
                        _current = _lan;
                    }
                }
            }

            if (_lan is null || _settled || _current.IsOpen || want.Mode == ConnectionModes.Network) return;

            // Auto. With no port chosen USB can't work, so keep to the network. A refused
            // login stays too: quietly using USB would hide that the password is wrong.
            if (_lan.LoginRefused || string.IsNullOrWhiteSpace(s.SerialPort) || await AnswersAsync(host, want.Port))
            {
                if (_current != _lan) _logger.LogInformation("[CivLink] The radio now answers at {Host}: using the network", host);
                _current = _lan;
                _saidUsb = false;
            }
            else
            {
                _current = _usb;
                if (!_saidUsb) _logger.LogInformation("[CivLink] No answer from the radio at {Host}: using {Port} instead", host, s.SerialPort);
                _saidUsb = true;
            }
        }
        finally
        {
            _choosing.Release();
            if (changed) LinkChanged?.Invoke();
        }
    }

    private CivNetworkBusService Lan(LanLink link) => new(link, _loggers.CreateLogger<CivNetworkBusService>());

    private async Task<bool> AnswersAsync(string host, int port)
    {
        var address = await CivNetworkBusService.ResolveAsync(host);
        return address != null && HomeNetwork.Contains(address)
            && (await IcomFinder.AskAsync([address], port, rounds: 2, TimeSpan.FromMilliseconds(ProbeWaitMs), stopAtFirst: true)).Count > 0;
    }

    public async Task<bool> OpenAsync(string portName, int baudRate)
    {
        if (_missing != null) return false;
        var link = _current;
        if (link != _lan) return await link.OpenAsync(portName, baudRate);
        await _signingIn.WaitAsync();
        try { return await link.OpenAsync(portName, baudRate); }
        finally { _signingIn.Release(); }
    }

    public async Task<CivFrame?> TransactAsync(byte[] frame, byte expectedCmd, int timeoutMs = 500, CancellationToken cancellationToken = default)
    {
        var link = _current;
        var reply = await link.TransactAsync(frame, expectedCmd, timeoutMs, cancellationToken);
        if (reply != null && link == _current) _settled = true;
        return reply;
    }

    public Task SendRawAsync(byte[] bytes, CancellationToken cancellationToken = default) => _current.SendRawAsync(bytes, cancellationToken);

    public readonly record struct TestResult(bool Success, string Message);

    /// <summary>
    /// The Settings page's test: signs in, reads the frequency and signs out again.
    /// The radio lets one program in at a time, so it isn't tried while IWC is itself connected.
    /// </summary>
    internal async Task<TestResult> TestAsync(LanLink link)
    {
        await _signingIn.WaitAsync();
        try
        {
            if (_lan is { IsOpen: true })
                return new(true, $"IWC is connected to the radio over the network now ({_lan.NetworkAddress}), so there was nothing to test. " +
                                 "If you have changed the address or the login, press Save Settings to use them.");
            using var bus = Lan(link);
            if (!await bus.OpenAsync("", 0)) return new(false, bus.LastOpenProblem ?? "IWC couldn't connect.");
            var reply = await bus.TransactAsync(
                CivProtocol.BuildFrame(bus.RadioAddress, CivProtocol.ControllerAddress, CivProtocol.CmdReadFrequency), CivProtocol.CmdReadFrequency, 1500);
            bool emptyChannel = reply != null && CivProtocol.IsEmptyChannelReply(reply);
            long hz = reply?.Cmd == CivProtocol.CmdReadFrequency && !emptyChannel ? CivProtocol.DecodeBcd(reply.Data) : 0;
            var name = bus.RadioName is { Length: > 0 } n ? $"the radio, which calls itself {n}" : "the radio";
            await bus.CloseAsync();
            if (emptyChannel)
                return new(true, $"Connected to {name}. It is on an empty memory channel. Press Save Settings to use it.");
            return hz > 0
                ? new(true, $"Connected to {name}. It is on {(hz / 1e6).ToString("0.000###", System.Globalization.CultureInfo.InvariantCulture)} MHz. Press Save Settings to use it.")
                : new(false, $"IWC signed in to {name}, but it didn't answer when asked its frequency. Is it switched on, not in standby?");
        }
        finally { _signingIn.Release(); }
    }

    public void Dispose()
    {
        _lan?.Dispose();
        (_usb as IDisposable)?.Dispose();
    }
}
