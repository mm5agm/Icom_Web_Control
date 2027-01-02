using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;
using Icom_Web_Control.Hubs;
using Icom_Web_Control.Models;

namespace Icom_Web_Control.Services
{
    /// <summary>
    /// Phase 1 stand-in for the real radio link. It implements the semantic
    /// <see cref="IRadioController"/> seam with canned values (no serial port,
    /// no CI-V) and, as a hosted service, gently animates a few
    /// <see cref="RadioStateService"/> properties so the LIFTed SignalR →
    /// calibration → gauge pipeline can be exercised end-to-end with fake data.
    ///
    /// It exists only to prove the plumbing survived the clone-and-carve. Phase 2
    /// replaces it with CivRadioController talking real CI-V to the IC-7300 MkII.
    /// See docs/design/iwc-clone-split-plan.md.
    ///
    /// Deliberately does NOT set RadioStateService.IsInitialized, so its canned
    /// values are broadcast to the UI but never persisted over the user's real
    /// radio_state.json.
    /// </summary>
    public class StubRadioController : BackgroundService, IRadioController
    {
        private readonly RadioStateService _state;
        private readonly IHubContext<RadioHub> _hubContext;
        private readonly ILogger<StubRadioController> _logger;

        // Canned starting point: a plausible dual-VFO HF setup.
        private long _freqA = 14_074_000; // 20 m FT8
        private long _freqB = 7_100_000;  // 40 m
        private string _modeA = "USB";
        private string _modeB = "LSB";
        private bool _transmit;
        private readonly RadioWebControl.Core.Services.TxSafety.ConnectedRadios? _connected;

        public string? TransmitRefusal => _connected?.Refusal();
        public string? VoxRefusal => TransmitRefusal;

        public StubRadioController(
            RadioStateService state,
            IHubContext<RadioHub> hubContext,
            ILogger<StubRadioController> logger,
            RadioWebControl.Core.Services.TxSafety.ConnectedRadios? connected = null)
        {
            _connected = connected;
            _state = state;
            _hubContext = hubContext;
            _logger = logger;
        }

        // -- IRadioController (canned) -----------------------------------------

        public bool IsConnected { get; private set; }
        public string? ModelId { get; private set; }

        public Task<bool> ConnectAsync(CancellationToken cancellationToken = default)
        {
            IsConnected = true;
            ModelId = StubModel ?? "STUB";
            if (StubModel != null) _state.RadioModel = StubModel;
            _state.IsConnected = true;
            _state.RadioPowerOn = true;
            return Task.FromResult(true);
        }

        public Task DisconnectAsync()
        {
            IsConnected = false;
            _state.IsConnected = false;
            _state.RadioPowerOn = false;
            return Task.CompletedTask;
        }

        public Task<long> GetFrequencyHzAsync(RadioVfo vfo, CancellationToken cancellationToken = default)
            => Task.FromResult(vfo == RadioVfo.A ? _freqA : _freqB);

        // IWC_STUB_REFUSE_FREQ=1: refuse every frequency, as a radio on a memory
        // channel may, for testing what the pages say.
        public Task<bool> SetFrequencyHzAsync(RadioVfo vfo, long frequencyHz, CancellationToken cancellationToken = default)
        {
            if (Environment.GetEnvironmentVariable("IWC_STUB_REFUSE_FREQ") == "1") return Task.FromResult(false);
            if (vfo == RadioVfo.A) { _freqA = frequencyHz; _state.FrequencyA = frequencyHz; }
            else                   { _freqB = frequencyHz; _state.FrequencyB = frequencyHz; }
            return Task.FromResult(true);
        }

        public Task<string> GetModeAsync(RadioVfo vfo, CancellationToken cancellationToken = default)
            => Task.FromResult(vfo == RadioVfo.A ? _modeA : _modeB);

        public Task SetModeAsync(RadioVfo vfo, string mode, CancellationToken cancellationToken = default)
        {
            if (vfo == RadioVfo.A) { _modeA = mode; _state.ModeA = mode; }
            else                   { _modeB = mode; _state.ModeB = mode; }
            return Task.CompletedTask;
        }

        public Task<int> ReadSMeterAsync(RadioVfo vfo, CancellationToken cancellationToken = default)
            => Task.FromResult(vfo == RadioVfo.A ? (_state.SMeterA ?? 0) : (_state.SMeterB ?? 0));

        // Open while the drifting S-meter is over the squelch setting.
        public Task<bool?> ReadSquelchOpenAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<bool?>((_state.SMeterA ?? 0) >= _squelch);

        public Task<bool> GetTransmitAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_transmit);

        public Task SetTransmitAsync(bool transmit, CancellationToken cancellationToken = default)
        {
            if (!transmit && Environment.GetEnvironmentVariable("IWC_STUB_TX") == "held") return Task.CompletedTask;
            // As the real radio's frame guard.
            if (transmit && TransmitRefusal != null) return Task.CompletedTask;
            _transmit = transmit;
            _state.IsTransmitting = transmit;
            return Task.CompletedTask;
        }

        // -- Antenna tuner (CI-V 1C 01, canned) --------------------------------

        private int _tuner; // 0=OFF, 1=ON, 2=TUNING

