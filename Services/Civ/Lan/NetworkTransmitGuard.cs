using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Icom_Web_Control.Services.Civ.Lan;

/// <summary>
/// Decides whether IWC may key the radio over the network. Over USB it does nothing.
///
/// <para>With its Time-Out Timer off, an IC-7300MK2 whose network link is lost while it
/// transmits goes on transmitting: still keyed after 2 minutes when that was tried on a
/// dummy load (2026-12-27). With the timer at 3 minutes it stopped by itself after 3. So
/// a frame that keys the radio goes only when the operator has switched network transmit
/// on, and the radio has just said that its timer is on and its VOX is off. Anything it
/// can't find out counts as no.</para>
/// </summary>
public sealed class NetworkTransmitGuard : ICivClient
{
    /// <summary>What the CI-V Time-Out Timer's values mean, in minutes. 0 is off.</summary>
    private static readonly int[] Minutes = [0, 3, 5, 10, 20, 30];
    /// <summary>The value "Set it for me" writes: 3 minutes, the shortest there is.</summary>
    public const byte ShortestTimer = 0x01;

    internal const string SwitchedOff = "Transmitting over the network is switched off in IWC. To switch it on: Settings → Network → Radio Connection → Transmit over the network.";
    internal const string TimerOff = "IWC won't transmit over the network, because the radio's CI-V Time-Out Timer is off. Without it, the radio could go on transmitting if the network failed. " +
        "In Settings → Network → Radio Connection, press Set the timer for me.";
    internal const string TimerUnread = "IWC won't transmit over the network, because it couldn't read the radio's CI-V Time-Out Timer. Try again.";
    internal const string VoxUnread = "IWC won't transmit over the network, because it couldn't make sure the radio's VOX is off. Try again.";
    internal const string NotChecked = "IWC hasn't yet checked the radio's CI-V Time-Out Timer, so it won't transmit over the network. Try again in a moment.";
    internal const string VoxRefused = "VOX can't be used over the network. IWC keeps it off, so that only a key press makes the radio transmit.";
    internal static string NotProved(string? model) =>
        $"IWC doesn't transmit over the network on {(string.IsNullOrEmpty(model) ? "this radio" : "the " + model)} yet: nobody has tested that it stops by itself if the network fails. " +
        "To transmit, connect the radio's USB lead, then in Settings → Network → Radio Connection switch Full network operation off and choose USB only.";

    private readonly ICivClient _inner;
    private readonly Func<string?> _model;
    private readonly Func<Task<bool>> _switchedOn;
    private readonly ILogger _logger;
    private readonly Action? _voxSwitchedOff;
    private readonly object _order = new();
    private int _releases;
    private volatile string _refusal = NotChecked;
    private volatile int _timerMinutes = -1;

    public NetworkTransmitGuard(ICivClient inner, Func<string?> model, Func<Task<bool>> switchedOn, ILogger logger, Action? voxSwitchedOff = null)
    {
        _inner = inner;
        _model = model;
        _switchedOn = switchedOn;
        _logger = logger;
        _voxSwitchedOff = voxSwitchedOff;
    }

    /// <summary>Why IWC won't key the radio over the network, as last checked. Null when it will, and always null over USB.</summary>
    public string? Refusal => _inner.NetworkAddress is null ? null : _refusal is "" ? null : _refusal;

    /// <summary>The radio's timer as last read: minutes, 0 for off, null when not known.</summary>
    public int? TimerMinutes => _inner.NetworkAddress is null || _timerMinutes < 0 ? null : _timerMinutes;

    /// <summary>Forgets what the last radio said. Called when the link goes down.</summary>
    private void Forget() { _refusal = NotChecked; _timerMinutes = -1; }

    /// <summary>Reads the timer again, so that <see cref="Refusal"/> is right before anyone presses TX. Changes nothing in the radio.</summary>
    public async Task RefreshAsync(byte radio, CancellationToken ct = default)
    {
        if (_inner.NetworkAddress is null || !_inner.IsOpen) return;
        _refusal = await CheckTimerAsync(radio, ct) ?? "";
    }

    private async Task<string?> CheckTimerAsync(byte radio, CancellationToken ct)
    {
        var model = _model();
        if (RadioProfile.ForModel(model)?.CivTimeOutTimerItem is not int item) return NotProved(model);
        var timer = await ReadTimerAsync(radio, item, ct);
        if (timer is int m) _timerMinutes = m;
        if (!await _switchedOn()) return SwitchedOff;
        return timer switch { null => TimerUnread, 0 => TimerOff, _ => null };
    }

    private async Task<int?> ReadTimerAsync(byte radio, int item, CancellationToken ct)
    {
        byte hi = Bcd(item / 100), lo = Bcd(item % 100);
        var reply = await _inner.TransactAsync(
            CivProtocol.BuildFrame(radio, CivProtocol.ControllerAddress, CivProtocol.CmdMenu, CivProtocol.SubSetMenu, hi, lo), CivProtocol.CmdMenu, 300, ct);
        if (reply is not { Cmd: CivProtocol.CmdMenu } || reply.Data.Length != 4
            || reply.Data[0] != CivProtocol.SubSetMenu || reply.Data[1] != hi || reply.Data[2] != lo) return null;
        return reply.Data[3] < Minutes.Length ? Minutes[reply.Data[3]] : null;
    }

