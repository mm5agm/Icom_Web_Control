using Icom_Web_Control.Services.Civ;

namespace Icom_Web_Control.Services;

/// <summary>
/// The radio's own scans (CI-V 0E), for the scan choice on Classic,
/// Experimental and the Radio Panel. None of them transmits.
///
/// Programmed and fine programmed scans run in VFO mode; memory, select
/// memory and mode select scans in memory mode, so IWC sends 07 or 08 first.
/// ΔF scans run in either mode, around the frequency the radio is on.
///
/// The radio doesn't report whether it is scanning, so the status is
/// "scanning" from the start until Stop, a transmit, a disconnect, or a
/// memory, mode or bank change through IWC (each of which stops the radio's
/// scan). A scan the radio stops by itself, or one stopped on the radio's
/// front panel, goes unseen.
/// </summary>
public sealed class IcomRadioScan
{
    public enum StopReason { None, Operator, Transmit, Disconnected, Error }

    public sealed record Status(bool Scanning, StopReason StoppedBy, string? Kind, long FrequencyHz);

    private sealed record Plan(bool? MemoryMode, byte? Span, byte Start);

    // ΔF spans: 0E A1 to A7.
    private static readonly (string Kind, byte Span)[] DfSpans =
    {
        ("df-5k", 0xA1), ("df-10k", 0xA2), ("df-20k", 0xA3), ("df-50k", 0xA4),
        ("df-100k", 0xA5), ("df-500k", 0xA6), ("df-1m", 0xA7),
    };

    private static Plan? PlanFor(string kind)
    {
        switch (kind)
        {
            case "memory": return new(true, null, 0x22);
            case "select": return new(true, null, 0x23);
            case "mode-select": return new(true, null, 0x24);
            case "programmed": return new(false, null, 0x02);
            case "fine-programmed": return new(false, null, 0x12);
            case "fine-df": return new(null, null, 0x13);
        }
        foreach (var (k, span) in DfSpans)
            if (k == kind) return new(null, span, 0x03);
        return null;
    }

    /// <summary>
    /// The scans this radio has. Mode select scan (0E 24) is the IC-7100's
    /// only: the IC-7300 family's CI-V list has no 24. The IC-9700's profile
    /// has no 0E, so it gets none.
    /// </summary>
    public static IReadOnlyList<string> Kinds(RadioProfile profile)
    {
        if (!profile.HasRadioScan) return Array.Empty<string>();
        var all = new List<string> { "memory", "select" };
        if (profile.Model == "IC-7100") all.Add("mode-select");
        all.AddRange(new[] { "programmed", "fine-programmed" });
        all.AddRange(DfSpans.Select(d => d.Kind));
        all.Add("fine-df");
        return all.Where(k =>
        {
            var p = PlanFor(k)!;
            if (!profile.AllowsCommand(CivProtocol.CmdScan, p.Start)) return false;
            if (p.Span is byte s && !profile.AllowsCommand(CivProtocol.CmdScan, s)) return false;
            if (p.MemoryMode != null && !profile.HasMemoryMode) return false;
            return true;
        }).ToList();
    }

    /// <summary>Scan resume: off (stop on a signal) or on (pause, then go on).</summary>
    public static IReadOnlyList<string> ResumeChoices(RadioProfile profile) =>
        profile.HasRadioScan ? new[] { "off", "on" } : Array.Empty<string>();

    private readonly IRadioController _radio;
    private readonly Func<bool> _transmitting;
    private readonly Func<long> _frequency;
    private readonly object _gate = new();
    private Status _status = new(false, StopReason.None, null, 0);
    private CancellationTokenSource? _watch;

    /// <summary>Optional log line sink.</summary>
    public Action<string>? Log { get; init; }

    /// <summary>How often the watch looks at the radio, in ms.</summary>
    public int PollMs { get; init; } = 500;

    /// <summary>The last resume value IWC set ("off" or "on"); the radio can't be asked.</summary>
    public string? Resume { get; private set; }

    public IcomRadioScan(IRadioController radio, Func<bool> transmitting, Func<long> frequency)
    {
        _radio = radio;
        _transmitting = transmitting;
        _frequency = frequency;
    }

