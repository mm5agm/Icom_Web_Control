using RadioWebControl.Core.Services.TxSafety;
using Icom_Web_Control.Services.Wsjtx;

namespace Icom_Web_Control.Services
{
    /// <summary>
    /// Turns transmit off when the SWR goes over the user's limit, whichever
    /// program or switch keyed the radio (Colin, 2026-12-17). The rules are the
    /// core's <see cref="SwrStop"/>; this gives it the meters every 100 ms and,
    /// when it says so, sends "PTT off" (1C 00 00) first and then stops what
    /// might key the radio again: WSJT-X, and a voice message played from this
    /// PC. If the radio is still transmitting a second later it also stops the
    /// radio's own CW message (17 FF) and voice memory (28 00 00). It never
    /// keys the radio.
    /// </summary>
    public sealed class SwrStopService : BackgroundService
    {
        private const int TickMs = 100;
        private const int ReloadMs = 2000;

        private readonly SwrStop _stop;
        private readonly Func<SwrStopReading> _read;
        private readonly Func<Task<SwrStopLimits>> _loadLimits;
        private readonly Func<CancellationToken, Task> _unkey;
        private readonly Func<bool, CancellationToken, Task> _stopSenders;
        private readonly ILogger<SwrStopService> _logger;
        private SwrStopLimits _limits = new(true, SwrStopLimits.DefaultLimit);
        private long _loadedAt = long.MinValue;

        public SwrStopService(SwrStop stop, TxAlertService meters, RadioStateService state, IRadioController radio,
            ISettingsService settings, WsjtxUdpService wsjtx, VoiceKeyer.PcVoiceKeyerService voice, ILogger<SwrStopService> logger)
            : this(stop, Reader(meters, state),
                async () => await settings.GetSettingsAsync() is var s ? new SwrStopLimits(s.SwrStopEnabled, s.SwrStopLimit) : default!,
                ct => radio.SetTransmitAsync(false, ct),
                async (again, ct) =>
                {
                    await wsjtx.SendHaltTxAsync(autoTxOnly: false);
                    if (voice.PlayingId is not null) await voice.StopAsync();
                    if (!again) return;
                    await radio.StopCwAsync(ct);
                    await radio.PlayVoiceMemoryAsync(0, ct); // 0 stops
                }, logger)
        {
        }

        internal SwrStopService(SwrStop stop, Func<SwrStopReading> read, Func<Task<SwrStopLimits>> loadLimits,
            Func<CancellationToken, Task> unkey, Func<bool, CancellationToken, Task> stopSenders, ILogger<SwrStopService> logger)
        {
            _stop = stop;
            _read = read;
            _loadLimits = loadLimits;
            _unkey = unkey;
            _stopSenders = stopSenders;
            _logger = logger;
        }

        private static Func<SwrStopReading> Reader(TxAlertService meters, RadioStateService state)
        {
            var tune = new TuneStart();
            return () => new SwrStopReading(state.IsTransmitting, meters.CurrentSwr, state.Power,
                tune.Update(state.AtuTuning, Environment.TickCount64));
        }

        /// <summary>When the radio's antenna tuner last went to TUNING, from the state the tune button and the poll keep.</summary>
        internal sealed class TuneStart
        {
            private bool _was;
            private long? _at;

            public long? Update(bool tuning, long nowMs)
            {
                if (tuning && !_was) _at = nowMs;
                _was = tuning;
                return _at;
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(TickMs));
            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    try { await TickAsync(stoppingToken); }
                    catch (Exception ex) when (ex is not OperationCanceledException) { _logger.LogError(ex, "[SwrStop] look failed"); }
                }
            }
            catch (OperationCanceledException) { }
        }

        /// <summary>One look. True if transmit off was due.</summary>
        internal async Task<bool> TickAsync(CancellationToken ct)
        {
            long now = Environment.TickCount64;
            if (_loadedAt == long.MinValue || now - _loadedAt >= ReloadMs)
            {
                // GetSettingsAsync reads the file each time, so not every tick.
                // If it can't be read, carry on with the last limits.
                _loadedAt = now;
                try { _limits = await _loadLimits(); }
                catch (Exception ex) { _logger.LogDebug(ex, "[SwrStop] settings not read"); }
            }

            if (!_stop.Update(_read(), _limits)) return false;

            var e = _stop.Last!;
            if (e.StillTransmitting)
                _logger.LogWarning("[SwrStop] Still transmitting into a high SWR ({Swr:0.0}:1): sending transmit off again. Is a PTT or footswitch held down?", e.Swr);
            else
                _logger.LogWarning("[SwrStop] SWR {Swr:0.0}:1 is over the stop limit of {Limit:0.0}:1: transmit off", e.Swr, e.Limit);

            // Transmit off goes first, and the rest is tried even if it fails.
            // A failure is sent again in a second while the radio transmits.
            try { await _unkey(ct); }
            catch (Exception ex) when (ex is not OperationCanceledException) { _logger.LogError(ex, "[SwrStop] Sending transmit off failed"); }
            try { await _stopSenders(e.StillTransmitting, ct); }
            catch (Exception ex) when (ex is not OperationCanceledException) { _logger.LogWarning(ex, "[SwrStop] Stopping WSJT-X or a message failed"); }
            return true;
        }
    }
}
