namespace Icom_Web_Control.Models
{
    public class ApplicationSettings
    {
        // Connection Settings
        // The port is deliberately blank until chosen. It used to default to
        // COM8 (the bench MkII's "Serial Port A (CI-V)"), which on any other PC
        // is either absent or somebody else's device, and a first-time user
        // saw "COM8 not found" with no hint that it was never theirs (#43).
        // Blank makes CivRadioController.ConnectAsync say "choose a port" —
        // or, when the PC has exactly one, take it. 19200 8N1 is the MkII's
        // verified rate (2026-07-25) and the original IC-7300's on "Auto".
        public string SerialPort { get; set; } = "";
        public int BaudRate { get; set; } = 19200;

        // The radio's LAN port (IC-7300MK2, IC-9700). "Auto" uses it if the radio
        // answers there, otherwise USB; "Serial" and "Network" use only that one
        // (ConnectionModes). The user ID and password aren't here, because this file
        // is exported and backed up: see RadioNetworkLoginStore.
        public string ConnectionMode { get; set; } = "Auto";
        public string NetworkHost { get; set; } = "";
        public int NetworkControlPort { get; set; } = 50001;

        // Full network operation: control, scope and receive audio over the network,
        // and USB never used, whatever ConnectionMode says. ConnectionMode is kept, so
        // switching this off puts back what was there before.
        public bool FullNetwork { get; set; }

        /// <summary>
        /// Let IWC key the radio over the network. Off by default: if the network fails while
        /// it transmits, only the radio's own time-out timer stops it, minutes later. IWC still
        /// refuses unless that timer is on (<see cref="Services.Civ.Lan.NetworkTransmitGuard"/>).
        /// </summary>
        public bool NetworkTransmit { get; set; }

        /// <summary>
        /// With FullNetwork on, the virtual audio cable the radio's receive sound is played into,
        /// for WSJT-X and other programs. Windows' name for the playback device; empty = off.
        /// </summary>
        public string? ProgramSoundDevice { get; set; } = "";

        /// <summary>
        /// With FullNetwork and NetworkTransmit on, the virtual audio cable WSJT-X plays its
        /// transmit sound into. Windows' name for the recording device; empty = off. Never the
        /// same cable as <see cref="ProgramSoundDevice"/>.
        /// </summary>
        public string? ProgramTransmitSoundDevice { get; set; } = "";
        public string WebAddress { get; set; } = "0.0.0.0"; // Bind to all interfaces

        /// <summary>
        /// Set after the one-time startup migration that resets any pre-existing
        /// non-0.0.0.0 WebAddress (which was previously ignored) back to 0.0.0.0,
        /// and on every Settings save thereafter so user choices persist.
        /// </summary>
        public bool WebAddressMigrated { get; set; } = false;

        // HTTP port the web server listens on. Default 8080. If that port is
        // already in use, the app tries 8081…8089 in turn at startup and uses
        // the first one that's free. User can pin a specific port here if they
        // know 8080 always clashes on their machine (e.g. Plex, Jenkins).
        public int HttpPort { get; set; } = 8080;

        // Optional HTTPS (self-signed; restart to apply), beside HTTP. A browser
        // on another computer needs it for Web MIDI on the CW Paddle page.
        // 8444 rather than YWC's 8443, so both apps can run on one PC.
        public bool HttpsEnabled { get; set; } = false;
        public int HttpsPort { get; set; } = 8444;

        /// <summary>
        /// Extra SAN hostnames/IPs (newline or comma separated) baked into the
        /// self-signed cert, e.g. the shack PC's LAN name or a VPN address.
        /// </summary>
        public string? HttpsSanHosts { get; set; } = "";

        // When true (the default, and until now the only behaviour), the host
        // exits about 30 seconds after the last browser tab disconnects, so
        // closing the last tab closes the app. Set false to keep the process
        // running with no browser connected — which is what you want when
        // something other than a browser is the reason it is up: WSJT-X or
        // Log4OM on the rigctld bridge, a DX cluster feed left running, or a
        // shack PC you drive over RDP and would rather not have to restart.
        // Quit it from the system tray instead.
        public bool AutoShutdownWhenNoBrowsers { get; set; } = true;

        // CI-V power (command 18). PowerOnAtStart: when the radio does not
        // answer the first time the port opens, send 18 01 behind the wake
        // preamble and wait for it to come up - once per run, so a radio
        // switched off at the front panel later is left off. PowerOffAtExit:
        // send 18 00 as the host stops, except for Settings' Restart Now.
        public bool PowerOnAtStart { get; set; } = true;
        public bool PowerOffAtExit { get; set; } = false;

        // TxInhibitAtExit: switch the radio's own TX Inhibit on as the host stops,
        // so a radio nobody is using can't transmit (RadioProfile.HasTxInhibit).
        // TxInhibitLeftOn is IWC's own note that it did, so the next connect clears
        // that one and never one the operator set on the radio.
        public bool TxInhibitAtExit { get; set; } = false;
        public bool TxInhibitLeftOn { get; set; } = false;

