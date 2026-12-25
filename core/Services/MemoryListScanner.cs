using RadioWebControl.Core.Models;

namespace RadioWebControl.Core.Services
{
    /// <summary>
    /// What the list scan needs from the radio. Each app fills it in with its
    /// own CAT or CI-V: the scan itself never knows which radio it drives.
    /// </summary>
    public interface IListScanRadio
    {
        bool IsConnected { get; }
        bool IsTransmitting { get; }
        /// <summary>The frequency of the receiver being scanned, as the app last heard it.</summary>
        long FrequencyHz { get; }
        /// <summary>That receiver's S-meter, raw from the radio (0-255 on both brands).</summary>
        int SMeterRaw { get; }
        /// <summary>Whether ReadSquelchOpenAsync works on this radio. An app
        /// that can't read its radio's squelch leaves both of these alone.</summary>
        bool HasSquelchStatus => false;
        /// <summary>Asks the radio whether its squelch is open. Null if it
        /// didn't answer.</summary>
        Task<bool?> ReadSquelchOpenAsync(CancellationToken ct) => Task.FromResult<bool?>(null);
        /// <summary>Put the memory's frequency and mode on that receiver. Only
        /// those two: antennas, filters and the rest are left alone, so relays
        /// don't click on every step. Must never transmit.</summary>
        Task TuneAsync(AppMemory memory, CancellationToken ct);
    }

    /// <summary>Why the scan isn't running, for the page to say.</summary>
    public enum ListScanStop { None, Operator, Signal, Transmit, Tuned, Disconnected, Error }

    /// <param name="Bank">The saved bank being scanned, or null for the
    /// memory list.</param>
    public sealed record ListScanStatus(
        bool Scanning, ListScanStop StoppedBy, int? MemoryId, string? Label, long FrequencyHz,
        string? Bank = null);

    /// <summary>
    /// Scans the app's own memory list (the list on the Memories page) instead
    /// of the radio's channels: tunes to each memory in turn, listens, and
    /// stops on the first one where the S-meter reaches the level the operator
    /// chose. Works on every radio the app drives, whatever its squelch knob,
    /// scan command or memory mode. Receive only. Where the radio can say so,
    /// it can stop when the squelch opens instead (Toine, IWC D#318).
    ///
    /// Stops at once if the radio transmits, disconnects, or someone tunes
    /// away from the memory (the dial, another program, a spot click).
    /// Start again carries on from the memory after the one it stopped on.
    ///
    /// It can scan a saved bank instead of the list, without loading it
    /// (Bruce VK2RT's scan banks): an HF bank and a 6 m bank, say.
    /// </summary>
    public sealed class MemoryListScanner
    {
        public const int SettleMs = 350;   // after tuning, before the S-meter means anything
        public const int ListenMs = 900;   // listening on each memory
        public const int SampleMs = 100;
        public const int HitsToStop = 2;   // readings in a row at or over the level
        public const long TuneToleranceHz = 10;

        private readonly MemoryService _memories;
        private readonly MemoryBankService? _banks;
        private readonly IListScanRadio _radio;
        private readonly object _gate = new();
        private CancellationTokenSource? _cts;
        private Task _loop = Task.CompletedTask;
        private volatile ListScanStatus _status = new(false, ListScanStop.None, null, null, 0);
        private int? _resumeAfterId;
        private string? _resumeBank;   // the source _resumeAfterId belongs to
        private string? _bank;         // null: the memory list

        /// <summary>Delay used by the loop; tests replace it to run without waiting.</summary>
        public Func<int, CancellationToken, Task> Delay { get; set; } = (ms, ct) => Task.Delay(ms, ct);

        /// <summary>One line per start and stop, for the app's log.</summary>
        public Action<string>? Log { get; set; }

        /// <param name="banks">The saved banks, for scanning one; null when
        /// the app only scans its list.</param>
        public MemoryListScanner(MemoryService memories, IListScanRadio radio, MemoryBankService? banks = null)
        {
            _memories = memories;
            _radio = radio;
            _banks = banks;
        }

        public ListScanStatus Status => _status;

        /// <summary>The loop, for tests to await.</summary>
        public Task Loop => _loop;