        public Task<int> GetTunerAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_tuner);

        public Task SetTunerAsync(int state, CancellationToken cancellationToken = default)
        {
            if (state < 0 || state > 2) return Task.CompletedTask;
            _tuner = state;
            _state.AtuEnabled = state != 0;
            _state.AtuTuning = state == 2;
            return Task.CompletedTask;
        }

        // -- RF output power set (CI-V 14 0A, canned) --------------------------

        private int _rfPowerPercent = 100; // stub starts at full power

        public Task<int> GetRfPowerPercentAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_rfPowerPercent);

        public Task SetRfPowerPercentAsync(int percent, CancellationToken cancellationToken = default)
        {
            _rfPowerPercent = Math.Clamp(percent, 0, 100);
            _state.Power = _rfPowerPercent;
            return Task.CompletedTask;
        }

        // -- VFO / split (Phase 3 block 5, canned) -----------------------------

        private bool _split;

        public Task<bool> SelectVfoAsync(RadioVfo vfo, CancellationToken cancellationToken = default)
        {
            _state.ActiveVfo = vfo == RadioVfo.B ? 1 : 0;
            return Task.FromResult(true);
        }

        public Task ExchangeVfosAsync(CancellationToken cancellationToken = default)
        {
            (_freqA, _freqB) = (_freqB, _freqA);
            (_modeA, _modeB) = (_modeB, _modeA);
            _state.FrequencyA = _freqA; _state.FrequencyB = _freqB;
            _state.ModeA = _modeA; _state.ModeB = _modeB;
            return Task.CompletedTask;
        }

        public Task<bool> EqualizeVfosAsync(CancellationToken cancellationToken = default)
        {
            if (_state.ActiveVfo == 1) { _freqA = _freqB; _modeA = _modeB; }
            else                       { _freqB = _freqA; _modeB = _modeA; }
            _state.FrequencyA = _freqA; _state.FrequencyB = _freqB;
            _state.ModeA = _modeA; _state.ModeB = _modeB;
            return Task.FromResult(true);
        }

        public Task<bool> GetSplitAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_split);

        public Task SetSplitAsync(bool on, CancellationToken cancellationToken = default)
        {
            _split = on;
            _state.SplitMode = on ? 1 : 0;
            return Task.CompletedTask;
        }

        public Task<bool> SetDuplexAsync(int signedOffsetHz, CancellationToken cancellationToken = default)
            => Task.FromResult(Icom_Web_Control.Services.Civ.RadioProfile.OrDefault(ModelId).HasDuplex);

        // -- AF (volume) level (CI-V 14 01, canned) ----------------------------

        private int _afGain = 128; // mid volume

        public Task<int> GetAfGainAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_afGain);

        public Task SetAfGainAsync(int value, CancellationToken cancellationToken = default)
        {
            _afGain = Math.Clamp(value, 0, 255);
            _state.AfGainA = _afGain;
            _state.AfGainB = _afGain;
            return Task.CompletedTask;
        }

        // -- RX controls (receiver-wide, canned) -------------------------------

        private int _rfGain = 255, _squelch = 0, _nrLevel = 128, _nbLevel = 128, _notchPos = 128;
        private int _preamp = 0, _agc = 2, _manualNotchWidth = 1, _ifShape = 0; // 2 = MID; width 1 = MID; shape 0 = SHARP
        private bool _nb, _nr, _autoNotch, _manualNotch, _att;

        public Task<int> GetRfGainAsync(CancellationToken ct = default) => Task.FromResult(_rfGain);
        public Task SetRfGainAsync(int value, CancellationToken ct = default) { _rfGain = Math.Clamp(value, 0, 255); _state.RfGainA = _rfGain; _state.RfGainB = _rfGain; return Task.CompletedTask; }
        public Task<int> GetSquelchAsync(CancellationToken ct = default) => Task.FromResult(_squelch);
        public Task SetSquelchAsync(int value, CancellationToken ct = default) { _squelch = Math.Clamp(value, 0, 255); _state.SquelchA = _squelch; _state.SquelchB = _squelch; return Task.CompletedTask; }
        public Task<int> GetNrLevelAsync(CancellationToken ct = default) => Task.FromResult(_nrLevel);
        public Task SetNrLevelAsync(int value, CancellationToken ct = default) { _nrLevel = Math.Clamp(value, 0, 255); _state.NrLevelA = _nrLevel; _state.NrLevelB = _nrLevel; return Task.CompletedTask; }
        public Task<int> GetNbLevelAsync(CancellationToken ct = default) => Task.FromResult(_nbLevel);
        public Task SetNbLevelAsync(int value, CancellationToken ct = default) { _nbLevel = Math.Clamp(value, 0, 255); _state.NbLevelA = _nbLevel; _state.NbLevelB = _nbLevel; return Task.CompletedTask; }
        public Task<int> GetNotchPositionAsync(CancellationToken ct = default) => Task.FromResult(_notchPos);
        public Task SetNotchPositionAsync(int value, CancellationToken ct = default) { _notchPos = Math.Clamp(value, 0, 255); _state.ManualNotchFreqA = _notchPos; _state.ManualNotchFreqB = _notchPos; return Task.CompletedTask; }

        public Task<int> GetPreampAsync(CancellationToken ct = default) => Task.FromResult(_preamp);
        public Task SetPreampAsync(int value, CancellationToken ct = default) { _preamp = Math.Clamp(value, 0, 2); _state.IpoA = _preamp.ToString(); _state.IpoB = _state.IpoA; return Task.CompletedTask; }
        public Task<int> GetAgcAsync(CancellationToken ct = default) => Task.FromResult(_agc);
        public Task SetAgcAsync(int value, CancellationToken ct = default) { _agc = Math.Clamp(value, 1, 3); _state.AgcA = _agc.ToString(); _state.AgcB = _state.AgcA; return Task.CompletedTask; }

        public Task<bool> GetNoiseBlankerAsync(CancellationToken ct = default) => Task.FromResult(_nb);
        public Task SetNoiseBlankerAsync(bool on, CancellationToken ct = default) { _nb = on; _state.NbA = on ? "1" : "0"; _state.NbB = _state.NbA; return Task.CompletedTask; }
        public Task<bool> GetNoiseReductionAsync(CancellationToken ct = default) => Task.FromResult(_nr);
        public Task SetNoiseReductionAsync(bool on, CancellationToken ct = default) { _nr = on; _state.NrA = on ? "1" : "0"; _state.NrB = _state.NrA; return Task.CompletedTask; }
        public Task<bool> GetAutoNotchAsync(CancellationToken ct = default) => Task.FromResult(_autoNotch);
        public Task SetAutoNotchAsync(bool on, CancellationToken ct = default) { _autoNotch = on; _state.AutoNotchA = on ? "1" : "0"; _state.AutoNotchB = _state.AutoNotchA; return Task.CompletedTask; }
        public Task<bool> GetManualNotchAsync(CancellationToken ct = default) => Task.FromResult(_manualNotch);
        public Task SetManualNotchAsync(bool on, CancellationToken ct = default) { _manualNotch = on; _state.ManualNotchA = on ? "1" : "0"; _state.ManualNotchB = _state.ManualNotchA; return Task.CompletedTask; }
        public Task<int> GetManualNotchWidthAsync(CancellationToken ct = default) => Task.FromResult(_manualNotchWidth);
        public Task SetManualNotchWidthAsync(int value, CancellationToken ct = default) { _manualNotchWidth = Math.Clamp(value, 0, 2); _state.ManualNotchWidthA = _manualNotchWidth.ToString(); _state.ManualNotchWidthB = _state.ManualNotchWidthA; return Task.CompletedTask; }
        public Task<int> GetIfFilterShapeAsync(CancellationToken ct = default) => Task.FromResult(_ifShape);
        public Task SetIfFilterShapeAsync(int value, CancellationToken ct = default) { _ifShape = Math.Clamp(value, 0, 1); _state.IfShapeA = _ifShape.ToString(); _state.IfShapeB = _state.IfShapeA; return Task.CompletedTask; }

        private int _ifWidthHz = 2400, _selectedFilter = 1;   // canned SSB-ish defaults
        public Task<int> GetIfFilterWidthHzAsync(RadioVfo vfo, CancellationToken ct = default) => Task.FromResult(_ifWidthHz);
        public Task SetIfFilterWidthHzAsync(RadioVfo vfo, int hz, CancellationToken ct = default)
        {
            _ifWidthHz = Math.Clamp(hz, 50, 10000);
            if (vfo == RadioVfo.A) _state.IfWidthA = _ifWidthHz.ToString(); else _state.IfWidthB = _ifWidthHz.ToString();
            return Task.CompletedTask;
        }
        // Even 100 Hz steps stand in for the radio's uneven ladder — enough for the
        // UI and the voice read-back to be developable without hardware. The ends
        // are modelled properly, because "already at the limit" is a spoken
        // response and it should be exercisable without a radio.
        public Task<IfFilterWidthStep> NudgeIfFilterWidthAsync(RadioVfo vfo, int steps, CancellationToken ct = default)
        {
            var next = Math.Clamp(_ifWidthHz + steps * 100, 50, 10000);
            if (next == _ifWidthHz) return Task.FromResult(new IfFilterWidthStep(_ifWidthHz, AtLimit: true));

            _ifWidthHz = next;
            if (vfo == RadioVfo.A) _state.IfWidthA = _ifWidthHz.ToString(); else _state.IfWidthB = _ifWidthHz.ToString();
            return Task.FromResult(new IfFilterWidthStep(_ifWidthHz, AtLimit: false));
        }

        public Task<int> GetSelectedFilterAsync(RadioVfo vfo, CancellationToken ct = default) => Task.FromResult(_selectedFilter);
        public Task SetSelectedFilterAsync(RadioVfo vfo, int fil, CancellationToken ct = default)
        {
            _selectedFilter = Math.Clamp(fil, 1, 3);
            if (vfo == RadioVfo.A) _state.SelectedFilterA = _selectedFilter.ToString(); else _state.SelectedFilterB = _selectedFilter.ToString();
            return Task.CompletedTask;
        }

        public Task<bool> GetAttenuatorAsync(CancellationToken ct = default) => Task.FromResult(_att);
        public Task SetAttenuatorAsync(bool on, CancellationToken ct = default) { _att = on; _state.AttA = on ? "20" : "00"; _state.AttB = _state.AttA; return Task.CompletedTask; }

        // -- RX Tone Control HPF/LPF (CI-V 1A 05, canned) ----------------------

        private int _rxHpfHz = 100;   // 0 = Through
        private int _rxLpfHz = 2400;  // 0 = Through
        public Task<(int hpfHz, int lpfHz)> GetRxFilterAsync(RadioVfo vfo, CancellationToken ct = default)
            => Task.FromResult((_rxHpfHz, _rxLpfHz));
        public Task SetRxFilterAsync(RadioVfo vfo, int hpfHz, int lpfHz, CancellationToken ct = default)
        {
            _rxHpfHz = hpfHz <= 0 ? 0 : Math.Clamp(hpfHz, 100, 2000);
            _rxLpfHz = lpfHz <= 0 ? 0 : Math.Clamp(lpfHz, 500, 2400);
            return Task.CompletedTask;
        }

        // -- RX Tone Control Bass/Treble (CI-V 1A 05, canned) ------------------
        // Always "available" here; the real controller reports false in the modes
        // that have no shelves, and the UI's greying path is exercised by running
        // against the radio.

        private int _rxBass;     // −5…+5, 0 = flat
        private int _rxTreble;
        // The radio's RTTY menu defaults, so the tuner's "From radio" button
        // does something visible with no hardware attached.
        public Task<RttyToneSettings?> GetRttyToneSettingsAsync(CancellationToken ct = default)
            => Task.FromResult<RttyToneSettings?>(new RttyToneSettings(2125, 170));

        // Refuses the same two shifts the real radio has no rung for, so the
        // dialog's "the radio has no 450 Hz shift" path is developable with no
        // hardware on the bench.
        public Task<RttyToneWrite> SetRttyToneSettingsAsync(int markHz, int shiftHz, CancellationToken ct = default)
            => Task.FromResult(new RttyToneWrite(
                markHz  is 1275 or 1615 or 2125 ? markHz  : null,
                shiftHz is 170  or 200  or 425  ? shiftHz : null));

        public Task<(bool available, int bass, int treble)> GetRxToneAsync(RadioVfo vfo, CancellationToken ct = default)
            => Task.FromResult((true, _rxBass, _rxTreble));
        public Task SetRxToneAsync(RadioVfo vfo, int bass, int treble, CancellationToken ct = default)
        {
            _rxBass = Math.Clamp(bass, -5, 5);
            _rxTreble = Math.Clamp(treble, -5, 5);
            return Task.CompletedTask;
        }

        // -- CW keyer (CI-V 17 / 14 0C / 14 09 / 14 0F / 16 47, canned) --------

        private int _cwSpeedWpm = 20;
        private int _cwPitchHz = 600;
        private double _cwDelayDots = 3.0;
        private int _cwBreakIn = 0; // 0=OFF, 1=SEMI, 2=FULL
        public Task<string> SendCwMessageAsync(string message, CancellationToken ct = default)
            => Task.FromResult(message ?? "");
        public Task StopCwAsync(CancellationToken ct = default) => Task.CompletedTask;
        public Task<int> GetCwSpeedWpmAsync(CancellationToken ct = default) => Task.FromResult(_cwSpeedWpm);
        public Task SetCwSpeedWpmAsync(int wpm, CancellationToken ct = default) { _cwSpeedWpm = Math.Clamp(wpm, 6, 48); _state.CwSpeed = _cwSpeedWpm; return Task.CompletedTask; }
        public Task<int> GetCwPitchHzAsync(CancellationToken ct = default) => Task.FromResult(_cwPitchHz);
        public Task SetCwPitchHzAsync(int hz, CancellationToken ct = default) { _cwPitchHz = Math.Clamp(hz, 300, 900); return Task.CompletedTask; }
        public Task<double> GetCwBreakInDelayDotsAsync(CancellationToken ct = default) => Task.FromResult(_cwDelayDots);
        // 1A 05 menu items the stub keeps: the Dot/Dash Ratio items (1:1:3.0), and for
        // the Radio setup check each radio's DATA OFF MOD and DATA MOD at their factory
        // settings (MIC,USB and USB) and the IC-7300MK2's Network Control (OFF).
        // Anything else reads as no reply, as before.
        private readonly System.Collections.Concurrent.ConcurrentDictionary<int, byte[]> _menu = new(
            new (int Item, byte Value)[]
            {
                (221, 0x30), (161, 0x30), (224, 0x30),
                (84, 0x03), (85, 0x01), (108, 0x00),   // IC-7300MK2
                (66, 0x04), (67, 0x03),                // IC-7300
                (115, 0x04), (116, 0x03),              // IC-9700
            }.ToDictionary(i => i.Item, i => new[] { i.Value }));
        public Task<byte[]?> ReadMenuItemAsync(int number, CancellationToken cancellationToken = default)
            => Task.FromResult(_menu.TryGetValue(number, out var v) ? (byte[]?)v.ToArray() : null);
        public Task<bool?> WriteMenuItemAsync(int number, byte[] data, CancellationToken cancellationToken = default)
        {
            if (data.Length == 0 || !_menu.ContainsKey(number)) return Task.FromResult<bool?>(null);
            _menu[number] = data.ToArray();
            return Task.FromResult<bool?>(true);
        }
        public Task SetCwBreakInDelayDotsAsync(double dots, CancellationToken ct = default) { _cwDelayDots = Math.Clamp(dots, 2.0, 13.0); return Task.CompletedTask; }
        public Task<int> GetCwBreakInAsync(CancellationToken ct = default) => Task.FromResult(_cwBreakIn);
        public Task SetCwBreakInAsync(int mode, CancellationToken ct = default) { _cwBreakIn = Math.Clamp(mode, 0, 2); _state.CwBreakIn = _cwBreakIn.ToString(); return Task.CompletedTask; }

        // -- TX audio chain, VOX and APF (canned) ------------------------------
        // Percentages here, matching the seam — the 0–255 scaling lives in
        // CivRadioController, so the stub has nothing to convert.

        private int _micGain = 50, _compLevel = 50, _monitorLevel = 30;
        private int _voxGain = 50, _antiVox = 50, _voxDelayMs = 300;
        private bool _speechComp, _monitor, _vox;
        private int _apf; // 0=OFF, 1=WIDE, 2=MID, 3=NAR

        public Task<int> GetMicGainPercentAsync(CancellationToken ct = default) => Task.FromResult(_micGain);
        public Task SetMicGainPercentAsync(int percent, CancellationToken ct = default) { _micGain = Math.Clamp(percent, 0, 100); _state.MicGain = _micGain; return Task.CompletedTask; }

        public Task<bool> GetSpeechCompressorAsync(CancellationToken ct = default) => Task.FromResult(_speechComp);
        public Task SetSpeechCompressorAsync(bool on, CancellationToken ct = default) { _speechComp = on; _state.ProcEnabled = on; return Task.CompletedTask; }
        public Task<int> GetCompressorLevelPercentAsync(CancellationToken ct = default) => Task.FromResult(_compLevel);
        public Task SetCompressorLevelPercentAsync(int percent, CancellationToken ct = default) { _compLevel = Math.Clamp(percent, 0, 100); _state.ProcLevel = _compLevel; return Task.CompletedTask; }

        public Task<bool> GetMonitorAsync(CancellationToken ct = default) => Task.FromResult(_monitor);
        public Task SetMonitorAsync(bool on, CancellationToken ct = default) { _monitor = on; _state.MonitorOn = on; return Task.CompletedTask; }
        public Task<int> GetMonitorLevelPercentAsync(CancellationToken ct = default) => Task.FromResult(_monitorLevel);
        public Task SetMonitorLevelPercentAsync(int percent, CancellationToken ct = default) { _monitorLevel = Math.Clamp(percent, 0, 100); _state.MonitorLevelA = _monitorLevel; _state.MonitorLevelB = _monitorLevel; return Task.CompletedTask; }

        public Task<bool> GetVoxAsync(CancellationToken ct = default) => Task.FromResult(_vox);
        public Task SetVoxAsync(bool on, CancellationToken ct = default) { _vox = on; _state.VoxOn = on; return Task.CompletedTask; }
        public Task<int> GetVoxGainPercentAsync(CancellationToken ct = default) => Task.FromResult(_voxGain);
        public Task SetVoxGainPercentAsync(int percent, CancellationToken ct = default) { _voxGain = Math.Clamp(percent, 0, 100); _state.VoxGain = _voxGain; return Task.CompletedTask; }
        public Task<int> GetAntiVoxPercentAsync(CancellationToken ct = default) => Task.FromResult(_antiVox);
        public Task SetAntiVoxPercentAsync(int percent, CancellationToken ct = default) { _antiVox = Math.Clamp(percent, 0, 100); _state.AntiVoxGain = _antiVox; return Task.CompletedTask; }
        public Task<int> GetVoxDelayMsAsync(CancellationToken ct = default) => Task.FromResult(_voxDelayMs);
        public Task SetVoxDelayMsAsync(int ms, CancellationToken ct = default) { _voxDelayMs = Math.Clamp((int)Math.Round(ms / 100.0), 0, 20) * 100; _state.VoxDelay = _voxDelayMs; return Task.CompletedTask; }

        public Task<int> GetApfAsync(CancellationToken ct = default) => Task.FromResult(_apf);
        public Task SetApfAsync(int setting, CancellationToken ct = default)
        {
            if (setting is < 0 or > 3) return Task.CompletedTask;
            _apf = setting;
            // One APF, one receiver: both VFO panels show the same setting.
            _state.ApfWidthA = _apf;
            _state.ApfWidthB = _apf;
            _state.ApfOnA = _apf != 0;
            _state.ApfOnB = _apf != 0;
            return Task.CompletedTask;
        }

        // -- RIT / ΔTX (CI-V 21, canned) ---------------------------------------

        private int _ritHz;
        private bool _ritOn, _deltaTxOn;

        public Task<int> GetRitOffsetHzAsync(CancellationToken ct = default) => Task.FromResult(_ritHz);
        public Task SetRitOffsetHzAsync(int hz, CancellationToken ct = default)
        {
            _ritHz = (int)Math.Round(Math.Clamp(hz, -9990, 9990) / 10.0) * 10;
            _state.ClarifierOffsetA = _ritHz;
            _state.ClarifierOffsetB = _ritHz;
            return Task.CompletedTask;
        }
        public Task<bool> GetRitEnabledAsync(CancellationToken ct = default) => Task.FromResult(_ritOn);
        public Task SetRitEnabledAsync(bool on, CancellationToken ct = default) { _ritOn = on; _state.RxClarOn = on; return Task.CompletedTask; }
        public Task<bool> GetDeltaTxEnabledAsync(CancellationToken ct = default) => Task.FromResult(_deltaTxOn);
        public Task SetDeltaTxEnabledAsync(bool on, CancellationToken ct = default) { _deltaTxOn = on; _state.TxClarOn = on; return Task.CompletedTask; }

        // -- FM repeater tone (CI-V 16 42 / 16 43 / 1B, canned) ----------------

        private bool _repeaterTone, _toneSquelch;
        private int _toneTenths = 885;   // 88.5 Hz, the commonest CTCSS tone
        private int _tsqlTenths = 885;
        private int _fmSplitOffsetHz = -600_000;

        public Task<bool> GetRepeaterToneAsync(CancellationToken ct = default) => Task.FromResult(_repeaterTone);
        public Task SetRepeaterToneAsync(bool on, CancellationToken ct = default) { _repeaterTone = on; return Task.CompletedTask; }
        public Task<bool> GetToneSquelchAsync(CancellationToken ct = default) => Task.FromResult(_toneSquelch);
        public Task SetToneSquelchAsync(bool on, CancellationToken ct = default) { _toneSquelch = on; return Task.CompletedTask; }
        public Task<int> GetRepeaterToneTenthsHzAsync(CancellationToken ct = default) => Task.FromResult(_toneTenths);
        public Task SetRepeaterToneTenthsHzAsync(int tenthsHz, CancellationToken ct = default) { _toneTenths = Math.Clamp(tenthsHz, 0, 9999); return Task.CompletedTask; }
        public Task<int> GetToneSquelchTenthsHzAsync(CancellationToken ct = default) => Task.FromResult(_tsqlTenths);
        public Task SetToneSquelchTenthsHzAsync(int tenthsHz, CancellationToken ct = default) { _tsqlTenths = Math.Clamp(tenthsHz, 0, 9999); return Task.CompletedTask; }
        public Task<int> GetFmSplitOffsetHzAsync(CancellationToken ct = default) => Task.FromResult(_fmSplitOffsetHz);
        public Task SetFmSplitOffsetHzAsync(int hz, CancellationToken ct = default)
        {
            _fmSplitOffsetHz = (int)Math.Round(Math.Clamp(hz, -9_999_000, 9_999_000) / 1000.0) * 1000;
            _state.FmOffsetHz = Math.Abs(_fmSplitOffsetHz);
            return Task.CompletedTask;
        }

        // -- Twin PBT (CI-V 14 07 / 14 08, canned) -----------------------------

        private int _pbtInner = 128; // 128 = passband centre / no shift
        private int _pbtOuter = 128;

        public Task<int> GetPbtInnerAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_pbtInner);

        public Task SetPbtInnerAsync(int value, CancellationToken cancellationToken = default)
        {
            _pbtInner = Math.Clamp(value, 0, 255);
            return Task.CompletedTask;
        }

        public Task<int> GetPbtOuterAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_pbtOuter);

        public Task SetPbtOuterAsync(int value, CancellationToken cancellationToken = default)
        {
            _pbtOuter = Math.Clamp(value, 0, 255);
            return Task.CompletedTask;
        }

        // -- Spectrum scope span (CI-V 27 15, canned) --------------------------

        private int _scopeSpanHz = 25000;

        public Task SetScopeSpanAsync(int spanHz, CancellationToken cancellationToken = default)
        {
            _scopeSpanHz = spanHz;
            return Task.CompletedTask;
        }

        // Sweep speed (CI-V 27 1A, canned). The emitted frames keep their own rate.
        private int _scopeSpeed;
        public bool HasScopeSpeed => true;
        public Task<int> GetScopeSpeedAsync(CancellationToken cancellationToken = default) => Task.FromResult(_scopeSpeed);
        public Task<bool> SetScopeSpeedAsync(int speed, CancellationToken cancellationToken = default)
        {
            _scopeSpeed = speed;
            return Task.FromResult(true);
        }

        // Scope mode (CI-V 27 14, canned). The emitted frames report the
        // requested mode, so the panel's Centre/Fixed button and badge can be
        // exercised without a radio.
        //
        // Fixed mode is modelled properly rather than faked, because the whole
        // point of Fixed is that the window does NOT move with the VFO: the
        // centre is latched when Fixed is selected and stays put while the
        // operator tunes. That is what makes the frontend's Hz→x geometry
        // testable on the stub — in Centre mode centreHz == the VFO and a panel
        // that wrongly assumes it looks perfectly correct.
        private bool _scopeCenter = true;
        private volatile bool _scopeEnabled = true;
        private long _fixedCentreA;
        private long _fixedCentreB;

        public Task SetScopeModeAsync(bool center, CancellationToken cancellationToken = default)
        {
            // Latch on the transition into Fixed so repeated "set Fixed" calls
            // (EnableScopeAsync asserts the mode on every scope-on) don't drag
            // the window back onto the VFO.
            if (_scopeCenter && !center)
            {
                _fixedCentreA = _freqA;
                _fixedCentreB = _freqB;
            }
            _scopeCenter = center;
            return Task.CompletedTask;
        }

        public Task SetScopeEnabledAsync(bool enabled, CancellationToken cancellationToken = default)
        {
            _scopeEnabled = enabled;
            return Task.CompletedTask;
        }

        // Watch-panel crop span (Phase 5 "ZoomIn" mode) — display-only; the stub
        // has no real crop path, so just remember the value.
        private int _watchCropHalfHz;

        public Task SetWatchCropSpanAsync(int halfHz, CancellationToken cancellationToken = default)
        {
            _watchCropHalfHz = System.Math.Max(0, halfHz);
            return Task.CompletedTask;
        }

        // -- Power on/off (Phase 3 block 7, canned) ----------------------------

        public async Task<string?> SetPowerAsync(bool on, CancellationToken cancellationToken = default)
        {
            // As a real radio: off, it stops answering and the link drops.
            if (on) await ConnectAsync(cancellationToken); else await DisconnectAsync();
            return null;
        }

        // -- Radio memory channels (canned; no hardware) -----------------------
        // A tiny fake bank so the Memories import/export flow can be exercised
        // without a radio: channels 1–3 are programmed, the rest report empty.

        public Task<RadioMemoryChannel?> ReadMemoryChannelAsync(int channel, CancellationToken cancellationToken = default)
        {
            RadioMemoryChannel ch = channel switch
            {
                1 => new() { Channel = 1, FrequencyHz = 14_074_000, Mode = "USB", Name = "20m FT8" },
                2 => new() { Channel = 2, FrequencyHz =  7_074_000, Mode = "USB", Name = "40m FT8" },
                3 => new() { Channel = 3, FrequencyHz =  3_573_000, Mode = "USB", Name = "80m FT8" },
                100 => new() { Channel = 100, FrequencyHz = 145_500_000, Mode = "FM", Name = "2m call", ToneTxTenths = 0, ToneRxTenths = 0, DuplexOffsetHz = 0 },   // IC-7100, bank B
                101 => new() { Channel = 101, FrequencyHz = 145_600_000, Mode = "FM", Name = "GB3XX", ToneTxTenths = 885, ToneRxTenths = 0, DuplexOffsetHz = -600_000 },
                _ => new() { Channel = channel, IsEmpty = true },
            };
            return Task.FromResult<RadioMemoryChannel?>(ch);
        }

        public Task<bool> WriteMemoryChannelAsync(RadioMemoryChannel memory, CancellationToken cancellationToken = default)
            => Task.FromResult(true);

        public Task<bool> SetMemoryModeAsync(bool memory, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("[StubRadioController] {Mode} mode accepted (no hardware)", memory ? "Memory" : "VFO");
            return Task.FromResult(true);
        }

        public async Task<bool> SelectMemoryChannelAsync(int channel, CancellationToken cancellationToken = default)
        {
            var ch = await ReadMemoryChannelAsync(channel, cancellationToken);
            if (ch == null) return false;
            if (!ch.IsEmpty)
            {
                if (_state.ActiveVfo == 1) { _freqB = ch.FrequencyHz; _state.FrequencyB = _freqB; }
                else                       { _freqA = ch.FrequencyHz; _state.FrequencyA = _freqA; }
            }
            _logger.LogInformation("[StubRadioController] Memory channel {Channel} accepted (no hardware)", channel);
            return true;
        }

        public Task<bool> SelectMemoryBankAsync(int bank, CancellationToken cancellationToken = default)
            => Task.FromResult(bank >= 1 && bank <= 5);

        public Task<bool> RadioScanAsync(RadioScanAction action, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("[StubRadioController] Scan {Action} accepted (no hardware)", action);
            return Task.FromResult(true);
        }

        public Task<bool> RadioScanCodeAsync(byte sub, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("[StubRadioController] Scan 0E {Sub:X2} accepted (no hardware)", sub);
            return Task.FromResult(true);
        }

        public Task<bool> ClearMemoryChannelAsync(int channel, CancellationToken cancellationToken = default)
            => Task.FromResult(true);

        // -- Raw command escape hatch (voice macros; nothing to send here) ------

        public Task<bool> PlayVoiceMemoryAsync(int channel, CancellationToken cancellationToken = default)
        {
            if (channel < 0 || channel > RadioWebControl.Core.Services.VoiceKeyer.VoiceKeyerCommands.IcomChannels)
                throw new ArgumentOutOfRangeException(nameof(channel));
            _logger.LogInformation("[StubRadioController] Voice memory {Channel} accepted (no hardware)", channel);
            return Task.FromResult(true);
        }

        public Task<bool> SendRawCommandAsync(System.Collections.Generic.IReadOnlyList<byte> commandBody, CancellationToken cancellationToken = default)
        {
            if (commandBody == null || commandBody.Count == 0) return Task.FromResult(false);
            _logger.LogInformation("[StubRadioController] Raw command {Body} accepted (no hardware)",
                Civ.CivMacroCodec.Describe(System.Linq.Enumerable.ToArray(commandBody)));
            return Task.FromResult(true);
        }

        // -- Canned spectrum (Phase 5 dual-panel demo) -------------------------
        //
        // The real CivRadioController reassembles CI-V 27 00 scope frames and
        // broadcasts SpectrumUpdate {sdrId, bins, centreHz, spanHz}. Here we
        // fake the same envelope for BOTH VFOs so the pseudo-dual two-panel UI
        // can be developed/demoed without a radio. bins are dBFS values matching
        // CivScopeAssembler's contract (~-120..0). The frontend gates panel B on
        // the pseudo-dual setting, so emitting B here is harmless when it's off.
        private const int ScopeBinCount = 475;
        private readonly Random _rng = new();
        private readonly float[] _binsA = new float[ScopeBinCount];
        private readonly float[] _binsB = new float[ScopeBinCount];
        private int _scopeFrame;

        // See CivRadioController: a browser that connects mid-stream needs an
        // SdrStatus before its spectrum panel is revealed, and the frame counter
        // runs from app start rather than from connect.
        private int _announceScopeStatus;

        // IWC_STUB_MODEL=IC-7100: the stub answers as that radio, so the pages and
        // API take its limits.
        private static readonly string? StubModel =
            Environment.GetEnvironmentVariable("IWC_STUB_MODEL");

        // IWC_STUB_NO_SCOPE=1: stand in for a radio with no scope, such as the
        // IC-7100, to check the pages without one.
        private static readonly bool NoScope = string.Equals(
            Environment.GetEnvironmentVariable("IWC_STUB_NO_SCOPE"), "1", StringComparison.Ordinal);

        /// <inheritdoc />
        public ScopeDiagnostics GetScopeDiagnostics() => new(false, 0, 0, null, null, NoScope: NoScope);

        /// <inheritdoc />
        public void RequestScopeStatusAnnounce() => Interlocked.Exchange(ref _announceScopeStatus, 1);

        /// <summary>
        /// Fill <paramref name="bins"/> with a canned noise floor plus a couple of
        /// slowly-drifting Gaussian "signal" humps, so the trace and waterfall
        /// actually move. <paramref name="phase"/> drives the drift.
        /// </summary>
        private void FillCannedSpectrum(float[] bins, double phase)
        {
            const float floorDb = -102f;
            // Two drifting signals at different rates so the two panels look alive
            // and distinct. Centres wander across the middle of the span.
            double c1 = ScopeBinCount * (0.50 + 0.18 * Math.Sin(phase * 0.7));
            double c2 = ScopeBinCount * (0.35 + 0.10 * Math.Sin(phase * 1.3 + 1.0));
            for (int i = 0; i < bins.Length; i++)
            {
                float noise = floorDb + (float)(_rng.NextDouble() * 4.0);
                float s1 = 55f * (float)Math.Exp(-Math.Pow(i - c1, 2) / (2 * 6.0 * 6.0));
                float s2 = 38f * (float)Math.Exp(-Math.Pow(i - c2, 2) / (2 * 4.0 * 4.0));
                bins[i] = Math.Min(0f, noise + s1 + s2);
            }
        }

        // -- Hosted canned-data feeder -----------------------------------------

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "[StubRadioController] Phase-1 stub active — no radio hardware. Feeding canned gauge data.");

            // Present as a connected, powered radio so the UI leaves its
            // "connecting…" overlay and renders the panels.
            await ConnectAsync(stoppingToken);
            _state.IsConnected = true;
            _state.RadioPowerOn = true;
            _state.FrequencyA = _freqA;
            _state.FrequencyB = _freqB;
            _state.ModeA = _modeA;
            _state.ModeB = _modeB;

            AppStatus.InitializationStatus = "complete";
            try
            {
                await _hubContext.Clients.All.SendAsync("InitializationStatus", "complete", stoppingToken);
            }
            catch { /* no clients connected yet — the value is polled via /api/cat/status/init too */ }

            // Slow sine so the S-meter needle drifts instead of sitting dead —
            // enough to see the whole SignalR→calibration→gauge path move.
            double phase = 0;
            string? stubTx = Environment.GetEnvironmentVariable("IWC_STUB_TX");
            int stubSwr = int.TryParse(Environment.GetEnvironmentVariable("IWC_STUB_SWR"), out int raw) ? raw : 0;
            bool startedTx = false;
            long openedAt = Environment.TickCount64;
            while (!stoppingToken.IsCancellationRequested)
            {
                phase += 0.15;
                int sMeter = (int)(120 + 60 * Math.Sin(phase)); // ~S5–S9 sweep
                _state.SMeterA = sMeter;
                if (_state.IsSingleReceiver)
                    _state.SMeterB = sMeter;
                else
                    _state.SMeterB = (int)(120 + 60 * Math.Sin(phase + 1.7));

                // Not transmitting in the idle stub → TX-only meters read zero.
                // For testing the high SWR stop: IWC_STUB_SWR is the raw SWR
                // (0-255) while transmitting; IWC_STUB_TX=once or held starts
                // transmitting 15 s after opening (held ignores PTT off).
                if (stubTx is not null && !startedTx && Environment.TickCount64 - openedAt > 15_000)
                {
                    startedTx = true;
                    _transmit = _state.IsTransmitting = true;
                }
                _state.PowerMeter = 0;
                _state.SWRMeter = _transmit ? stubSwr : 0;
                _state.ALCMeter = 0;
                _state.CompressionMeter = 0;

                // IC-7300 has no temperature meter over CI-V; the PA rail idles
                // near 13.8 V (raw ≈ 157 on the Vd scale: raw 13=10 V, 241=16 V).
                _state.VDDMeter = 157;
                _state.IDDMeter = 0;

                // Canned dual-panel spectrum (Phase 5). Feed A always and B too
                // (frontend hides B unless pseudo-dual is on). Re-assert streaming
                // status periodically so late-connecting clients pick it up.
                if (NoScope)
                {
                    try
                    {
                        await _hubContext.Clients.All.SendAsync("RadioStateUpdate",
                            new { property = "SdrStatus", value = new { sdrId = "A", status = "noscope" } }, stoppingToken);
                    }
                    catch (OperationCanceledException) { break; }
                    catch { /* no clients / hub busy — ignore in the stub */ }
                }
                else if (_scopeEnabled)
                {
                    FillCannedSpectrum(_binsA, phase);
                    FillCannedSpectrum(_binsB, phase * 1.1 + 0.5);
                    string mode = _scopeCenter ? "CENT" : "FIX";
                    // Centre mode follows the VFO; Fixed mode stays where it was
                    // latched (falling back to the VFO if Fixed was restored from
                    // settings before a frequency was known).
                    long centreA = _scopeCenter ? _freqA : (_fixedCentreA > 0 ? _fixedCentreA : _freqA);
                    long centreB = _scopeCenter ? _freqB : (_fixedCentreB > 0 ? _fixedCentreB : _freqB);
                    try
                    {
                        await _hubContext.Clients.All.SendAsync("SpectrumUpdate",
                            new { sdrId = "A", bins = _binsA, centreHz = centreA, spanHz = _scopeSpanHz * 2, mode }, stoppingToken);
                        await _hubContext.Clients.All.SendAsync("SpectrumUpdate",
                            new { sdrId = "B", bins = _binsB, centreHz = centreB, spanHz = _scopeSpanHz * 2, mode }, stoppingToken);
                        bool requested = Interlocked.Exchange(ref _announceScopeStatus, 0) == 1;
                        if (_scopeFrame++ % 6 == 0 || requested)
                        {
                            await _hubContext.Clients.All.SendAsync("SdrStatus", new { sdrId = "A", status = "streaming" }, stoppingToken);
                            await _hubContext.Clients.All.SendAsync("SdrStatus", new { sdrId = "B", status = "streaming" }, stoppingToken);
                        }
                    }
                    catch (OperationCanceledException) { break; }
                    catch { /* no clients / hub busy — ignore in the stub */ }
                }

                try { await Task.Delay(500, stoppingToken); }
                catch (OperationCanceledException) { break; }
            }
        }
    }
}