        // High SWR / high ALC pop-up on every page (YWC Discussion #257).
        // Read by TxAlertService; read-only, it never stops a transmission.
        // SWR in every mode; ALC only in DATA modes, as % of the meter.
        public bool TxAlertEnabled { get; set; } = true;
        public double TxAlertSwrLimit { get; set; } = 2.5;
        public bool TxAlertAlcEnabled { get; set; } = true;
        public double TxAlertAlcPercent { get; set; } = 50;

        // Turn transmit off when the SWR goes over the limit (1.5-5.0),
        // whichever program keyed the radio. On at 3.0 by default, so a
        // settings file from an older version gets it too. The setup wizard
        // asks for it. See SwrStopService and core Services/TxSafety/SwrStop.
        public bool SwrStopEnabled { get; set; } = true;
        public double SwrStopLimit { get; set; } = 3.0;

        public string RadioModel { get; set; } = "IC-7300MK2"; // Icom single-receiver HF+6m(+4m EU)

        // Off Windows only: the port and model the operator has confirmed the
        // radio's USB SEND and USB Keying items are OFF for. Changing either, or a
        // connect finding an item not OFF, means confirming again.
        public string UsbLinesOffConfirmedFor { get; set; } = "";

        /// <summary>What <see cref="UsbLinesOffConfirmedFor"/> holds once this port and model are confirmed.</summary>
        public string UsbLinesKey() => $"{SerialPort}|{RadioModel}";


        // External Applications - Command Lines.
        // RULE: paths containing spaces MUST be wrapped in double quotes; any
        // text after the closing quote (or after the first space, for unquoted
        // paths) is passed to the launched process as command-line arguments.
        // See USER_MANUAL.md "External Applications" for examples.
        public string WsjtxCommandLine { get; set; } = @"C:\WSJT\wsjtx\bin\wsjtx.exe --rig-name=WebApp";
        public string JtalertCommandLine { get; set; } = @"C:\HamApps\JTAlert\JTAlert.exe";
        public string Log4omCommandLine { get; set; } = @"""C:\Program Files (x86)\Log4OM 2\Log4OM.exe""";
        public string GridtrackerCommandLine { get; set; } = @"""C:\Program Files\GridTracker2\GridTracker2.exe""";
        public string FldigiCommandLine { get; set; } = @"""C:\Program Files\Fldigi-4.2.11\fldigi.exe""";
        public string Js8callCommandLine { get; set; } = @"""C:\Program Files\js8call\bin\js8call.exe""";

        // External Applications - Custom Names (user can rename buttons).
        // A blank name means the default: the Applications page shows the
        // default as grey placeholder text in an empty box, so a box saved
        // empty looked filled in and gave a button with no text, a thin red
        // line on Home (YWC #420). Settings saved that way are mended on load.
        private string _app1Name = "WSJT-X", _app2Name = "JTAlert", _app3Name = "Log4OM",
                       _app4Name = "GridTracker", _app5Name = "Fldigi", _app6Name = "JS8Call";
        public string App1Name { get => _app1Name; set => _app1Name = NameOr(value, "WSJT-X"); }
        public string App2Name { get => _app2Name; set => _app2Name = NameOr(value, "JTAlert"); }
        public string App3Name { get => _app3Name; set => _app3Name = NameOr(value, "Log4OM"); }
        public string App4Name { get => _app4Name; set => _app4Name = NameOr(value, "GridTracker"); }
        public string App5Name { get => _app5Name; set => _app5Name = NameOr(value, "Fldigi"); }
        public string App6Name { get => _app6Name; set => _app6Name = NameOr(value, "JS8Call"); }
        private static string NameOr(string? value, string fallback) =>
            string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

        // External Applications - Show/Hide buttons (optional apps)
        public bool ShowWsjtxButton { get; set; } = true;
        public bool ShowJtalertButton { get; set; } = true;
        public bool ShowLog4omButton { get; set; } = true;
        // Default off — most users won't have GridTracker installed
        public bool ShowGridtrackerButton { get; set; } = false;
        // Default off — most users won't have Fldigi installed
        public bool ShowFldigiButton { get; set; } = false;
        // Default off: asked for by Paul VK2AHB (IWC D#51)
        public bool ShowJs8callButton { get; set; } = false;

        // Logger buttons (Rick W2JAZ's idea in YWC, 2026-12-10): open the logger
        // from the top of Home and the Radio page. Off until ticked in
        // Application Setup. Same quoting rule and this-PC-only rule as the
        // command lines above. See Models/LoggerApps.cs.
        public string N1mmCommandLine { get; set; } = LoggerApps.N1mm.DefaultCommandLine;
        public string DxlabCommandLine { get; set; } = LoggerApps.Dxlab.DefaultCommandLine;
        public string HrdLogCommandLine { get; set; } = LoggerApps.HrdLog.DefaultCommandLine;
        public string AclogCommandLine { get; set; } = LoggerApps.Aclog.DefaultCommandLine;
        public bool ShowN1mmButton { get; set; } = false;
        public bool ShowDxlabButton { get; set; } = false;
        public bool ShowHrdLogButton { get; set; } = false;
        public bool ShowAclogButton { get; set; } = false;

        // WSJT-X UDP Settings
        // Default: Use the same multicast address as configured in WSJT-X
        // Common values: 224.0.0.1, 239.255.0.1, or 127.0.0.1 for unicast
        public string WsjtxUdpAddress { get; set; } = "239.255.0.1";
        public int WsjtxUdpPort { get; set; } = 2237;