        /// <summary>Starts the scan. Returns null, or why it can't start.</summary>
        /// <param name="thresholdRaw">Raw S-meter value to stop at (the page
        /// turns the operator's S-level into this with their calibration).</param>
        /// <param name="bank">A saved bank to scan instead of the memory list,
        /// or null for the list.</param>
        /// <param name="onSquelch">Stop when the radio's squelch opens, instead
        /// of at an S-meter level; thresholdRaw is then not used.</param>
        public string? Start(int thresholdRaw, string? bank = null, bool onSquelch = false)
        {
            if (string.IsNullOrWhiteSpace(bank)) bank = null;
            if (onSquelch && !_radio.HasSquelchStatus)
                return "This radio's squelch can't be read. Choose a stop level instead.";
            if (!onSquelch && (thresholdRaw < 1 || thresholdRaw > 255))
                return "The stop level must be between 1 and 255.";
            if (!_radio.IsConnected)
                return "The radio isn't connected.";
            if (_radio.IsTransmitting)
                return "The radio is transmitting.";
            if (bank != null && (_banks == null || _banks.GetBank(bank) == null))
                return $"There is no bank called {bank}.";
            if (Scannable(bank).Count < 2)
                return bank == null ? "The scan needs at least two memories in the list."
                                    : $"The scan needs at least two memories in the bank {bank}.";
            lock (_gate)
            {
                if (_status.Scanning) return null;
                _cts = new CancellationTokenSource();
                _bank = bank;
                // The place to carry on from is only good for the source it came from.
                if (_resumeBank != bank) _resumeAfterId = null;
                _status = _status with { Scanning = true, StoppedBy = ListScanStop.None, Bank = bank };
                var ct = _cts.Token;
                _loop = Task.Run(() => RunAsync(thresholdRaw, onSquelch, ct));
            }
            Log?.Invoke($"List scan started{(bank != null ? $" on bank {bank}" : "")}, {(onSquelch ? "stop when the squelch opens" : $"stop level {thresholdRaw}")}");
            return null;
        }

        public void Stop() => Finish(ListScanStop.Operator);

        private List<AppMemory> Scannable(string? bank) =>
            (bank == null ? _memories.GetAll() : _banks?.GetBank(bank) ?? [])
                .Where(m => m.FrequencyHz > 0).ToList();

        private void Finish(ListScanStop why, AppMemory? on = null)
        {
            lock (_gate)
            {
                if (!_status.Scanning) return;
                _cts?.Cancel();
                var s = _status;
                _status = new ListScanStatus(false, why,
                    on?.Id ?? s.MemoryId, on?.Label ?? s.Label, on?.FrequencyHz ?? s.FrequencyHz, s.Bank);
                _resumeAfterId = _status.MemoryId;
                _resumeBank = s.Bank;
            }
            Log?.Invoke($"List scan stopped: {why}{(on != null ? $" on {on.Label} ({on.FrequencyHz} Hz)" : "")}");
        }

        private async Task RunAsync(int thresholdRaw, bool onSquelch, CancellationToken ct)
        {
            try
            {
                var bank = _bank;
                var list = Scannable(bank);
                int i = _resumeAfterId is int after ? list.FindIndex(m => m.Id == after) + 1 : 0;
                while (!ct.IsCancellationRequested)
                {
                    list = Scannable(bank);      // edits while scanning take effect next step
                    if (list.Count < 2) { Finish(ListScanStop.Operator); return; }
                    if (i >= list.Count || i < 0) i = 0;
                    var m = list[i];
                    if (!_radio.IsConnected) { Finish(ListScanStop.Disconnected, m); return; }
                    if (_radio.IsTransmitting) { Finish(ListScanStop.Transmit, m); return; }

                    await _radio.TuneAsync(m, ct);
                    _status = _status with { MemoryId = m.Id, Label = m.Label, FrequencyHz = m.FrequencyHz };
                    await Delay(SettleMs, ct);

                    int hits = 0;
                    bool answered = !onSquelch;
                    for (int t = 0; t < ListenMs; t += SampleMs)
                    {
                        if (!_radio.IsConnected) { Finish(ListScanStop.Disconnected, m); return; }
                        if (_radio.IsTransmitting) { Finish(ListScanStop.Transmit, m); return; }
                        if (Math.Abs(_radio.FrequencyHz - m.FrequencyHz) > TuneToleranceHz)
                        {
                            Finish(ListScanStop.Tuned, m); return;
                        }
                        bool signal;
                        if (onSquelch)
                        {
                            var open = await _radio.ReadSquelchOpenAsync(ct);
                            answered |= open != null;
                            signal = open == true;
                        }
                        else signal = _radio.SMeterRaw >= thresholdRaw;
                        hits = signal ? hits + 1 : 0;
                        if (hits >= HitsToStop) { Finish(ListScanStop.Signal, m); return; }
                        await Delay(SampleMs, ct);
                    }
                    // Not one answer on this memory: say so, or the scan would
                    // go round for ever and never stop on anything.
                    if (!answered)
                    {
                        Log?.Invoke("List scan: the radio didn't answer when asked if its squelch is open");
                        Finish(ListScanStop.Error, m);
                        return;
                    }
                    i++;
                }
            }
            catch (OperationCanceledException) { /* Stop() */ }
            catch (Exception ex)
            {
                Log?.Invoke($"List scan failed: {ex.Message}");
                Finish(ListScanStop.Error);
            }
        }
    }
}
