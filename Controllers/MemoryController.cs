using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using RadioWebControl.Core.Models;
using RadioWebControl.Core.Services;

namespace Icom_Web_Control.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MemoryController : ControllerBase
    {
        private static readonly Dictionary<char, string> CodeToMode = new()
        {
            { '1', "LSB" }, { '2', "USB" }, { '3', "CW-U" }, { '4', "FM" },
            { '5', "AM" },  { '6', "RTTY-L" }, { '7', "CW-L" }, { '8', "DATA-L" },
            { '9', "RTTY-U" }, { 'A', "DATA-FM" }, { 'B', "FM-N" }, { 'C', "DATA-U" },
            { 'D', "AM-N" }, { 'E', "PSK" }, { 'F', "DATA-FM-N" }
        };

        private static readonly Dictionary<string, char> ModeToCode = new()
        {
            { "LSB", '1' }, { "USB", '2' }, { "CW-U", '3' }, { "FM", '4' },
            { "AM", '5' }, { "RTTY-L", '6' }, { "CW-L", '7' }, { "DATA-L", '8' },
            { "RTTY-U", '9' }, { "DATA-FM", 'A' }, { "FM-N", 'B' }, { "DATA-U", 'C' },
            { "AM-N", 'D' }, { "PSK", 'E' }, { "DATA-FM-N", 'F' }
        };

        private readonly MemoryService _memoryService;
        private readonly ISettingsService _settingsService;
        private readonly RadioStateService _radioStateService;
        private readonly ILogger<MemoryController> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly MemoryBankService _bankService;
        private readonly IRadioController _radio;
        private readonly MemoryListScanner _scanner;
        private readonly IcomRadioScan _radioScan;
        private readonly RadioChannelList _radioChannels;
        private static volatile bool _lastWasRadio;

        // A 7300's record written to another radio's layout would corrupt the channel.
        private const string NoMemoryWritesText =
            "IWC can't write this radio's own memory channels yet. It can read them, and your memory list in IWC still works.";
        private bool NoMemoryWrites => !RadioProfile.OrDefault(_radio.ModelId).CanWriteMemories;

        // Reading nothing from a radio IWC can't read must not look like an empty
        // radio: Load (Replace) would then clear the user's list.
        private const string NoRadioMemoriesText =
            "IWC can't read or write this radio's own memory channels yet. Your memory list in IWC still works.";
        private bool NoRadioMemories => !RadioProfile.OrDefault(_radio.ModelId).HasRadioMemories;

        public MemoryController(
            MemoryService memoryService,
            ISettingsService settingsService,
            RadioStateService radioStateService,
            ILogger<MemoryController> logger,
            IWebHostEnvironment env,
            MemoryBankService bankService,
            IRadioController radio,
            MemoryListScanner scanner,
            IcomRadioScan radioScan,
            RadioChannelList radioChannels)
        {
            _memoryService = memoryService;
            _settingsService = settingsService;
            _radioStateService = radioStateService;
            _logger = logger;
            _env = env;
            _bankService = bankService;
            _radio = radio;
            _scanner = scanner;
            _radioScan = radioScan;
            _radioChannels = radioChannels;
        }

        // ── CRUD ─────────────────────────────────────────────────────────────

        [HttpGet]
        public IActionResult GetAll() => Ok(_memoryService.GetAll());

        // What the connected radio's memories can do, so every memory window
        // hides the Import/Export buttons it can't use.
        [HttpGet("radio-support")]
        public async Task<IActionResult> RadioSupport()
        {
            var model = (await _settingsService.GetSettingsAsync()).RadioModel;
            return Ok(new
            {
                canImport = !NoRadioMemories,
                canExport = !NoRadioMemories && !NoMemoryWrites,
                lastChannel = RadioChannelCount,
                dual = RadioCapabilities.IsDualReceiver(model),
                canScan = true,
                listListen = true,   // the list scan's listening time can be set
                listResume = true,    // the list scan can go on by itself after a signal
                squelchStop = true,   // the list scan can stop when the squelch opens
                scanning = _scanner.Status.Scanning || _radioScan.Current.Scanning,
                radioScans = _radio.IsConnected ? IcomRadioScan.Kinds(RadioProfile.OrDefault(_radio.ModelId)) : Array.Empty<string>(),
                scanResume = _radio.IsConnected ? IcomRadioScan.ResumeChoices(RadioProfile.OrDefault(_radio.ModelId)) : Array.Empty<string>(),
                memoryMode = RadioProfile.OrDefault(_radio.ModelId).HasMemoryMode,
                banks = RadioProfile.OrDefault(_radio.ModelId).MemoryBanks,
                radioScan = RadioProfile.OrDefault(_radio.ModelId).HasRadioScan,
            });
        }

        // ── The radio's own memory mode and scans ───────────────────────────
        // For the Radio Panel's VFO, MEMO, BANK, RADIO SCAN and S.SCAN keys
        // and memory-mode M.CH steps. Plain CI-V 07, 08 and 0E: none transmits.
        // The radio doesn't report its scan state, so the page keeps track.

        private async Task<IActionResult> RadioAck(Func<Task<bool>> send, string what)
        {
            if (!_radio.IsConnected) return StatusCode(503, new { error = "Radio is not connected." });
            if (!await send()) return StatusCode(504, new { error = $"The radio did not accept {what}." });
            return Ok(new { ok = true });
        }

        [HttpPost("radio-mode/{mode}")]
        public Task<IActionResult> RadioMode(string mode)
        {
            if (!RadioProfile.OrDefault(_radio.ModelId).HasMemoryMode)
                return Task.FromResult<IActionResult>(Conflict(new { error = "IWC can't switch this radio to memory mode." }));
            bool memory = string.Equals(mode, "memory", StringComparison.OrdinalIgnoreCase);
            if (!memory && !string.Equals(mode, "vfo", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult<IActionResult>(BadRequest(new { error = "Mode is memory or vfo." }));
            _radioScan.MarkStopped();
            _scanner.Leave();
            return RadioAck(() => _radio.SetMemoryModeAsync(memory, CancellationToken.None), memory ? "memory mode" : "VFO mode");
        }

        // check: a channel typed by number may be empty. Read it first, so the
        // radio isn't sent to one with nothing in it.
        [HttpPost("radio-select/{ch:int}")]
        public async Task<IActionResult> RadioSelectChannel(int ch, [FromQuery] bool check = false)
        {
            var profile = RadioProfile.OrDefault(_radio.ModelId);
            if (!profile.HasMemoryMode)
                return Conflict(new { error = "IWC can't switch this radio to memory mode." });
            if (ch < 1 || ch > RadioChannelCount)
                return BadRequest(new { error = "No such channel." });
            RadioMemoryChannel? c = null;
            if (check)
            {
                if (!_radio.IsConnected)
                    return StatusCode(503, new { error = "Radio is not connected." });
                c = await _radioChannels.ReadAsync(ch);
                if (c == null) return StatusCode(504, new { error = "The radio did not answer the memory read." });
                if (c.IsEmpty || c.FrequencyHz <= 0) return Conflict(new { error = $"{profile.ChannelLabel(ch)} is empty." });
            }
            _radioScan.MarkStopped();
            _scanner.Leave();
            var result = await RadioAck(() => _radio.SelectMemoryChannelAsync(ch, CancellationToken.None), $"channel {ch}");
            if (result is OkObjectResult && profile.MemoryBanks > 0)
                await RememberBankAsync((ch - 1) / Ic7100MemoryCodec.ChannelsPerBank + 1);
            if (result is OkObjectResult && c != null)
                return Ok(new { ok = true, channel = ch, frequencyHz = c.FrequencyHz });
            return result;
        }

        // Saved only when it changes: M.CH steps come here one after another.
        private async Task RememberBankAsync(int? bank = null, bool? all = null)
        {
            var s = await _settingsService.GetSettingsAsync();
            if (s.RadioMemoryBank == (bank ?? s.RadioMemoryBank) && s.RadioMemoryAllBanks == (all ?? s.RadioMemoryAllBanks)) return;
            s.RadioMemoryBank = bank ?? s.RadioMemoryBank;
            s.RadioMemoryAllBanks = all ?? s.RadioMemoryAllBanks;
            await _settingsService.SaveSettingsAsync(s);
        }

        // The M.CH keys go through every bank. Nothing is sent to the radio.
        [HttpPost("radio-bank/all")]
        public async Task<IActionResult> RadioAllBanks()
        {
            if (RadioProfile.OrDefault(_radio.ModelId).MemoryBanks == 0)
                return Conflict(new { error = "This radio has no memory banks IWC can select." });
            await RememberBankAsync(all: true);
            return Ok(new { ok = true });
        }

        [HttpPost("radio-bank/{bank:int}")]
        public async Task<IActionResult> RadioSelectBank(int bank)
        {
            var profile = RadioProfile.OrDefault(_radio.ModelId);
            if (!profile.HasMemoryMode || profile.MemoryBanks == 0)
                return Conflict(new { error = "This radio has no memory banks IWC can select." });
            if (bank < 1 || bank > profile.MemoryBanks)
                return BadRequest(new { error = "No such bank." });
            _radioScan.MarkStopped();
            _scanner.Leave();
            // At the bank's channel 1, so the page knows where the radio is: the
            // radio comes up on whichever channel it last had, and can't say
            // which (Toine, D#318). If it won't take the channel, the bank alone.
            int first = (bank - 1) * Ic7100MemoryCodec.ChannelsPerBank + 1;
            bool atFirst = _radio.IsConnected && await _radio.SelectMemoryChannelAsync(first, CancellationToken.None);
            if (!atFirst)
            {
                var result = await RadioAck(() => _radio.SelectMemoryBankAsync(bank, CancellationToken.None), $"bank {bank}");
                if (result is not OkObjectResult) return result;
            }
            await RememberBankAsync(bank, all: false);
            return Ok(new { ok = true, channel = atFirst ? first : 0 });
        }

        // Not {action}: that name is reserved for MVC's own route token.
        [HttpPost("radio-scan/{what}")]
        public async Task<IActionResult> RadioScan(string what)
        {
            if (!RadioProfile.OrDefault(_radio.ModelId).HasRadioScan)
                return Conflict(new { error = "IWC can't start this radio's own scans." });
            if (!_radio.IsConnected) return StatusCode(503, new { error = "Radio is not connected." });
            what = what.ToLowerInvariant();
            string? why;
            if (what == "stop") { await _radioScan.StopAsync(); return Ok(new { ok = true }); }
            if (what == "resume-on" || what == "resume-off") why = await _radioScan.SetResumeAsync(what[7..]);
            else
            {
                if (_scanner.Status.Scanning) return Conflict(new { error = "The list scan is running. Stop it first." });
                _lastWasRadio = true;
                why = await _radioScan.StartAsync(what);
            }
            return why == null ? Ok(new { ok = true }) : Conflict(new { error = why });
        }

        // ── List scan ───────────────────────────────────────────────────────
        // Scans IWC's own memory list (MemoryListScanner, in the core): tunes
        // to each memory in turn and stops on a signal: at an S-meter level,
        // whatever the radio's squelch is set to, or when its squelch opens.
        public class ScanRequest
        {
            public string Action { get; set; } = "";   // "start", "stop", "resume" or "listen"
            /// <summary>List scan only: what to do on a signal: "off" (stop),
            /// "time" (go on after 5 s) or "pause" (go on when it has gone).
            /// Action "resume" changes it while scanning.</summary>
            public string? Resume { get; set; }
            /// <summary>List scan only: seconds to listen on each memory, 0.5
            /// to 10; 1 if left out. Action "listen" changes it while scanning.</summary>
            public double? Listen { get; set; }
            /// <summary>"list" (default) or "radio".</summary>
            public string? Source { get; set; }
            /// <summary>Raw S-meter value to stop at (list scan only); the page
            /// works it out from the operator's S-level and their meter calibration.</summary>
            public int ThresholdRaw { get; set; }
            /// <summary>List scan only: stop when the radio's squelch opens,
            /// instead of at ThresholdRaw.</summary>
            public bool Squelch { get; set; }
            /// <summary>List scan only: a saved bank to scan, without loading
            /// it, instead of the memory list.</summary>
            public string? Bank { get; set; }
            /// <summary>Radio scan only: which one (radio-support radioScans); memory if empty.</summary>
            public string? Kind { get; set; }
        }

        public class ScanResumeRequest
        {
            public string Value { get; set; } = "";
        }

        // The radio's scan resume, off (0E D0) or on (0E D3). The radio can't
        // be asked, so GET gives the last value IWC set, or null.
        [HttpGet("scan-resume")]
        public IActionResult ScanResume() => Ok(new { value = _radioScan.Resume });

        [HttpPost("scan-resume")]
        public async Task<IActionResult> SetScanResume([FromBody] ScanResumeRequest request)
        {
            var why = await _radioScan.SetResumeAsync(request?.Value ?? "");
            return why == null ? Ok(new { value = request!.Value }) : Conflict(new { error = why });
        }

        [HttpGet("scan")]
        public IActionResult ScanStatus() => Ok(ScanStatusBody());

        private object ScanStatusBody()
        {
            var rs = _radioScan.Current;
            if (rs.Scanning || (_lastWasRadio && !_scanner.Status.Scanning))
                return new
                {
                    source = "radio",
                    kind = rs.Kind,
                    scanning = rs.Scanning,
                    stoppedBy = rs.StoppedBy.ToString().ToLowerInvariant(),
                    memoryId = (int?)null,
                    label = (string?)null,
                    frequencyHz = rs.FrequencyHz,
                };
            var st = _scanner.Status;
            var place = _scanner.Place;
            return new
            {
                source = "list",
                scanning = st.Scanning,
                stoppedBy = st.StoppedBy.ToString().ToLowerInvariant(),
                memoryId = st.MemoryId,
                label = st.Label,
                frequencyHz = st.FrequencyHz,
                bank = st.Bank,
                waiting = st.Waiting,
                resume = _scanner.Resume.ToString().ToLowerInvariant(),
                listen = _scanner.ListenSeconds,
                inUse = place.InUse,
                number = place.Number,
                count = place.Count,
            };
        }

        [HttpPost("scan")]
        public async Task<IActionResult> Scan([FromBody] ScanRequest request)
        {
            if (string.Equals(request?.Action, "resume", StringComparison.OrdinalIgnoreCase))
                return _scanner.SetResume(request!.Resume) ? Ok(ScanStatusBody())
                    : BadRequest(new { error = "resume must be 'off', 'time' or 'pause'" });
            if (string.Equals(request?.Action, "listen", StringComparison.OrdinalIgnoreCase))
                return _scanner.SetListen(request!.Listen ?? 0) ? Ok(ScanStatusBody())
                    : BadRequest(new { error = FormattableString.Invariant($"listen must be {MemoryListScanner.ListenSecondsMin} to {MemoryListScanner.ListenSecondsMax} seconds") });
            bool start = string.Equals(request?.Action, "start", StringComparison.OrdinalIgnoreCase);
            if (!start && !string.Equals(request?.Action, "stop", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { error = "action must be 'start', 'stop', 'resume' or 'listen'" });
            if (!start)
            {
                _scanner.Stop();
                if (_radioScan.Current.Scanning || _lastWasRadio) await _radioScan.StopAsync();
                return Ok(ScanStatusBody());
            }
            bool radio = string.Equals(request!.Source, "radio", StringComparison.OrdinalIgnoreCase);
            if (radio ? _scanner.Status.Scanning : _radioScan.Current.Scanning)
                return Conflict(new { error = "The other scan is running. Stop it first." });
            _lastWasRadio = radio;
            if (!radio && !_scanner.Status.Scanning)
            {
                _scanner.SetResume(request.Resume ?? "off");
                _scanner.SetListen(request.Listen ?? MemoryListScanner.ListenSecondsDefault);
            }
            var why = radio ? await _radioScan.StartAsync(request.Kind ?? "memory") : _scanner.Start(request.ThresholdRaw, request.Bank, request.Squelch);
            return why == null ? Ok(ScanStatusBody()) : Conflict(new { error = why });
        }

        // The keypad's CHANNEL choice while M▸SCAN is in use: memory n of the
        // list or bank being scanned, counting only those with a frequency.
        [HttpPost("scan/go/{n:int}")]
        public async Task<IActionResult> ScanGo(int n)
        {
            if (_radioScan.Current.Scanning)
                return Conflict(new { error = "The radio's own scan is running. Stop it first." });
            var why = await _scanner.GoToAsync(n);
            if (why != null) return Conflict(new { error = why });
            _lastWasRadio = false;
            return Ok(ScanStatusBody());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AppMemory memory)
        {
            if (string.IsNullOrWhiteSpace(memory.Mode)) memory.Mode = "USB";
            var created = await _memoryService.AddAsync(memory);
            return Ok(created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AppMemory memory)
        {
            memory.Id = id;
            if (!await _memoryService.UpdateAsync(memory))
                return NotFound();
            return Ok(memory);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _memoryService.DeleteAsync(id))
                return NotFound();
            return Ok();
        }

        // ── Recall (tune the active VFO to a memory) ────────────────────────

        // vfo ("A" or "B") names the VFO to tune, for a page with VFO tabs of
        // its own (RTTY Contest's MEM); left out, the active VFO, as before.
        [HttpPost("{id:int}/recall")]
        public async Task<IActionResult> Recall(int id, [FromQuery] string? vfo = null)
        {
            var memory = _memoryService.GetById(id);
            if (memory == null) return NotFound();

            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });

            // Recall tunes the VFO asked for, else the active one, to the memory. IWC
            // drives the IC-7300 through the CI-V seam (IRadioController), so the
            // two universal fields — mode and frequency — are pushed here, and
            // then an FM memory's tones and shift (MemoryFmSetup). The Yaesu-specific
            // extras the old CAT recall also sent (clarifier, antenna, roofing
            // filter, NB/NR/AGC, per-memory power) are not part of the IC-7300
            // memory model; they remain stored in the app memory but are not
            // applied. A later CI-V Memories block can extend this if wanted.
            var target = vfo is "A" or "B" ? vfo : _radioStateService.ActiveVfo == 1 ? "B" : "A";
            var rvfo = target == "B" ? RadioVfo.B : RadioVfo.A;

            try
            {
                await MemoryFmSetup.PrepareAsync(_radio, _radioStateService, rvfo, memory);

                // Mode before frequency so the radio applies any mode-dependent
                // offset (e.g. CW pitch) before it tunes — avoids a small landing
                // error on the first read-back.
                if (!string.IsNullOrEmpty(memory.Mode))
                {
                    await _radio.SetModeAsync(rvfo, memory.Mode, CancellationToken.None);
                    if (rvfo == RadioVfo.B) _radioStateService.ModeB = memory.Mode;
                    else _radioStateService.ModeA = memory.Mode;
                    await Task.Delay(50);
                }

                await _radio.SetFrequencyHzAsync(rvfo, memory.FrequencyHz, CancellationToken.None);
                if (rvfo == RadioVfo.B) _radioStateService.FrequencyB = memory.FrequencyHz;
                else _radioStateService.FrequencyA = memory.FrequencyHz;

                var note = await MemoryFmSetup.ApplyAsync(_radio, _radioStateService, rvfo, memory);
                if (note != null) _logger.LogWarning("Memory {Id}: {Note}", id, note);

                _logger.LogInformation("Recalled memory {Id} ('{Label}') to VFO-{Vfo}: {Freq} Hz {Mode}",
                    id, memory.Label, rvfo, memory.FrequencyHz, memory.Mode);

                return Ok(new { recalled = true, vfo = rvfo.ToString(), frequencyHz = memory.FrequencyHz, mode = memory.Mode, note });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to recall memory {Id} to the radio", id);
                return StatusCode(500, new { error = "Failed to tune the radio to that memory." });
            }
        }

        // ── Save current VFO state as a new memory (with advanced fields) ────
        //
        // Reads the live radio state from RadioStateService so we capture
        // every field at the moment the user clicked "Save to Mem", rather
        // than asking the browser to round up scattered DOM values.
        public class SaveVfoRequest
        {
            public string Label { get; set; } = "";
            public string? Notes { get; set; }
        }

        [HttpPost("save-vfo/{vfo}")]
        public async Task<IActionResult> SaveVfo(string vfo, [FromBody] SaveVfoRequest? request)
        {
            bool isA = string.Equals(vfo, "A", StringComparison.OrdinalIgnoreCase);
            var mem = new AppMemory
            {
                Label             = string.IsNullOrWhiteSpace(request?.Label) ? "" : request!.Label.Trim(),
                FrequencyHz       = isA ? _radioStateService.FrequencyA : _radioStateService.FrequencyB,
                Mode              = (isA ? _radioStateService.ModeA : _radioStateService.ModeB) ?? "USB",
                ClarifierOffsetHz = isA ? _radioStateService.ClarifierOffsetA : _radioStateService.ClarifierOffsetB,
                RxClarOn          = _radioStateService.RxClarOn,
                TxClarOn          = _radioStateService.TxClarOn,
                Antenna           = isA ? _radioStateService.AntennaA : _radioStateService.AntennaB,
                IfWidthCode       = isA ? _radioStateService.IfWidthA : _radioStateService.IfWidthB,
                IfShiftHz         = isA ? _radioStateService.IfShiftA : _radioStateService.IfShiftB,
                RoofingCode       = isA ? _radioStateService.RoofingFilterA : _radioStateService.RoofingFilterB,
                NbOn              = (isA ? _radioStateService.NbA : _radioStateService.NbB) == "1",
                NbLevel           = isA ? _radioStateService.NbLevelA : _radioStateService.NbLevelB,
                NrLevel           = isA ? _radioStateService.NrA : _radioStateService.NrB,
                AgcMode           = isA ? _radioStateService.AgcA : _radioStateService.AgcB,
                PowerWatts        = _radioStateService.Power > 0 ? _radioStateService.Power : (int?)null,
                Notes             = request?.Notes,
            };
            var created = await _memoryService.AddAsync(mem);
            return Ok(created);
        }

        // ── Import from Radio ────────────────────────────────────────────────

        public class ImportRequest
        {
            public string Mode { get; set; } = "replace"; // "replace" or "merge"
        }

        // The IC-7300 has 99 internal memory channels, read/written whole over
        // CI-V 1A 00 (IRadioController.ReadMemoryChannelAsync / Write / Clear).
        // Only the three universal fields survive the round-trip — label (channel
        // name), frequency and mode — because that is all the radio's channel model
        // holds that maps to an app memory. The app's advanced fields (NB/NR/AGC,
        // per-memory power, notes) stay app-side. Memory read/write never keys TX.
        private int RadioChannelCount => RadioProfile.OrDefault(_radio.ModelId).MemoryChannels;

        [HttpPost("import-radio")]
        [RequestSizeLimit(1_000_000)]
        public async Task<IActionResult> ImportFromRadio([FromBody] ImportRequest request)
        {
            if (NoRadioMemories) return Conflict(new { error = NoRadioMemoriesText });
            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });

            bool replace = string.Equals(request?.Mode, "replace", StringComparison.OrdinalIgnoreCase);

            var imported = new List<AppMemory>();
            var (channels, misses) = await _radioChannels.GetAsync(fresh: true);
            // Gone part way: say so, and leave the memory list alone.
            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });
            foreach (var channel in channels)
            {
                if (channel.IsEmpty || channel.FrequencyHz <= 0) continue;

                var entry = new AppMemory
                {
                    Label       = string.IsNullOrWhiteSpace(channel.Name) ? RadioProfile.OrDefault(_radio.ModelId).ChannelLabel(channel.Channel) : channel.Name.Trim(),
                    FrequencyHz = channel.FrequencyHz,
                    Mode        = string.IsNullOrWhiteSpace(channel.Mode) ? "USB" : channel.Mode,
                };
                FillFm(entry, channel);
                imported.Add(entry);
            }

            if (imported.Count == 0)
            {
                var reason = misses > 0
                    ? "The radio did not respond to memory reads. Check the connection and try again."
                    : "No programmed memory channels were found on the radio.";
                _logger.LogInformation("Import from radio found no channels ({Misses} misses)", misses);
                return Ok(new { imported = 0, warning = reason });
            }

            if (replace)
            {
                await _memoryService.ReplaceAllAsync(imported);
                _logger.LogInformation("Imported {Count} memory channels from the radio (replace)", imported.Count);
                return Ok(new { imported = imported.Count, skipped = 0 });
            }

            // Add: a memory already in the list (same frequency and mode) isn't added again.
            int added = await _memoryService.MergeNewAsync(imported);
            _logger.LogInformation("Imported {Count} memory channels from the radio (add; {Skipped} already in the list)",
                added, imported.Count - added);
            return Ok(new { imported = added, skipped = imported.Count - added });
        }

        // An FM channel's tones and shift. A 7300 keeps the shift as a split channel.
        internal static void FillFm(AppMemory m, RadioMemoryChannel c)
        {
            if (!MemoryFmSetup.IsFm(m.Mode)) return;
            m.ToneTxTenths = c.ToneTxTenths;
            m.ToneRxTenths = c.ToneRxTenths;
            long tx = c.SplitOn ? c.TxFrequencyHz : c.FrequencyHz + (c.DuplexOffsetHz ?? 0);
            (m.RepeaterShift, m.RepeaterOffsetHz) = MemoryFmSetup.ShiftBetween(c.FrequencyHz, tx);
        }

        // ── Export to Radio ──────────────────────────────────────────────────

        [HttpPost("export-radio")]
        public async Task<IActionResult> ExportToRadio()
        {
            if (NoRadioMemories) return Conflict(new { error = NoRadioMemoriesText });
            if (NoMemoryWrites) return Conflict(new { error = NoMemoryWritesText });
            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });

            // "Replace all": write app memories into channels 1..N, then clear the
            // remaining channels so the radio ends up matching the app exactly.
            var memories = _memoryService.GetAll()
                .Where(m => m.FrequencyHz > 0)
                .Take(RadioChannelCount)
                .ToList();

            int written = 0;
            for (int i = 0; i < memories.Count; i++)
            {
                var ok = await _radio.WriteMemoryChannelAsync(ToRadioChannel(memories[i], i + 1), CancellationToken.None);
                _radioChannels.Forget(i + 1);
                if (ok) written++;
            }
            for (int ch = memories.Count + 1; ch <= RadioChannelCount; ch++)
            {
                await _radio.ClearMemoryChannelAsync(ch, CancellationToken.None);
                _radioChannels.Forget(ch);
            }

            bool truncated = _memoryService.GetAll().Count(m => m.FrequencyHz > 0) > RadioChannelCount;
            _logger.LogInformation("Exported {Written} memories to the radio (replace all)", written);
            return Ok(new { written, truncated });
        }

        [HttpPost("export-radio-add")]
        public async Task<IActionResult> ExportToRadioAdd()
        {
            if (NoRadioMemories) return Conflict(new { error = NoRadioMemoriesText });
            if (NoMemoryWrites) return Conflict(new { error = NoMemoryWritesText });
            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });

            // Read every channel first: which are empty, and what the others
            // hold. A memory the radio already has (same frequency and mode) is
            // not written again, so Import followed by Export (Add) no longer
            // copies every channel a second time. The rest go into the empty
            // channels, lowest first, in list order.
            var empty = new List<int>();
            var onRadio = new List<(long, string)>();
            // One that did not answer is neither written to nor compared.
            var (channels, misses) = await _radioChannels.GetAsync(fresh: true);
            if (channels.Count == 0)
                return StatusCode(504, new { error = "The radio did not respond to memory reads." });
            foreach (var existing in channels)
            {
                if (existing.IsEmpty || existing.FrequencyHz <= 0) empty.Add(existing.Channel);
                else onRadio.Add((existing.FrequencyHz, existing.Mode ?? ""));
            }

            var (toWrite, skipped) = SkipAlreadyOnRadio(_memoryService.GetAll().Where(m => m.FrequencyHz > 0).ToList(), onRadio);
            int written = 0, placed = Math.Min(toWrite.Count, empty.Count);
            for (int i = 0; i < placed; i++)
            {
                if (await _radio.WriteMemoryChannelAsync(ToRadioChannel(toWrite[i], empty[i]), CancellationToken.None))
                    written++;
                _radioChannels.Forget(empty[i]);
            }
            int noRoom = toWrite.Count - placed;

            _logger.LogInformation("Added {Written} memories into the radio's empty channels; {Skipped} already on the radio, {NoRoom} had no room, {Misses} channels unread",
                written, skipped, noRoom, misses);
            return Ok(new { written, skipped, noRoom });
        }

        /// <summary>
        /// The app memories Export (Add) writes: those the radio doesn't
        /// already hold with the same frequency and mode. Modes are compared
        /// as the names IWC reads and writes (LSB, DATA-L ...), ignoring case;
        /// a memory with no mode is written as USB, so it is compared as USB.
        /// </summary>
        internal static (List<AppMemory> ToWrite, int Skipped) SkipAlreadyOnRadio(
            IReadOnlyList<AppMemory> memories, IEnumerable<(long FrequencyHz, string Mode)> onRadio)
        {
            var have = new HashSet<(long, string)>(onRadio.Select(o => (o.FrequencyHz, o.Mode.Trim().ToUpperInvariant())));
            var toWrite = memories.Where(m => !have.Contains((m.FrequencyHz,
                (string.IsNullOrWhiteSpace(m.Mode) ? "USB" : m.Mode).Trim().ToUpperInvariant()))).ToList();
            return (toWrite, memories.Count - toWrite.Count);
        }

        // ── The radio's own channels, one at a time (Radio panel M▸VFO / VFO▸M) ─
        //
        // The IC-7300 cannot report which channel it is on, so the panel lists
        // the channels and the operator picks one. M▸VFO reads the channel and
        // tunes the VFO to it, leaving the radio in VFO mode; it never selects
        // the channel on the radio. VFO▸M writes the VFO's frequency, mode and
        // filter over a channel, keeping its name. Neither keys TX.

        // The list RadioChannelList keeps, so usually no reading here. READ AGAIN
        // sends fresh=true, for channels changed at the radio's front panel.
        [HttpGet("radio-channels")]
        public async Task<IActionResult> RadioChannels([FromQuery] bool fresh = false)
        {
            if (NoRadioMemories) return Conflict(new { error = NoRadioMemoriesText });
            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });

            var (channels, misses) = await _radioChannels.GetAsync(fresh, HttpContext.RequestAborted);
            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });

            return Ok(new
            {
                channels = channels.Select(c => c.IsEmpty || c.FrequencyHz <= 0
                    ? new { channel = c.Channel, isEmpty = true, frequencyHz = 0L, mode = "", name = "", selected = false }
                    : new { channel = c.Channel, isEmpty = false, frequencyHz = c.FrequencyHz, mode = c.Mode, name = c.Name.Trim(), selected = c.Selected }),
                misses,
            });
        }

        [HttpPost("radio-channel/{ch:int}/to-vfo/{vfo}")]
        public async Task<IActionResult> RadioChannelToVfo(int ch, string vfo)
        {
            if (NoRadioMemories) return Conflict(new { error = NoRadioMemoriesText });
            if (ch < 1 || ch > RadioChannelCount) return BadRequest(new { error = "No such channel." });
            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });

            var c = await _radioChannels.ReadAsync(ch);
            if (c == null) return StatusCode(504, new { error = "The radio did not answer the memory read." });
            if (c.IsEmpty || c.FrequencyHz <= 0) return Conflict(new { error = $"{RadioProfile.OrDefault(_radio.ModelId).ChannelLabel(ch)} is empty." });

            _scanner.Leave();
            var v = string.Equals(vfo, "B", StringComparison.OrdinalIgnoreCase) ? RadioVfo.B : RadioVfo.A;
            // Mode, then filter, then frequency, as Recall does.
            await _radio.SetModeAsync(v, c.Mode, CancellationToken.None);
            await Task.Delay(50);
            if (c.Filter is >= 1 and <= 3)
                await _radio.SetSelectedFilterAsync(v, c.Filter, CancellationToken.None);
            if (!await _radio.SetFrequencyHzAsync(v, c.FrequencyHz, CancellationToken.None))
                return StatusCode(502, new { error = "The radio didn't take the frequency."
                    + (RadioProfile.OrDefault(_radio.ModelId).HasMemoryMode ? " If it is on a memory channel, press MEMO first." : "") });
            if (v == RadioVfo.B) { _radioStateService.ModeB = c.Mode; _radioStateService.FrequencyB = c.FrequencyHz; }
            else                 { _radioStateService.ModeA = c.Mode; _radioStateService.FrequencyA = c.FrequencyHz; }

            _logger.LogInformation("Radio channel {Ch} to VFO-{Vfo}: {Freq} Hz {Mode}", ch, v, c.FrequencyHz, c.Mode);
            return Ok(new { channel = ch, vfo = v.ToString(), frequencyHz = c.FrequencyHz, mode = c.Mode });
        }

        /// <summary>What the operator was shown for the channel when they chose it.</summary>
        public class ChannelSeen
        {
            public bool IsEmpty { get; set; }
            public long FrequencyHz { get; set; }
            public string? Mode { get; set; }
        }

        [HttpPost("radio-channel/{ch:int}/from-vfo/{vfo}")]
        public async Task<IActionResult> VfoToRadioChannel(int ch, string vfo, [FromBody] ChannelSeen? seen)
        {
            if (NoRadioMemories) return Conflict(new { error = NoRadioMemoriesText });
            if (NoMemoryWrites) return Conflict(new { error = NoMemoryWritesText });
            if (ch < 1 || ch > RadioChannelCount) return BadRequest(new { error = "No such channel." });
            if (seen == null) return BadRequest(new { error = "Say what the channel held when it was chosen." });
            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });

            bool isA = !string.Equals(vfo, "B", StringComparison.OrdinalIgnoreCase);
            long hz = isA ? _radioStateService.FrequencyA : _radioStateService.FrequencyB;
            string? mode = isA ? _radioStateService.ModeA : _radioStateService.ModeB;
            if (hz <= 0 || string.IsNullOrEmpty(mode))
                return StatusCode(503, new { error = "The VFO's frequency and mode are not known yet." });

            // Re-read, so a channel changed at the front panel since the list
            // was shown is not overwritten unseen.
            var now = await _radioChannels.ReadAsync(ch);
            if (now == null) return StatusCode(504, new { error = "The radio did not answer the memory read." });
            bool nowEmpty = now.IsEmpty || now.FrequencyHz <= 0;
            if (nowEmpty != seen.IsEmpty
                || (!nowEmpty && (now.FrequencyHz != seen.FrequencyHz || !string.Equals(now.Mode, seen.Mode, StringComparison.Ordinal))))
                return Conflict(new { error = $"Channel {ch} changed on the radio. Open the list again." });

            int fil = int.TryParse(isA ? _radioStateService.SelectedFilterA : _radioStateService.SelectedFilterB, out var f) && f is >= 1 and <= 3 ? f : 1;
            var ok = await _radio.WriteMemoryChannelAsync(new RadioMemoryChannel
            {
                Channel       = ch,
                FrequencyHz   = hz,
                Mode          = mode,
                Filter        = fil,
                TxFrequencyHz = hz,
                TxMode        = mode,
                Name          = nowEmpty ? "" : now.Name,
            }, CancellationToken.None);
            _radioChannels.Forget(ch);
            if (!ok) return StatusCode(504, new { error = "The radio did not accept the memory write." });

            _logger.LogInformation("VFO-{Vfo} to radio channel {Ch}: {Freq} Hz {Mode} FIL{Fil}", isA ? "A" : "B", ch, hz, mode, fil);
            return Ok(new { channel = ch, frequencyHz = hz, mode, name = nowEmpty ? "" : now.Name.Trim() });
        }

        /// <summary>
        /// Empties one of the radio's own channels (Radio panel M.CLR). The
        /// IC-7300's memory screen closes before a channel can be cleared at
        /// the front panel. As with VFO▸M, the channel is read again first and
        /// left alone if it no longer holds what the list showed.
        /// </summary>
        [HttpPost("radio-channel/{ch:int}/clear")]
        public async Task<IActionResult> ClearRadioChannel(int ch, [FromBody] ChannelSeen? seen)
        {
            if (NoRadioMemories) return Conflict(new { error = NoRadioMemoriesText });
            if (NoMemoryWrites) return Conflict(new { error = NoMemoryWritesText });
            if (ch < 1 || ch > RadioChannelCount) return BadRequest(new { error = "No such channel." });
            if (seen == null) return BadRequest(new { error = "Say what the channel held when it was chosen." });
            if (seen.IsEmpty) return BadRequest(new { error = $"Channel {ch} is already empty." });
            if (!_radio.IsConnected)
                return StatusCode(503, new { error = "Radio is not connected." });

            var now = await _radioChannels.ReadAsync(ch);
            if (now == null) return StatusCode(504, new { error = "The radio did not answer the memory read." });
            bool nowEmpty = now.IsEmpty || now.FrequencyHz <= 0;
            if (nowEmpty || now.FrequencyHz != seen.FrequencyHz || !string.Equals(now.Mode, seen.Mode, StringComparison.Ordinal))
                return Conflict(new { error = $"Channel {ch} changed on the radio. Open the list again." });

            var cleared = await _radio.ClearMemoryChannelAsync(ch, CancellationToken.None);
            _radioChannels.Forget(ch);
            if (!cleared)
                return StatusCode(504, new { error = "The radio did not accept the clear." });

            _logger.LogInformation("Cleared radio channel {Ch} (was {Freq} Hz {Mode} \"{Name}\")", ch, now.FrequencyHz, now.Mode, now.Name?.Trim());
            return Ok(new { channel = ch });
        }

        /// <summary>Map an app memory onto a radio channel (label→name capped at 16, split off, TX mirrors RX).</summary>
        private static RadioMemoryChannel ToRadioChannel(AppMemory m, int channel) => new()
        {
            Channel     = channel,
            FrequencyHz = m.FrequencyHz,
            Mode        = string.IsNullOrWhiteSpace(m.Mode) ? "USB" : m.Mode,
            Filter      = 1,
            Name        = (m.Label ?? "").Length > 16 ? m.Label!.Substring(0, 16) : (m.Label ?? ""),
        };

        // ── IWC starter bank (bundled with the app) ──────────────────────────
        //
        // The starter bank is a region-specific set of watering-hole memories
        // (FT8/FT4/SSB/CW/RTTY/beacons) shipped in wwwroot/data/starter-bank-*.json.
        // Three load modes are offered so the user can re-load after deleting
        // entries by accident without losing any customisations they've made:
        //
        //   add-missing  Only add entries whose labels aren't already present.
        //                Preserves edits AND restores deleted entries.
        //   append       Add every entry, even if duplicate labels result.
        //   replace      Wipe all existing memories and load the full bank.
        //                Frontend warns the user before invoking this mode.

        public class StarterBankFile
        {
            [JsonPropertyName("name")]        public string Name { get; set; } = "";
            [JsonPropertyName("description")] public string Description { get; set; } = "";
            [JsonPropertyName("entries")]     public List<AppMemory> Entries { get; set; } = new();
        }

        public class LoadStarterRequest
        {
            public string Mode { get; set; } = "add-missing"; // add-missing | append | replace
        }

        [HttpGet("starter-bank")]
        public async Task<IActionResult> GetStarterBank()
        {
            try
            {
                var bank = await LoadStarterBankFromDiskAsync();
                if (bank == null)
                    return NotFound(new { error = "Starter bank file not found for the current region." });
                return Ok(bank);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load starter bank file");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("starter-bank/load")]
        public async Task<IActionResult> LoadStarterBank([FromBody] LoadStarterRequest? request)
        {
            var mode = (request?.Mode ?? "add-missing").Trim().ToLowerInvariant();
            if (mode != "add-missing" && mode != "append" && mode != "replace")
                return BadRequest(new { error = $"Invalid mode '{mode}'. Expected add-missing, append or replace." });

            StarterBankFile? bank;
            try
            {
                bank = await LoadStarterBankFromDiskAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read starter bank file");
                return StatusCode(500, new { error = $"Failed to read starter bank: {ex.Message}" });
            }
            if (bank == null || bank.Entries.Count == 0)
                return NotFound(new { error = "Starter bank file not found or empty for the current region." });

            // Strip any IDs from the bank entries — IDs are assigned by MemoryService on insert.
            foreach (var e in bank.Entries) { e.Id = 0; e.SortOrder = 0; }

            try
            {
                int added;
                if (mode == "replace")
                {
                    await _memoryService.ReplaceAllAsync(new List<AppMemory>(bank.Entries));
                    added = bank.Entries.Count;
                }
                else if (mode == "append")
                {
                    await _memoryService.MergeAsync(new List<AppMemory>(bank.Entries));
                    added = bank.Entries.Count;
                }
                else // add-missing
                {
                    var existingLabels = new HashSet<string>(
                        _memoryService.GetAll().Select(m => (m.Label ?? "").Trim()),
                        StringComparer.OrdinalIgnoreCase);
                    var toAdd = bank.Entries
                        .Where(e => !existingLabels.Contains((e.Label ?? "").Trim()))
                        .ToList();
                    if (toAdd.Count > 0)
                        await _memoryService.MergeAsync(toAdd);
                    added = toAdd.Count;
                }

                return Ok(new
                {
                    mode,
                    added,
                    total = bank.Entries.Count,
                    bankName = bank.Name,
                    message = mode switch
                    {
                        "replace"     => $"Replaced all memories with {added} starter-bank entries.",
                        "append"      => $"Added {added} starter-bank entries (duplicates allowed).",
                        _             => added == 0
                            ? "No entries added — all starter-bank entries are already present (matched by label)."
                            : $"Added {added} missing starter-bank entries. Existing entries left untouched."
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to apply starter bank in mode {Mode}", mode);
                return StatusCode(500, new { error = $"Failed to apply starter bank: {ex.Message}" });
            }
        }

        // ── Themed starter banks ─────────────────────────────────────────────
        //
        // Split the bundled region starter bank into themed banks (FT8, FT4,
        // CW, SSB, RTTY, FM) and save each non-empty slice via MemoryBankService.
        // The user then sees them appear in the bank dropdown and can Load any
        // one to replace the current memories with that theme.
        //
        // Entries are tagged to exactly one theme — label-based for the data
        // modes (FT8/FT4), mode-based for the rest. Empty themes are skipped.

        public class CreateThemedBanksRequest
        {
            public bool Overwrite { get; set; } = false;
        }

        [HttpPost("starter-bank/create-themed-banks")]
        public async Task<IActionResult> CreateThemedStarterBanks([FromBody] CreateThemedBanksRequest? request)
        {
            var overwrite = request?.Overwrite ?? false;

            StarterBankFile? bank;
            try
            {
                bank = await LoadStarterBankFromDiskAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read starter bank file for themed split");
                return StatusCode(500, new { error = $"Failed to read starter bank: {ex.Message}" });
            }
            if (bank == null || bank.Entries.Count == 0)
                return NotFound(new { error = "Starter bank file not found or empty for the current region." });

            // Partition each entry into at most one themed bucket. Order
            // matters — FT8/FT4 win over generic SSB even though their CAT
            // mode is DATA-U (USB-side data). RTTY beats CW. FM is last.
            var buckets = new Dictionary<string, List<AppMemory>>
            {
                ["FT8"]  = new(),
                ["FT4"]  = new(),
                ["RTTY"] = new(),
                ["CW"]   = new(),
                ["SSB"]  = new(),
                ["FM"]   = new(),
            };
            foreach (var src in bank.Entries)
            {
                // Fresh AppMemory per bucket so the bank store doesn't share
                // references with each other or with MemoryService.
                var e = new AppMemory
                {
                    Label             = src.Label,
                    FrequencyHz       = src.FrequencyHz,
                    Mode              = src.Mode,
                    ClarifierOffsetHz = src.ClarifierOffsetHz,
                    RxClarOn          = src.RxClarOn,
                    TxClarOn          = src.TxClarOn,
                    Antenna           = src.Antenna,
                    IfWidthCode       = src.IfWidthCode,
                    IfShiftHz         = src.IfShiftHz,
                    RoofingCode       = src.RoofingCode,
                    NbOn              = src.NbOn,
                    NbLevel           = src.NbLevel,
                    NrLevel           = src.NrLevel,
                    AgcMode           = src.AgcMode,
                    PowerWatts        = src.PowerWatts,
                    Notes             = src.Notes,
                    ToneTxTenths      = src.ToneTxTenths,
                    ToneRxTenths      = src.ToneRxTenths,
                    RepeaterShift     = src.RepeaterShift,
                    RepeaterOffsetHz  = src.RepeaterOffsetHz,
                };

                var label = (e.Label ?? "").ToUpperInvariant();
                var mode  = (e.Mode  ?? "").ToUpperInvariant();
                if (label.Contains("FT8"))            buckets["FT8"].Add(e);
                else if (label.Contains("FT4"))       buckets["FT4"].Add(e);
                else if (mode.StartsWith("RTTY"))     buckets["RTTY"].Add(e);
                else if (mode.StartsWith("CW"))       buckets["CW"].Add(e);
                else if (mode == "FM")                buckets["FM"].Add(e);
                else if (mode == "USB" || mode == "LSB") buckets["SSB"].Add(e);
                // Anything else (e.g. AM beacons) is intentionally dropped —
                // the themes above cover the everyday operating modes.
            }

            var created = new List<string>();
            var skipped = new List<string>();
            var emptyThemes = new List<string>();
            foreach (var (name, entries) in buckets)
            {
                if (entries.Count == 0) { emptyThemes.Add(name); continue; }
                var wasCreated = await _bankService.CreateBankWithEntriesAsync(name, entries, overwrite);
                if (wasCreated) created.Add(name); else skipped.Add(name);
            }

            return Ok(new
            {
                created,
                skipped,
                emptyThemes,
                totalEntries = bank.Entries.Count,
                regionDescription = bank.Description
            });
        }

        private async Task<StarterBankFile?> LoadStarterBankFromDiskAsync()
        {
            var settings = await _settingsService.GetSettingsAsync();
            // Normalise legacy region names. Pages/Index.cshtml.cs does similar mapping.
            var region = settings.BandPlan switch
            {
                "UK"  => "Region1",
                "USA" => "Region2",
                var v => v
            };
            var filename = region switch
            {
                "Region1" => "starter-bank-region1.json",
                "Region2" => "starter-bank-region2.json",
                "Region3" => "starter-bank-region3.json",
                "Japan"   => "starter-bank-japan.json",
                _          => "starter-bank-region1.json"
            };
            var path = Path.Combine(_env.WebRootPath, "data", filename);
            if (!System.IO.File.Exists(path)) return null;
            var json = await System.IO.File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<StarterBankFile>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // ── ADIF memory import ─────────────────────────────────────────────
        //
        // Read an ADIF file and turn each unique (frequency, mode) pair into
        // a IWC memory. Many operators already have their favourite
        // frequencies in Log4OM or another logger — this saves them retyping.
        //
        // Strategy:
        //  - Parse all QSO records
        //  - Bucket by (frequency-in-Hz, iwc-mode-string) so duplicates from
        //    multiple QSOs on the same frequency collapse into one memory
        //  - Skip entries whose label already exists in the current memory
        //    list (collision-safe; users can re-import without doubling up)
        //  - Default label: "<freq-MHz> <mode>" (e.g. "14.074 DATA-U")
        //
        // No advanced fields are imported — the ADIF format doesn't carry
        // them. AGC / NB / NR etc. stay null so memory recall leaves the
        // radio's current values alone.

        [HttpPost("import-adif")]
        public async Task<IActionResult> ImportAdif(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No file uploaded." });

            string content;
            try
            {
                using var sr = new StreamReader(file.OpenReadStream());
                content = await sr.ReadToEndAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = $"Could not read uploaded file: {ex.Message}" });
            }

            var records = AdifParser.Parse(content);
            if (records.Count == 0)
                return BadRequest(new { error = "No ADIF records found in the file." });

            // Deduplicate by (Hz, iwc-mode) so the same frequency appearing in
            // hundreds of QSOs only produces one new memory.
            var seen = new HashSet<(long, string)>();
            var newMemories = new List<AppMemory>();
            int skippedNoFreq = 0;
            foreach (var r in records)
            {
                var hz = AdifParser.FreqMHzToHz(r.Frequency);
                if (!hz.HasValue) { skippedNoFreq++; continue; }
                var mode = AdifParser.AdifModeToRadioMode(r.Mode);
                if (!seen.Add((hz.Value, mode))) continue;
                newMemories.Add(new AppMemory
                {
                    FrequencyHz = hz.Value,
                    Mode        = mode,
                    Label       = $"{(hz.Value / 1e6).ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} {mode}"
                });
            }

            // Skip any whose label collides with an existing memory — keeps
            // repeat imports idempotent. Comparison is case-insensitive and
            // ignores leading/trailing whitespace.
            var existingLabels = new HashSet<string>(
                _memoryService.GetAll().Select(m => (m.Label ?? "").Trim()),
                StringComparer.OrdinalIgnoreCase);
            var toAdd = newMemories.Where(m => !existingLabels.Contains(m.Label.Trim())).ToList();

            if (toAdd.Count == 0)
            {
                return Ok(new
                {
                    parsed     = records.Count,
                    unique     = newMemories.Count,
                    added      = 0,
                    skippedNoFreq,
                    skippedDuplicateLabel = newMemories.Count,
                    message = $"Read {records.Count} record(s); all {newMemories.Count} unique frequency/mode pairs already exist as memories."
                });
            }

            try
            {
                await _memoryService.MergeAsync(toAdd);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to merge ADIF memories");
                return StatusCode(500, new { error = $"Could not save imported memories: {ex.Message}" });
            }

            return Ok(new
            {
                parsed     = records.Count,
                unique     = newMemories.Count,
                added      = toAdd.Count,
                skippedNoFreq,
                skippedDuplicateLabel = newMemories.Count - toAdd.Count,
                message = $"Imported {toAdd.Count} new memor{(toAdd.Count == 1 ? "y" : "ies")} from {records.Count} ADIF record(s)."
            });
        }
    }
}