        // Off: WSJT-X UDP packets are only believed from this PC (a Status packet
        // moves the radio's frequency). On: any PC on the network. Review 2026-12-10 item 3.
        public bool WsjtxOnAnotherPc { get; set; } = false;

        // Last Radio State (persisted between sessions)
        public RadioState LastRadioState { get; set; } = new();

        // Band Plan
        public string BandPlan { get; set; } = "Region1";

        // When true (default, and the behaviour since the spectrum panel
        // arrived), tuning by clicking the spectrum or a DX spot also sets
        // the mode from the band plan. Bruce VK2RT asked for the off switch
        // for RTTY contest work (Yaesu Web Control discussion #169):
        // operators do not follow the band plan, so a click at 7.050 meaning
        // LSB was answered with DATA-U, and a click on RTTY above 14.100 with
        // USB. It bites here too, and harder - the band plan carries no RTTY
        // segment at all, so RTTY sitting inside a DATA segment (17m RTTY is
        // squarely inside 18095-18109) is answered with DATA-U and the
        // operator is thrown out of RTTY on every click.
        //
        // This is not cosmetic. MENU > SET > Connectors > MOD Input names the
        // transmit modulation source separately either side of the Data
        // switch - "DATA OFF MOD" (default MIC,USB) and "DATA MOD" (default
        // USB) - so a mode change the operator did not ask for can move the
        // transmit audio input. At the factory defaults both admit USB, but
        // MIC-only on DATA OFF MOD is the usual cure for Windows sounds going
        // out on SSB, and with that set an unwanted flip out of a data mode
        // cuts the data software out of the transmit path. Receive goes on
        // decoding perfectly, which is why it only shows up on transmit.
        //
        // Off does NOT disable the mode a named band-plan segment carries
        // when it is picked from the segment dropdown: that is an explicit
        // choice of a segment, not a mode inferred from a frequency.
        public bool AutoModeChangeOnTune { get; set; } = true;

        // The view last opened (an AppViews key: "classic", "experimental" or
        // "radio"). Written when one of those pages loads; read by /start, which
        // the app opens at start-up so the operator lands back where they were.
        public string LastView { get; set; } = AppViews.Classic;

        // SDR Spectrum Display — per-VFO device assignment (v2.3.0+).
        //
        // SdrDeviceKeyA / SdrDeviceKeyB identify which physical SDR is wired
        // to each VFO's IF output. Each may be empty if that VFO has no SDR.
        // Both nullable to avoid the implicit [Required] from <Nullable>enable</Nullable>.
        //
        // SDRplay-format keys: "sdrplay:hw<N>-<serial>" (v2.3.0+) or the
        // legacy "sdrplay:<serial>" (still accepted; auto-migrated on save).
        // SoapySDR-format keys: "driver=rtlsdr,serial=00000001" etc.
        //
        // The SDRplay API enforces one device per process, so IWC spawns a
        // dedicated Yaesu_Sdr_Worker.exe process per SDR — see
        // docs/decisions/0001-dual-sdr-architecture.md.
        //
        // Migration from v2.2.x: SettingsService.AutoMigrateSdrFields auto-
        // promotes any value found in the legacy SdrDeviceKey property into
        // SdrDeviceKeyA on first read.
        public string? SdrDeviceKeyA { get; set; } = string.Empty;
        public string? SdrDeviceKeyB { get; set; } = string.Empty;

        // Legacy v2.2.x single-device field. KEPT as a hidden migration anchor:
        // SettingsService reads this and copies into SdrDeviceKeyA if A is empty,
        // then the next save writes SdrDeviceKey as empty so the file gradually
        // converges on the new shape. Do not reference outside SettingsService.
        public string? SdrDeviceKey { get; set; } = string.Empty;

        // Per-VFO sample rate (v2.3.0+). Each VFO's SDR can run at a different
        // span — typically 2 MHz on the calling band and 250 kHz zoomed in on
        // the working frequency. Default 0 is a "not set" sentinel so the
        // SettingsService migration can tell whether the value came from the
        // file or is the property's initial value — see MigrateSdrSampleRate.
        // After migration these are always > 0.
        public double SdrSampleRateHzA { get; set; } = 0;
        public double SdrSampleRateHzB { get; set; } = 0;

        // Legacy v2.2.x single sample rate. KEPT as a hidden migration anchor:
        // SettingsService reads this and copies into both A and B if those
        // are still 0, then writes 0 on next save. Do not reference outside
        // SettingsService.
        public double SdrSampleRateHz { get; set; } = 0;

        public long SdrIfFrequencyHz { get; set; } = 9_000_000;
        public int SdrFftSize { get; set; } = 1024;