    public Status Current
    {
        get
        {
            lock (_gate)
                return _status.Scanning ? _status with { FrequencyHz = _frequency() } : _status;
        }
    }

    /// <summary>Starts a scan. Returns null, or why it didn't start.</summary>
    public async Task<string?> StartAsync(string kind, CancellationToken ct = default)
    {
        var profile = RadioProfile.OrDefault(_radio.ModelId);
        if (!Kinds(profile).Contains(kind)) return "This radio doesn't have that scan, or IWC can't start it.";
        if (!_radio.IsConnected) return "Radio is not connected.";
        var plan = PlanFor(kind)!;

        if (plan.MemoryMode is bool memory && !await _radio.SetMemoryModeAsync(memory, ct))
            return Fail(memory ? "The radio didn't go to memory mode." : "The radio didn't go to VFO mode.");
        if (plan.Span is byte span && !await _radio.RadioScanCodeAsync(span, ct))
            return Fail("The radio didn't take the ΔF span.");
        if (!await _radio.RadioScanCodeAsync(plan.Start, ct))
            return Fail(kind switch
            {
                "select" => "The radio didn't start the select memory scan. It needs 2 or more channels marked SEL.",
                "memory" => "The radio didn't start the memory scan. It needs 2 or more channels stored.",
                "programmed" or "fine-programmed" => "The radio didn't start the programmed scan. Are the scan edges P1 and P2 stored?",
                _ => "The radio didn't start scanning.",
            });

        var cts = new CancellationTokenSource();
        lock (_gate)
        {
            _watch?.Cancel();
            _watch = cts;
            _status = new Status(true, StopReason.None, kind, 0);
        }
        Log?.Invoke($"Radio {kind} scan started");
        _ = Task.Run(() => WatchAsync(cts.Token));
        return null;
    }

    /// <summary>Stops the scan (0E 00). Sent even when IWC didn't start one.</summary>
    public async Task StopAsync(CancellationToken ct = default)
    {
        var profile = RadioProfile.OrDefault(_radio.ModelId);
        if (_radio.IsConnected && profile.HasRadioScan)
            await _radio.RadioScanCodeAsync(0x00, ct);
        MarkStopped(StopReason.Operator);
    }

    /// <summary>
    /// A memory, mode or bank change through IWC stops the radio's scan:
    /// keep the status in step.
    /// </summary>
    public void MarkStopped(StopReason why = StopReason.Operator)
    {
        lock (_gate)
        {
            _watch?.Cancel();
            _watch = null;
            if (_status.Scanning)
            {
                _status = _status with { Scanning = false, StoppedBy = why, FrequencyHz = _frequency() };
                Log?.Invoke($"Radio scan stopped ({why})");
            }
        }
    }

    /// <summary>Sets scan resume: "off" (0E D0) or "on" (0E D3). Returns null or why not.</summary>
    public async Task<string?> SetResumeAsync(string value, CancellationToken ct = default)
    {
        if (!RadioProfile.OrDefault(_radio.ModelId).HasRadioScan) return "IWC can't set this radio's scan resume.";
        if (!_radio.IsConnected) return "Radio is not connected.";
        byte sub = value switch { "off" => 0xD0, "on" => 0xD3, _ => 0 };
        if (sub == 0) return "Scan resume is off or on.";
        if (!await _radio.RadioScanCodeAsync(sub, ct)) return "The radio did not accept the scan resume.";
        Resume = value;
        return null;
    }

    private string Fail(string why)
    {
        lock (_gate) _status = new Status(false, StopReason.Error, _status.Kind, 0);
        Log?.Invoke($"Radio scan: {why}");
        return why;
    }

    private async Task WatchAsync(CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                await Task.Delay(PollMs, ct);
                if (!_radio.IsConnected) { MarkStopped(StopReason.Disconnected); return; }
                // The radio stops its own scan when it transmits.
                if (_transmitting()) { MarkStopped(StopReason.Transmit); return; }
            }
        }
        catch (OperationCanceledException) { }
    }
}
