using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Icom_Web_Control.Models;
using Icom_Web_Control.Services;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace Icom_Web_Control.Pages
{
    // Add this at the top or in a suitable namespace
    public class RadioStateViewModel
    {
        public VfoViewModel vfoA { get; set; } = new VfoViewModel();
        public VfoViewModel vfoB { get; set; } = new VfoViewModel();
    }

    public class VfoViewModel
    {
        public long frequency { get; set; }
        public string band { get; set; } = string.Empty;
        public int sMeter { get; set; }
        public int power { get; set; } // <-- KEEP this property for VFO A usage
        public string mode { get; set; } = string.Empty;
        public string antenna { get; set; } = string.Empty;
    }

    public class IndexModel : PageModel
    {
        private readonly RadioStateService _radioStateService;
        private readonly ISettingsService _settingsService;

        public IndexModel(RadioStateService radioStateService, ISettingsService settingsService)
        {
            _radioStateService = radioStateService;
            _settingsService = settingsService;
        }

        /// <summary>
        /// True when this page is being served at /flexui, the Experimental UI:
        /// the same markup in the dockable layout (see Program.cs's page route
        /// and Pages/Shared/_FlexLayout.cshtml).
        /// </summary>
        public bool IsFlexUi => string.Equals(
            HttpContext?.Request.Path.Value?.TrimEnd('/'), "/flexui", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Which <see cref="AppViews"/> view this page is, saved as the last view
        /// when it loads. Null for the pop-out windows, which share this model
        /// but are not a view anyone starts the app in.
        /// </summary>
        protected virtual string? ViewKey => IsFlexUi ? AppViews.Experimental : AppViews.Classic;

        public string SelectedBandA { get; set; } = string.Empty;
        public string SelectedBandB { get; set; } = string.Empty;

        // External app button visibility and names
        public bool ShowApp1Button { get; set; } = true;
        public bool ShowApp2Button { get; set; } = true;
        public bool ShowApp3Button { get; set; } = true;
        public bool ShowApp4Button { get; set; } = false;
        public bool ShowApp5Button { get; set; } = false;
        public bool ShowApp6Button { get; set; } = false;

        /// <summary>Logger buttons ticked in Application Setup. Models/LoggerApps.cs.</summary>
        public IReadOnlyList<Models.LoggerApp> LoggerButtons { get; set; } = [];
        public string App1Name { get; set; } = "WSJT-X";
        public string App2Name { get; set; } = "JTAlert";
        public string App3Name { get; set; } = "Log4OM";
        public string App4Name { get; set; } = "GridTracker";
        public string App5Name { get; set; } = "Fldigi";
        public string App6Name { get; set; } = "JS8Call";

        // MIC Gain persisted value
        public int MicGain { get; set; } = 50;

        public bool ProcEnabled { get; set; } = false;
        public int ProcLevel { get; set; } = 50;

        public bool AtuEnabled { get; set; } = false;
        public int AfGainA { get; set; } = 0;
        public int AfGainB { get; set; } = 0;
        public bool MonitorOn { get; set; } = false;
        public int MonitorLevelA { get; set; } = 0;
        public bool VoxOn { get; set; } = false;
        public int VoxGain { get; set; } = 50;
        public int VoxDelay { get; set; } = 50;
        public int AntiVoxGain { get; set; } = 50;
        public int CwSpeed { get; set; } = 20;
        public string CwBreakIn { get; set; } = "0";
        public int CwWeight { get; set; }
        public int CwBreakInDelay { get; set; } = 200;
        public int CwPitch { get; set; } = 30;
        public List<string> CwMessages { get; set; } = new() { "CQ CQ DE {CALL}", "TU 73", "QRZ?", "UR 5NN", "DE {CALL}" };
        public string FmShiftDir { get; set; } = "0";
        public int FmOffsetHz { get; set; } = 600000;
        public string CtcssMode { get; set; } = "00";
        public string CtcssTone { get; set; } = "885";   // tenths of a Hz: 88.5

        public double SdrSampleRateHz  { get; set; } = 2_048_000;
        public double SdrSampleRateHzA { get; set; } = 2_048_000;
        public double SdrSampleRateHzB { get; set; } = 2_048_000;

        // Per-VFO spectrum DSP knobs — initial values for the Low/High/Zoom
        // sliders on each spectrum panel. Persisted server-side; see
        // ApplicationSettings.SdrSpectrum* and Controllers/SdrController dsp endpoint.
        public float SdrSpectrumGainA   { get; set; } = 1.0f;
        public float SdrSpectrumGainB   { get; set; } = 1.0f;
        public float SdrSpectrumLowDbA  { get; set; } = -120f;
        public float SdrSpectrumLowDbB  { get; set; } = -120f;
        public float SdrSpectrumHighDbA { get; set; } = 0f;
        public float SdrSpectrumHighDbB { get; set; } = 0f;
        public int SdrWaterfallSpeedA   { get; set; } = 1;
        public int SdrWaterfallSpeedB   { get; set; } = 1;
        public int SdrWaterfallBrightDbA { get; set; } = 0;
        public int SdrWaterfallBrightDbB { get; set; } = 0;

        public string BandPlan { get; set; } = "Region1";

        /// <summary>The operator's RTTY mode: what the tuner switches to, and
        /// what the RTTY Contest band keys use.</summary>
        public string RttyMode { get; set; } = Services.Rtty.RttyTunerModeService.RttyMode;

        /// <summary>
        /// Rendered into the page as <c>window.iwcAutoModeChangeOnTune</c> and
        /// read only by <c>autoModeForHz</c> in band-plan.js.
        /// </summary>
        public bool AutoModeChangeOnTune { get; set; } = true;

        /// <summary>IC-7100: what the Radio page's BANK key shows, and whether M.CH leaves that bank.</summary>
        public int RadioMemoryBank { get; private set; }
        public bool RadioMemoryAllBanks { get; private set; } = true;
        public string RadioModel { get; set; } = "IC-7300MK2";
        public List<string> InstalledRoofingFilters { get; set; } = new() { "6", "7", "8", "9", "A" };

        // Accessibility — show ▲/▼ arrow buttons beside each VFO's frequency
        // display for users who can't use a scroll wheel.
        // Default false; user enables via Settings > Accessibility.
        public bool ShowFrequencyArrowButtons { get; set; } = false;

        // Optional browser key that toggles TX. Empty = disabled.
        public string TxToggleKey { get; set; } = string.Empty;

        // Voice control nudge step defaults for each VFO's mic button
        // dropdown, server-rendered so voice-control.js has a starting
        // value before it can fetch/receive anything.
        public long VoiceNudgeStepHzA { get; set; } = 10_000;
        public long VoiceNudgeStepHzB { get; set; } = 10_000;

        // Pseudo-dual receiver (Phase 5). When true the index page shows a
        // second "watch" spectrum panel even on the single-receiver IC-7300 —
        // this flag is what un-gates panel B despite data-single-receiver.
        public bool PseudoDualReceiverEnabled { get; set; } = false;
        // Seeds the Cross-band key on the VFO-B panel; CrossBandWatch updates it.
        public bool PseudoDualCrossBandEnabled { get; set; } = false;
        public int PseudoDualPeekIntervalSeconds { get; set; } = 15;

        // Settings > Voice Control. The Radio panel (Layout = null, so no
        // window.iwcVoiceEnabled) reads it from here to show its VOICE key.
        public bool VoiceControlEnabled { get; set; } = false;

        // How the watch panel's (VFO B) span buttons behave: "ZoomIn" (software
        // crop, B independent), "Shared" (both drive the one physical span), or
        // "Hidden" (no B span buttons). See ApplicationSettings.PseudoDualWatchSpanMode.
        public string PseudoDualWatchSpanMode { get; set; } = "ZoomIn";

        public RadioStateService RadioState => _radioStateService;

        // The radio that answered if there is one, else the one in Settings.
        public Services.Civ.RadioProfile Profile => Services.Civ.RadioProfile.OrDefault(
            string.IsNullOrEmpty(RadioState.RadioModel) ? RadioModel : RadioState.RadioModel);

        public long MinHz => Profile.MinHz;
        public long MaxHz => Profile.MaxHz;

        public RadioStateViewModel State { get; set; } = new RadioStateViewModel();

        public async Task<IActionResult> OnGetAsync()
        {
            // Deliberately no server-side redirect to Settings on
            // InitializationStatus == "error" here. If radio initialization
            // keeps failing (e.g. an unhandled exception deep in the init
            // sequence), that status flag can get
            // stuck at "error" indefinitely, since nothing resets it except
            // a fully successful re-init. A hard redirect here trapped users
            // on the Settings page with no way back to Home even after they
            // proved the radio was reachable (Test Connection succeeding).
            // The client-side initOverlay/pollInitStatus in site.js already
            // surfaces the error with a link to Settings without forcing
            // navigation, which is the correct, non-trapping UX.

            // Load app button visibility and names
            var settings = await _settingsService.GetSettingsAsync();

            // Remember this view so the next start-up opens it (see /start).
            if (ViewKey is { } view && settings.LastView != view)
            {
                settings.LastView = view;
                await _settingsService.SaveSettingsAsync(settings);
            }
            ShowApp1Button = settings.ShowWsjtxButton;
            ShowApp2Button = settings.ShowJtalertButton;
            ShowApp3Button = settings.ShowLog4omButton;
            ShowApp4Button = settings.ShowGridtrackerButton;
            ShowApp5Button = settings.ShowFldigiButton;
            ShowApp6Button = settings.ShowJs8callButton;
            LoggerButtons = Models.LoggerApps.All.Where(a => Models.LoggerApps.Show(settings, a)).ToList();
            ShowFrequencyArrowButtons = settings.ShowFrequencyArrowButtons;
            TxToggleKey = settings.TxToggleKey == " " ? "Space" : (settings.TxToggleKey ?? string.Empty);
            App1Name = settings.App1Name;
            App2Name = settings.App2Name;
            App3Name = settings.App3Name;
            App4Name = settings.App4Name;
            App5Name = settings.App5Name;
            App6Name = settings.App6Name;
            SdrSampleRateHz  = settings.SdrSampleRateHzA;     // legacy single value, used by old code paths
            SdrSampleRateHzA = settings.SdrSampleRateHzA;
            SdrSampleRateHzB = settings.SdrSampleRateHzB;
            SdrSpectrumGainA   = settings.SdrSpectrumGainA;
            SdrSpectrumGainB   = settings.SdrSpectrumGainB;
            SdrSpectrumLowDbA  = settings.SdrSpectrumLowDbA;
            SdrSpectrumLowDbB  = settings.SdrSpectrumLowDbB;
            SdrSpectrumHighDbA = settings.SdrSpectrumHighDbA;
            SdrSpectrumHighDbB = settings.SdrSpectrumHighDbB;
            SdrWaterfallSpeedA   = settings.SdrWaterfallSpeedA;
            SdrWaterfallSpeedB   = settings.SdrWaterfallSpeedB;
            SdrWaterfallBrightDbA = settings.SdrWaterfallBrightDbA;
            SdrWaterfallBrightDbB = settings.SdrWaterfallBrightDbB;
            VoiceNudgeStepHzA = settings.VoiceNudgeStepHzA;
            VoiceNudgeStepHzB = settings.VoiceNudgeStepHzB;
            PseudoDualReceiverEnabled = settings.PseudoDualReceiverEnabled;
            PseudoDualCrossBandEnabled = settings.PseudoDualCrossBandEnabled;
            PseudoDualPeekIntervalSeconds = Math.Clamp(settings.PseudoDualPeekIntervalSeconds, 5, 60);
            VoiceControlEnabled = settings.VoiceControlEnabled && OperatingSystem.IsWindows();
            PseudoDualWatchSpanMode = settings.PseudoDualWatchSpanMode;
            BandPlan = settings.BandPlan switch { "UK" => "Region1", "USA" => "Region2", var v => v };
            AutoModeChangeOnTune = settings.AutoModeChangeOnTune;
            RadioMemoryBank = settings.RadioMemoryBank;
            RadioMemoryAllBanks = settings.RadioMemoryAllBanks;
            RttyMode = Services.Rtty.RttyTunerModeService.TargetMode(settings);
            RadioModel = settings.RadioModel;
            InstalledRoofingFilters = settings.InstalledRoofingFilters;

            // Load persisted MIC Gain, PROC, and other TX controls
            MicGain = _radioStateService.MicGain;
            ProcEnabled = _radioStateService.ProcEnabled;
            ProcLevel = _radioStateService.ProcLevel;
            AtuEnabled = _radioStateService.AtuEnabled;
            AfGainA = _radioStateService.AfGainA;
            AfGainB = _radioStateService.AfGainB;
            MonitorOn = _radioStateService.MonitorOn;
            MonitorLevelA = _radioStateService.MonitorLevelA;
            VoxOn = _radioStateService.VoxOn;
            VoxGain = _radioStateService.VoxGain;
            VoxDelay = _radioStateService.VoxDelay;
            AntiVoxGain = _radioStateService.AntiVoxGain;
            CwSpeed = _radioStateService.CwSpeed;
            CwBreakIn = _radioStateService.CwBreakIn;
            CwWeight = _radioStateService.CwWeight;
            CwBreakInDelay = _radioStateService.CwBreakInDelay;
            CwPitch = _radioStateService.CwPitch;
            CwMessages = settings.CwMessages;
            FmShiftDir = _radioStateService.FmShiftDir;
            FmOffsetHz = _radioStateService.FmOffsetHz;
            CtcssMode = _radioStateService.CtcssMode;
            CtcssTone = _radioStateService.CtcssTone;

            // VFO A (keep as is)
            State.vfoA.frequency = _radioStateService.FrequencyA;
            State.vfoA.band = _radioStateService.BandA;
            State.vfoA.sMeter = _radioStateService.SMeterA ?? 0;
            State.vfoA.power = _radioStateService.Power;
            State.vfoA.mode = _radioStateService.ModeA ?? "";
            State.vfoA.antenna = _radioStateService.AntennaA ?? "";

            // VFO B (remove power assignment)
            State.vfoB.frequency = _radioStateService.FrequencyB;
            State.vfoB.band = _radioStateService.BandB;
            State.vfoB.sMeter = _radioStateService.SMeterB ?? 0;
            State.vfoB.mode = _radioStateService.ModeB ?? "";
            State.vfoB.antenna = _radioStateService.AntennaB ?? "";

            return Page();
        }
    }
}