        // Per-VFO spectrum DSP knobs (see SpectrumProcessor). Live-controlled
        // from the three sliders on each spectrum panel; persisted here so
        // settings survive IWC restarts and re-apply to a new worker session.
        //
        //   Gain    — pre-dB linear gain G (design doc §4.1). 1.0 = no boost.
        //   LowDb   — display clamp lower bound (SDR Console "Low"). Bins below
        //             this are pinned. Default -120 = full SDR range.
        //   HighDb  — display clamp upper bound (SDR Console "High"). Default
        //             0 = full SDR range.
        public float SdrSpectrumGainA   { get; set; } = 1.0f;
        public float SdrSpectrumGainB   { get; set; } = 1.0f;
        public float SdrSpectrumLowDbA  { get; set; } = -120f;
        public float SdrSpectrumLowDbB  { get; set; } = -120f;
        public float SdrSpectrumHighDbA { get; set; } = 0f;
        public float SdrSpectrumHighDbB { get; set; } = 0f;

        //   WaterfallSpeed — divisor into SpectrumPanel.WATERFALL_SPEEDS
        //             [1,2,4,8,16,32,64,128]; 1 = fastest scroll. Default 1.
        //   WaterfallBrightDb — additive dB brightness lift for the waterfall,
        //             0..60. Default 0. Both mirror the index panel sliders and
        //             persist across sessions/devices (superseding the old
        //             localStorage-only iwc.waterfall* keys).
        public int SdrWaterfallSpeedA   { get; set; } = 1;
        public int SdrWaterfallSpeedB   { get; set; } = 1;
        public int SdrWaterfallBrightDbA { get; set; } = 0;
        public int SdrWaterfallBrightDbB { get; set; } = 0;

        // Scope mode (CI-V 27 14): false = Centre, true = Fixed. IWC asserts a
        // mode on every connect and every scope-on, because the panel's
        // frequency axis is built around Centre; without this the operator's
        // choice of Fixed was in-memory only, so it survived a reconnect but not
        // a restart and the app silently pulled them back to Centre (GitHub #2).
        // Written by CivRadioController.SetScopeModeAsync, i.e. by the panel's
        // Centre/Fixed button and its scope-mode badge — not from Settings.
        public bool ScopeFixedMode { get; set; } = false;

        // ── Pseudo-dual receiver (Phase 5) ────────────────────────────────
        // The IC-7300 MkII has ONE receiver. This feature *presents* a second
        // VFO's spectrum ("watch" panel) alongside the primary you actually
        // listen to, by time-sharing the single scope. See
        // docs/design/iwc-clone-split-plan.md Phase 5.
        //
        // Master switch. When true, the index page shows two spectrum panels
        // (primary + watch) instead of one. Default OFF — opt-in flagship
        // feature; a single-panel layout is the plain default.
        public bool PseudoDualReceiverEnabled { get; set; } = false;

        // Whether the watch panel may show a DIFFERENT band from the primary.
        //
        // Same-band watch is glitch-free (the single scope covers both VFOs at
        // once, audio never moves). Cross-band watch is physically impossible
        // on one receiver WITHOUT briefly retuning the RX — so enabling this
        // lets the app "peek" at the watch band every few seconds, which dips
        // the primary audio for ~0.4 s per peek. OFF = same-band only, the
        // zero-glitch fallback: the watch panel shows "out of range" when the
        // two VFOs are on different bands. Default OFF.
        public bool PseudoDualCrossBandEnabled { get; set; } = false;

        // How often (seconds) the cross-band peek borrows the receiver to
        // refresh the watch band. Only used when PseudoDualCrossBandEnabled.
        // Bigger = fewer/rarer audio dips but a staler watch trace. Default 15
        // (≈4 brief dips/min). Clamped to 5–60 in the UI.
        public int PseudoDualPeekIntervalSeconds { get; set; } = 15;

        // Refine: how much the radio's scope sweeps are averaged before any
        // page draws them, as a step into ScopeRefine.Weights (0 = raw). Kept
        // here rather than in the browser because the averaging happens before
        // the sweeps reach any page. CivRadioController re-reads it on its slow
        // poll. Default 3 (weight 0.5) measured best on the IC-7300 on 20m FT8.
        public int ScopeRefineLevel { get; set; } = Services.Civ.ScopeRefine.DefaultLevel;

        // IC-7100: the memory bank IWC last put the radio in (1 = A, 0 = none
        // yet). The radio doesn't report its bank, so this is all the BANK key
        // has to show after a restart.
        public int RadioMemoryBank { get; set; }

        // True: the M.CH keys step through every bank. False: they stay in
        // RadioMemoryBank. Set by the BANK key's list.
        public bool RadioMemoryAllBanks { get; set; } = true;

        // How the watch panel's (VFO B) span buttons behave. The radio has ONE
        // scope with ONE span (CI-V 27 15), and the watch panel is a crop of that
        // single sweep — so B can never be WIDER than A. Three modes:
        //   "ZoomIn" (default) — B's buttons narrow B's crop around the watch VFO
        //             in software only; they never touch the physical scope, so
        //             changing B no longer changes A. B can go narrower than A
        //             (zoom into the watch signal); asking for wider than the
        //             available sweep just clamps to the max crop.
        //   "Shared" — B's buttons set the one physical span like A's; both panels'
        //             active span highlights follow it, making the single scope
        //             obvious. B always matches A.
        //   "Hidden" — B shows no span buttons; only A controls the shared span.
        // Default "ZoomIn" so the panels feel independent out of the box.
        public string PseudoDualWatchSpanMode { get; set; } = "ZoomIn";

