using Icom_Web_Control.Services.Civ;

namespace Icom_Web_Control.Services;

/// <summary>
/// Keeps what the radio's own memory channels hold, so M▸VFO and the other
/// channel lists open at once. The IC-7100 has 495 channels and takes about
/// half a minute to read them all, so they are read in the background soon
/// after the radio connects (Toine, IWC D#318).
///
/// It only reads. In the background it leaves a gap after each channel, so the
/// panel's controls stay quick, and waits while the radio transmits. When
/// somebody is waiting for the list it reads without gaps. The list is dropped
/// when the radio disconnects. A channel IWC writes is forgotten and read
/// again; one changed at the front panel is not noticed until READ AGAIN.
/// </summary>
public sealed class RadioChannelList : BackgroundService
{
    private readonly Func<int, CancellationToken, Task<RadioMemoryChannel?>> _read;
    private readonly Func<bool> _connected;
    private readonly Func<bool> _transmitting;
    private readonly Func<string?> _model;
    private readonly ILogger<RadioChannelList> _logger;

    /// <summary>How long the radio must have been connected, or a write be past, before background reading.</summary>
    internal int SettleMs = 5000;
    /// <summary>The gap after each channel read in the background.</summary>
    internal int GapMs = 100;
    /// <summary>How often the connection is looked at.</summary>
    internal int TickMs = 500;

    private readonly object _lock = new();
    private readonly SortedDictionary<int, RadioMemoryChannel> _known = new();
    private readonly HashSet<int> _missed = new();   // asked for, no answer: not asked again until READ AGAIN
    private string? _listModel;
    private int _version;                            // moves on when anything is forgotten, so a read under way is not kept
    private long _quietSince = Environment.TickCount64;
    private Task? _pass;
    private volatile bool _hurry;
    private CancellationToken _stop;

    public RadioChannelList(IRadioController radio, RadioStateService state, ILogger<RadioChannelList> logger)
        : this(radio.ReadMemoryChannelAsync, () => radio.IsConnected, () => state.IsTransmitting, () => radio.ModelId, logger) { }

    internal RadioChannelList(Func<int, CancellationToken, Task<RadioMemoryChannel?>> read, Func<bool> connected,
        Func<bool> transmitting, Func<string?> model, ILogger<RadioChannelList> logger)
    {
        _read = read;
        _connected = connected;
        _transmitting = transmitting;
        _model = model;
        _logger = logger;
    }

    /// <summary>
    /// Every channel that answered, in order, and how many did not. Reads
    /// whatever is not known yet; <paramref name="fresh"/> reads them all again.
    /// </summary>
    public async Task<(IReadOnlyList<RadioMemoryChannel> Channels, int Misses)> GetAsync(bool fresh = false, CancellationToken ct = default)
    {
        lock (_lock)
        {
            if (fresh) ForgetAll();
            else if (_known.Count == 0) _missed.Clear();   // it never answered before: try again
        }
        while (true)
        {
            Task pass;
            lock (_lock)
            {
                Sync();
                if (_stop.IsCancellationRequested || NextUnread() == 0)
                    return (_known.Values.ToList(), _missed.Count);
                _hurry = true;
                pass = _pass ??= Task.Run(PassAsync, CancellationToken.None);
            }
            await pass.WaitAsync(ct);
        }
    }

    /// <summary>Reads one channel from the radio now, and keeps the answer.</summary>
    public async Task<RadioMemoryChannel?> ReadAsync(int channel, CancellationToken ct = default)
    {
        int version;
        lock (_lock) { Sync(); version = _version; }
        var c = await _read(channel, ct);
        if (c != null) lock (_lock) { Sync(); if (version == _version) Keep(channel, c); }
        return c;
    }

    /// <summary>Call after writing or clearing a channel: it is read again.</summary>
    public void Forget(int channel)
    {
        lock (_lock)
        {
            _version++;
            _quietSince = Environment.TickCount64;
            _known.Remove(channel);
            _missed.Remove(channel);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _stop = stoppingToken;
        while (!stoppingToken.IsCancellationRequested)
        {
            lock (_lock)
            {
                Sync();
                if (_pass == null && NextUnread() != 0 && Environment.TickCount64 - _quietSince >= SettleMs)
                    _pass = Task.Run(PassAsync, CancellationToken.None);
            }
            try { await Task.Delay(TickMs, stoppingToken); }
            catch (OperationCanceledException) { }
        }
    }

    // One pass at a time: every unread channel, until none is left or the radio goes.
    private async Task PassAsync()
    {
        int read = 0;
        var started = Environment.TickCount64;
        try
        {
            while (!_stop.IsCancellationRequested)
            {
                int ch, version;
                bool answering;
                lock (_lock)
                {
                    Sync();
                    ch = NextUnread();
                    version = _version;
                    answering = _known.Count > 0;
                }
                if (ch == 0) break;
                if (!_hurry && _transmitting())
                {
                    await Task.Delay(TickMs, _stop);
                    continue;
                }
                var c = await TryReadAsync(ch);
                if (c == null && answering) c = await TryReadAsync(ch);
                lock (_lock)
                {
                    Sync();
                    if (version == _version)
                    {
                        if (c != null) { Keep(ch, c); read++; }
                        else
                        {
                            _missed.Add(ch);
                            // A radio that never answers isn't worth waiting out, channel by channel.
                            if (_known.Count == 0 && _missed.Count >= 5)
                                for (int i = 1; i <= Count; i++) _missed.Add(i);
                        }
                    }
                }
                if (!_hurry) await Task.Delay(GapMs, _stop);
            }
        }
        catch (OperationCanceledException) { }
        finally
        {
            int missed;
            lock (_lock) { _pass = null; _hurry = false; missed = _missed.Count; }
            _logger.LogInformation("[Memories] Read {Read} of the radio's channels in {Seconds:0.0} s ({Missed} did not answer)",
                read, (Environment.TickCount64 - started) / 1000.0, missed);
        }
    }

    private async Task<RadioMemoryChannel?> TryReadAsync(int channel)
    {
        try { return await _read(channel, _stop); }
        catch (Exception ex) when (ex is not OperationCanceledException || !_stop.IsCancellationRequested)
        {
            _logger.LogDebug(ex, "[Memories] Reading radio channel {Channel} failed", channel);
            return null;
        }
    }

    // The rest are called with the lock held.

    private int Count
    {
        get
        {
            var profile = RadioProfile.OrDefault(_model());
            return profile.HasRadioMemories ? profile.MemoryChannels : 0;
        }
    }

    /// <summary>Drops the list if the radio has gone or is a different model.</summary>
    private void Sync()
    {
        var model = _model();
        if (_connected() && model == _listModel) return;
        _listModel = model;
        ForgetAll();
    }

    private void ForgetAll()
    {
        _version++;
        _quietSince = Environment.TickCount64;
        _known.Clear();
        _missed.Clear();
    }

    /// <summary>The lowest channel not asked for yet; 0 if there is none, or no radio.</summary>
    private int NextUnread()
    {
        if (!_connected()) return 0;
        for (int ch = 1, n = Count; ch <= n; ch++)
            if (!_known.ContainsKey(ch) && !_missed.Contains(ch)) return ch;
        return 0;
    }

    private void Keep(int channel, RadioMemoryChannel c)
    {
        _known[channel] = c;
        _missed.Remove(channel);
    }
}