    private static byte Bcd(int v) => (byte)(v / 10 << 4 | v % 10);

    /// <summary>VOX off, switching it off if need be. With the radio's sound on its way in, VOX could key it.</summary>
    private async Task<string?> VoxOffAsync(byte radio, CancellationToken ct)
    {
        const byte function = 0x16;
        var reply = await _inner.TransactAsync(
            CivProtocol.BuildFrame(radio, CivProtocol.ControllerAddress, function, CivProtocol.SubVox), function, 300, ct);
        if (reply?.Cmd != function || reply.Data.Length != 2 || reply.Data[0] != CivProtocol.SubVox) return VoxUnread;
        if (reply.Data[1] == 0) return null;
        reply = await _inner.TransactAsync(
            CivProtocol.BuildFrame(radio, CivProtocol.ControllerAddress, function, CivProtocol.SubVox, 0x00), CivProtocol.AckOk, 300, ct);
        if (reply?.Cmd != CivProtocol.AckOk) return VoxUnread;
        _logger.LogInformation("[NetworkTransmit] VOX was on: switched off before transmitting over the network");
        _voxSwitchedOff?.Invoke();
        return null;
    }

    public async Task<CivFrame?> TransactAsync(byte[] frame, byte expectedCmd, int timeoutMs = 500, CancellationToken cancellationToken = default)
    {
        if (_inner.NetworkAddress is null) return await _inner.TransactAsync(frame, expectedCmd, timeoutMs, cancellationToken);
        if (!RadioProfile.IsTransmitFrame(frame)) return await Released(frame, () => _inner.TransactAsync(frame, expectedCmd, timeoutMs, cancellationToken));

        int releases = Volatile.Read(ref _releases);
        if (!await MayKeyAsync(frame, cancellationToken)) return null;
        Task<CivFrame?> sent;
        lock (_order)
        {
            // TX let go while the radio was being asked: keying it now would leave it keyed.
            if (releases != _releases)
            {
                _logger.LogInformation("[NetworkTransmit] Not keyed: TX was let go first");
                return null;
            }
            sent = _inner.TransactAsync(frame, expectedCmd, timeoutMs, cancellationToken);
        }
        return await sent;
    }

    /// <summary>Nothing in IWC keys the radio by an unanswered write, so over the network none may.</summary>
    public Task SendRawAsync(byte[] bytes, CancellationToken cancellationToken = default)
    {
        if (_inner.NetworkAddress is null || !RadioProfile.IsTransmitFrame(bytes)) return _inner.SendRawAsync(bytes, cancellationToken);
        _logger.LogWarning("[NetworkTransmit] Refused an unanswered write that would transmit: {Frame}", Convert.ToHexString(bytes));
        return Task.CompletedTask;
    }

    // Counted and queued together, so a key-down is either ahead of the release or never sent.
    private Task<CivFrame?> Released(byte[] frame, Func<Task<CivFrame?>> send)
    {
        if (!IsRelease(frame)) return send();
        lock (_order) { _releases++; return send(); }
    }

    /// <summary>PTT off, tuner off or in line, CW stop.</summary>
    internal static bool IsRelease(byte[] frame) => frame.Length >= 7 && (frame[4], frame[5], frame[6]) switch
    {
        (CivProtocol.CmdTransmit, CivProtocol.SubTxStatus, 0x00) => true,
        (CivProtocol.CmdTransmit, CivProtocol.SubTuner, CivProtocol.TunerOff or 0x01) => true,
        (CivProtocol.CmdCwSend, CivProtocol.CwStop, _) => true,
        _ => false,
    };

    private async Task<bool> MayKeyAsync(byte[] frame, CancellationToken ct)
    {
        bool vox = frame.Length > 5 && frame[4] == 0x16 && frame[5] == CivProtocol.SubVox;
        var problem = vox ? VoxRefused : await CheckTimerAsync(frame[2], ct);
        if (!vox)
        {
            _refusal = problem ?? "";
            problem ??= await VoxOffAsync(frame[2], ct);
        }
        if (problem is null) return true;
        _logger.LogWarning("[NetworkTransmit] Refused {Frame}: {Reason}", Convert.ToHexString(frame), problem);
        return false;
    }

    public bool IsOpen => _inner.IsOpen;
    public string? PortName => _inner.PortName;
    public string RecentReceivedHex() => _inner.RecentReceivedHex();
    public void SetDtr(bool on) => _inner.SetDtr(on);
    public event EventHandler<CivFrame>? UnsolicitedFrame
    {
        add => _inner.UnsolicitedFrame += value;
        remove => _inner.UnsolicitedFrame -= value;
    }
    public string? LinkQuality => _inner.LinkQuality;
    public Task ChooseLinkAsync() => _inner.ChooseLinkAsync();
    public Task<bool> OpenAsync(string portName, int baudRate) { Forget(); return _inner.OpenAsync(portName, baudRate); }
    public ConnectFailure LastOpenFailure => _inner.LastOpenFailure;
    public string? NetworkAddress => _inner.NetworkAddress;
    public string? LastOpenProblem => _inner.LastOpenProblem;
    public Task CloseAsync() { Forget(); return _inner.CloseAsync(); }
}