        // Optional user override for the SDRplay API install directory
        // (the folder that contains the x64\sdrplay_api.dll subfolder).
        // Leave blank for auto-detect: SdrplayDllResolver tries the app
        // directory, then standard Program Files locations. Only needed
        // when the SDRplay API was installed to a non-default location
        // AND its bin folder wasn't added to PATH.
        public string? SdrplayInstallPath { get; set; } = string.Empty;

        // CW keyer message memories M1-M5 (sent via KY command)
        public List<string> CwMessages { get; set; } = new() { "CQ CQ DE {CALL}", "TU 73", "QRZ?", "UR 5NN", "DE {CALL}" };

        // The operator's CAT buttons: up to 34, each a name and CI-V commands in
        // hex (a line starting "20m:" is for that band only) and, if wanted,
        // second commands for Shift+click. Only commands on a short list of
        // receive and operating settings are taken (CatButtonCommands).
        public List<CatButton> CatButtons { get; set; } = new();

        // ── CW Reader ─────────────────────────────────────────────────────
        // The WinMM recording device the reader listens to - normally the
        // radio's own USB codec. Stored by name rather than index because
        // WinMM renumbers its devices whenever anything is plugged in or
        // removed, and an index that has quietly come to mean a different
        // device is how an operator ends up decoding their webcam microphone.
        // Nullable to avoid the implicit [Required] that <Nullable>enable</Nullable>
        // puts on a non-nullable string, which would block saving it empty.
        public string? CwAudioDeviceName { get; set; } = "";

        // Reader Mode's target IF width, in Hz. The reader decodes far better
        // through a narrow filter than through a wide one full of adjacent
        // signals, and 250 Hz is narrow enough to help without being so narrow
        // that a slightly mistuned signal falls outside it. Configurable
        // because the right answer depends on the operator's ear as much as on
        // the radio: someone who tunes precisely may prefer 100, and someone
        // working a crowded band by ear may want 400. The controller snaps the
        // request to the nearest width the radio actually has.
        public int CwReaderFilterHz { get; set; } = 250;

        // Whether Reader Mode also switches the audio peak filter on. APF
        // narrows further still, in the audio domain, and it is the single
        // biggest improvement available to a decoder on a weak signal. Left
        // switchable because APF rings, and an operator listening as well as
        // reading may not want it. When on, Reader Mode asks for MID rather
        // than NAR - see CwReaderModeService for why.
        public bool CwReaderUseApf { get; set; } = true;

        // Whether starting the RTTY tuner puts the radio into RTTY first.
        //
        // The tuner opens on whatever the radio was last doing, and a CW filter
        // cannot carry an RTTY tone pair - so the figure draws a convincing
        // ellipse out of one tone and the skirt of the other, which is worse than
        // drawing nothing. On by default for that reason. Switchable because an
        // operator running AFSK from their own software owns their radio's mode,
        // and because anyone who would rather the software never touched the mode
        // is entitled to that. With it on, RttyTunerModeService switches from any
        // mode that is not already of the RttyTunerMode kind, centres Twin PBT,
        // and sizes the filter to the signal once Auto has found it; all of it is
        // put back on close.
        public bool RttyTunerSetMode { get; set; } = true;

        // The mode that switch puts the radio in, and that the RTTY Contest
        // band keys use: RTTY-L, RTTY-U, DATA-L or DATA-U. YWC's since
        // 2026-10-26, for Bruce VK2RT, who runs AFSK in DATA-L; here so that
        // AFSK transmit has a mode the tuner will leave the radio in.
        // Anything else reads as RTTY-L (RttyTunerModeService.TargetMode).
        public string RttyTunerMode { get; set; } = "RTTY-L";

        // IF widths in Hz the operator set by hand while the tuner was open,
        // keyed "model|mode". The tuner uses one in place of the width it would
        // work out (RttyTunerModeService.WidthSetByHandAsync). YWC's since
        // v2.5.4-pre8, for Bruce VK2RT. Not on the Settings page; that page's
        // save leaves it as it is.
        public Dictionary<string, int> RttyTunerWidths { get; set; } = new();

        // The tones the RTTY tuner last ran on. Browser storage is kept per
        // address - http and https, localhost and 127.0.0.1, another browser -
        // so a window on an address that had never been set could start the
        // shared tuner on 2125 and every other window followed it (Bruce VK2RT,
        // YWC Discussion #250). Each tuner now starts from these. Null until
        // the tuner has run.
        public RttyTones? RttyTunerTones { get; set; }

        // Whether a confident Auto answer also moves the VFO so the measured mark
        // lands on the tuner's mark.
        //
        // Measured on the bench on 2026-10-08: with the dial 350 Hz out, Auto got
        // the 450 Hz shift right on eight presses out of eight and the speed right
        // on three, because a tone pair off-centre in the IF arrives with one tone
        // attenuated and keying with unequal halves cannot be timed. Correcting
        // the tuning is therefore what a confident tone measurement is worth
        // spending. Switchable because it moves the operator's VFO, which is
        // their property; and refused anyway unless the radio is in its own FSK
        // mode - see RttyMarkCentre.
        public bool RttyAutoCentreMark { get; set; } = true;

        // Whether the RTTY panel shows only what you need to tune a signal in:
        // the tone controls and the crossed-ellipse scope, without the Decode
        // and Send sections.
        //
        // Named for what asks for it. A contest operator already has a decoder
        // - MMTTY, 2Tone, N1MM's own - and what they want from IWC is the one
        // thing their logger cannot draw: the crossed figure, small, on a
        // second monitor, next to everything else fighting for that screen.
        // Bruce VK2RT asked for a smaller tuner window after CQ WW RTTY 2026,
        // and the thing he asked for and did not get was a panel that stops
        // changing size while he is working - see the status line's reserved
        // height in _RttyTunerPartial.
        //
        // Off by default: the Decode section is the reason most operators open
        // the panel at all, and a setting that hides the feature you came for
        // should be one you asked for. With it on, the pages do not start the
        // reader - its Stop button is not on screen to press, and a decoder
        // running where nobody can stop it is the trap this comment exists to
        // record.
        public bool RttyContestMode { get; set; } = false;

        // Per-band IF Width/Shift/Mode memory — keyed by band name (e.g. "20m")
        public Dictionary<string, BandProfile> BandProfilesA { get; set; } = new();
        public Dictionary<string, BandProfile> BandProfilesB { get; set; } = new();

        // DX cluster settings. No default host — the user picks their cluster
        // explicitly from Settings before enabling. Empty host = feature off.
        // The string properties below are nullable to avoid the implicit [Required]
        // from <Nullable>enable</Nullable>; without that, an empty input on the
        // Settings page makes jQuery unobtrusive validation block form submission
        // client-side with no visible error, so Save Settings appears to do nothing.
        public bool DxClusterEnabled { get; set; } = false;
        public string? DxClusterHost { get; set; } = "";
        public int DxClusterPort { get; set; } = 7300;
        public string? DxClusterLoginCallsign { get; set; } = "";
        public int DxSpotAgeMinutes { get; set; } = 15;

        // Cluster commands to send each time we log in. One per line.
        // Useful for set/qra YOUR-GRID, set/name YOUR-NAME, set/filter, set/skimmer etc.
        // Commands are sent in order after the callsign is accepted.
        public string? DxClusterPostLoginCommands { get; set; } = "";

        // Callsigns or callsign prefixes to watch. Each line is matched
        // case-insensitively. A trailing * makes it a prefix match
        // ("G4*" matches G4ABC, G4XYZ). No wildcards = exact match.
        // Lines starting with # are ignored. Empty = feature off.
        public string? DxClusterWatchedCallsigns { get; set; } = "";

        /// <summary>Reverse Beacon Network spots: on/off and filters, set in the DX Spots list.</summary>
        public RadioWebControl.Core.Services.Spots.Rbn.RbnSettings? Rbn { get; set; } = new();

        // The spot feed for N1MM Logger+'s Telnet window (from YWC #394): a
        // call clicked in the CW Reader is spotted for N1MM's band map. Off by
        // default. RelayCluster passes the DX cluster's spots on as well,
        // since N1MM's Telnet window holds one connection. AllowNetwork lets
        // N1MM on another PC connect.
        public bool N1mmSpotFeedEnabled { get; set; } = false;
        public int N1mmSpotFeedPort { get; set; } = 7373;
        public bool N1mmSpotFeedRelayCluster { get; set; } = true;
        public bool N1mmSpotFeedAllowNetwork { get; set; } = false;

        // Lets programs on other PCs use the rigctld port (4532). Off by
        // default: rigctld can key the transmitter, so only programs on this
        // PC may connect unless this is on. Ignored in Docker.
        public bool RigctldAllowNetwork { get; set; } = false;

        /// <summary>
        /// The port for HRD Logbook (Services/Hrd/HrdServer): IWC answers as
        /// HRD Rig Control's IP server, frequency and mode only, never
        /// transmit. Off by default. 7809 is Rig Control's own port.
        /// AllowNetwork listens on every interface instead of this PC only.
        /// </summary>
        public bool HrdServerEnabled { get; set; } = false;
        public int HrdServerPort { get; set; } = 7809;
        public bool HrdServerAllowNetwork { get; set; } = false;

        /// <summary>
        /// The link to N3FJP's Amateur Contact Log (Services/AcLog/AcLogClient):
        /// IWC connects to N3FJP's TCP API and sends the radio's frequency and
        /// mode; a spot clicked in N3FJP tunes the radio. Off by default.
        /// 1100 is N3FJP's default API port; the host is where N3FJP runs.
        /// </summary>
        public bool AcLogEnabled { get; set; } = false;
        public string AcLogHost { get; set; } = "127.0.0.1";
        public int AcLogPort { get; set; } = 1100;
        /// <summary>
        /// Each QSO WSJT-X logs goes to N3FJP too (ADDADIFRECORD), while the
        /// N3FJP link is on. On by default: IWC holds WSJT-X's UDP port, so
        /// N3FJP can't hear WSJT-X itself. Untick if another program (JTAlert,
        /// GridTracker) already logs them to N3FJP, or they'll go in twice.
        /// </summary>
        public bool AcLogSendWsjtxQsos { get; set; } = true;
        /// <summary>
        /// A clicked spot's call goes into N3FJP's Call box (from YWC; Rick
        /// W2JAZ, 2026-12-11), while the N3FJP link is on. N3FJP follows the
        /// radio for frequency and mode, and the click has already tuned it.
        /// </summary>
        public bool AcLogSendSpotCalls { get; set; } = true;

        /// <summary>
        /// IWC answers DXLab as Commander would, over Windows DDE, so DXKeeper
        /// and SpotCollector follow the radio's band, mode and frequency while
        /// IWC holds the COM port (Services/DxLab/DxLabCommanderService; from
        /// YWC, Rick W2JAZ 2026-12-08). Off by default; Windows only.
        /// </summary>
        public bool DxLabCommanderEnabled { get; set; } = false;
        /// <summary>A spot clicked in SpotCollector or DXView may tune the
        /// radio and set its mode. Never transmit.</summary>
        public bool DxLabCommanderAllowTune { get; set; } = true;
        /// <summary>A spot clicked in IWC goes into DXKeeper's Capture window,
        /// while the Commander stand-in is on.</summary>
        public bool DxKeeperSendSpotCalls { get; set; } = true;

        // A clicked DX spot's call goes to Log4OM's callsign box through its
        // UDP Remote Control interface (Services/Loggers/LoggerCallsignService;
        // from YWC, Rick W2JAZ 2026-12-06). Off by default. Log4OM follows
        // frequency and mode through rigctld already.
        public bool Log4omCallsignEnabled { get; set; } = false;
        public string Log4omHost { get; set; } = "127.0.0.1";
        public int Log4omPort { get; set; } = 2241;

        // Optional roofing filters installed in the radio (FTdx101MP/D only).
        // "6"=12kHz and "7"=3kHz are always fitted. "8"=1.2kHz, "9"=600Hz, "A"=300Hz are optional.
        // FTdx10 has fixed roofing filters and ignores this setting.
        public List<string> InstalledRoofingFilters { get; set; } = new() { "6", "7", "8", "9", "A" };

        // ── Accessibility ─────────────────────────────────────────────────
        // When true, the VFO frequency displays show up/down arrow buttons
        // alongside the digit display so users who can't use a mouse wheel
        // (head-tracking + on-screen keyboard, mouse-only users with reduced
        // dexterity) can step the selected digit by clicking. Default OFF
        // so users with mouse wheels see the uncluttered default layout.
        public bool ShowFrequencyArrowButtons { get; set; } = false;

        // Browser key that toggles TX (transmit). Empty / null = disabled.
        // Stored as a KeyboardEvent.key value such as "t" or "F8", except
        // Space which is stored as the token "Space" (a lone " " cannot
        // survive HTML form / input value round-trips).
        // Ignored while typing in inputs to avoid accidental keying during
        // form entry or frequency editing.
        // Nullable so an empty input does not get an implicit [Required] from
        // <Nullable>enable</Nullable> — that would make jQuery unobtrusive
        // validation silently block the entire Settings form (same class of
        // bug as #65 / SdrplayInstallPath and the DX-cluster fields).
        public string? TxToggleKey { get; set; } = "";

        // ── Voice Control (in-process SAPI) ───────────────────────────────
        // When true, the navbar mic button is shown and the SAPI recogniser
        // engages on PTT. Default OFF -- voice control is opt-in so users
        // who didn't ask for it don't get surprise mic-permission prompts
        // and don't pay the small CPU cost of holding a SAPI engine alive.
        // v2.4.0 feature (replaces the parked Alexa work). See
        // docs/VoiceControl/v1-plan.md.
        public bool VoiceControlEnabled { get; set; } = false;

        // After every recognised voice command, speak a confirmation phrase
        // ("Move to fourteen point zero seven four megahertz, successful")
        // back through the PC's default audio output. Default ON when voice
        // control is enabled -- key accessibility feature for partially-
        // sighted operators, who can't see the screen to know whether a
        // command landed. Users who find it
        // chatty can disable here without disabling voice control itself.
        public bool VoiceSpokenConfirmationEnabled { get; set; } = true;

        // Step size used by the NudgeUp / NudgeDown voice commands (Hz),
        // independently per VFO -- each VFO's mic button on the Index page
        // has its own step-size dropdown next to it. Options exposed: 10,
        // 100, 1000, 10000, 100000. VFO B is only reachable on dual-receiver
        // radios (RadioCapabilities.IsDualReceiver); the field still exists
        // for single-receiver radios but nothing writes/reads it there.
        public long VoiceNudgeStepHzA { get; set; } = 10_000;
        public long VoiceNudgeStepHzB { get; set; } = 10_000;

        // When true, Custom Command (macro) CAT strings are accepted
        // regardless of prefix during validation. Default OFF: a Custom
        // Command's CAT string must start with a prefix one of the built-in
        // Core Commands already trusts (see VoicePhraseValidator's CAT
        // allowlist) -- "recombine the primitives the app already trusts,
        // don't grant new ones." This is the gate an imported/shared voice
        // pack's CAT strings pass through; see
        // docs/VoiceControl/language-pack-manager-design.md §5.5.
        public bool VoiceAdvancedModeEnabled { get; set; } = false;

        // Active recognition locale (BCP-47, e.g. "en-GB"). Distinct from
        // "installed languages": a user can have several packs installed
        // under Grammars\<culture>\ and only one active at a time -- SAPI's
        // SpeechRecognitionEngine is constructed for a single culture (see
        // VoiceControlService.SwitchLocaleAsync). Switching doesn't require
        // an app restart. Defaults to en-GB since that's the only pack that
        // ships today. docs/VoiceControl/language-pack-manager-design.md §4.4.
        public string VoiceActiveLocale { get; set; } = "en-GB";

        // Which microphone the speech recogniser listens to. Empty = the
        // Windows default recording device (SetInputToDefaultAudioDevice).
        // A non-empty value is a WaveIn/MME product name (see
        // MicrophoneCapture): IWC captures that device itself and feeds SAPI a
        // MicrophoneStream, because System.Speech can't target a device by name.
        // Chosen from the picker in Settings → Voice Control so partially-
        // sighted operators never have to change the Windows default device
        // (which would disturb whatever else -- WSJT-X etc. -- relies on it).
        public string VoiceInputDeviceName { get; set; } = "";

        // Which speaker/output device the spoken confirmations play through.
        // Empty = the Windows default playback device (SetOutputToDefaultAudioDevice).
        // A non-empty value is a WaveOut/MME product name (see AudioOutput);
        // VoiceTtsService renders the phrase to a WAV and plays it to that device
        // itself, because System.Speech can't target an output device by name.
        // Chosen from the picker in Settings → Voice Control so a partially-
        // sighted operator can send confirmations to their own speakers/headset
        // while the Windows default stays pointed at WSJT-X, rig audio, etc.
        public string VoiceOutputDeviceName { get; set; } = "";

        // PC voice keyer (/pc-voice-keyer): the PC microphone its messages are
        // recorded from (empty = the Windows default recording device), and the
        // radio's USB sound device they play to while the radio is keyed (empty
        // = the first "USB Audio CODEC"; never the Windows default, so the radio
        // is never keyed with the sound going to the PC's speakers). WinMM names.
        public string PcVoiceKeyerInputDeviceName { get; set; } = "";
        public string PcVoiceKeyerOutputDeviceName { get; set; } = "";

        // Remote Audio (/remote-audio): off until the operator turns it on. It
        // listens on CwAudioDeviceName and sends the browser's microphone to
        // the voice keyer's output device. Gains are 0.05 to 4.
        public bool AudioStreamingEnabled { get; set; }
        public double AudioRxGain { get; set; } = 1.0;
        public double AudioTxGain { get; set; } = 1.0;

        // Voice Setup page (docs/design/voice-setup-tiles.md §2 in Yaesu Web
        // Control): how many word tiles across and down, each 1 to 6. 3 x 3
        // gives big tiles for a switch or eye-gaze user; 5 x 5 suits a big monitor.
        public int VoiceSetupGridColumns { get; set; } = 3;
        public int VoiceSetupGridRows { get; set; } = 3;
    }

    public class RadioState
    {
        // VFO-A State
        public long FrequencyA { get; set; } = 14074000; // Default: 14.074 MHz (FT8)
        public string ModeA { get; set; } = "USB";
        public string AntennaA { get; set; } = "1";

        // VFO-B State
        public long FrequencyB { get; set; } = 14074000; // Default: 14.074 MHz (FT8)
        public string ModeB { get; set; } = "USB";
        public string AntennaB { get; set; } = "1";

        // IF Width/Shift
        public string IfWidthA { get; set; } = "";
        public string IfWidthB { get; set; } = "";
        public int IfShiftA { get; set; } = 0;
        public int IfShiftB { get; set; } = 0;

        // RF Gain (read from radio on connect — default 255 = max gain)
        public int RfGainA { get; set; } = 255;
        public int RfGainB { get; set; } = 255;

        // Squelch (read from radio on connect — default 0 = open)
        public int SquelchA { get; set; } = 0;
        public int SquelchB { get; set; } = 0;
    }

    // The RTTY tuner's tones, as ApplicationSettings.RttyTunerTones keeps them.
    public class RttyTones
    {
        public double MarkHz { get; set; }
        public int ShiftHz { get; set; }
        public bool Reverse { get; set; }
        public double Baud { get; set; }
    }

    // Per-band "stacking register": remembers where you were on each band
    // (frequency + mode) so clicking back to the band returns you there.
    // FrequencyHz == 0 means "no saved spot yet" — fall back to the band default.
    // IfWidthCode/IfShiftHz/Antenna are inherited Yaesu fields, unused on the
    // IC-7300 (direct-sampling, single antenna); kept only for profile back-compat.
    public class BandProfile
    {
        public long FrequencyHz { get; set; } = 0;
        public string Mode { get; set; } = "";
        public string IfWidthCode { get; set; } = "";
        public int IfShiftHz { get; set; } = 0;
        public string Antenna { get; set; } = "";
    }

    /// <summary>One of the operator's CAT buttons (Settings, CAT Buttons).</summary>
    public sealed class CatButton
    {
        public string Name { get; set; } = "";
        /// <summary>CI-V commands in hex, such as "16 40 01;".</summary>
        public string Commands { get; set; } = "";
        /// <summary>Sent instead on Shift+click, right-click or a long press; empty for none.</summary>
        public string Second { get; set; } = "";
        /// <summary>The banks this button is in, by name. It is always in All.</summary>
        public List<string> Banks { get; set; } = new();
    }
}
