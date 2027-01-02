using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Icom_Web_Control.Services
{
    /// <summary>
    /// Which receiver / VFO a semantic operation targets. Protocol-free — the
    /// concrete controller maps this onto whatever the radio's wire format needs
    /// (Yaesu P1 digit, Icom CI-V VFO select, etc.).
    /// </summary>
    public enum RadioVfo
    {
        A,
        B
    }

    /// <summary>The radio's own scan actions IWC can start (CI-V 0E). None of them transmits.</summary>
    public enum RadioScanAction
    {
        /// <summary>Stop scanning (0E 00).</summary>
        Stop,
        /// <summary>Memory scan (0E 22).</summary>
        Memory,
        /// <summary>Select memory scan: only channels marked SEL (0E 23).</summary>
        SelectMemory,
        /// <summary>Scan resume off: the scan stops on a signal (0E D0).</summary>
        ResumeOff,
        /// <summary>Scan resume on: the scan moves on after a pause (0E D3).</summary>
        ResumeOn,
    }

    /// <summary>
    /// One of the radio's own internal memory channels (1–99), in protocol-free
    /// terms. Frequencies are Hz; <see cref="Mode"/> is the app's display string.
    /// <see cref="IsEmpty"/> flags a blank/unprogrammed channel — its other fields
    /// are meaningless. The TX fields carry the split transmit frequency/mode when
    /// <see cref="SplitOn"/>; controllers that don't split mirror the RX values.
    /// </summary>
    public sealed record RadioMemoryChannel
    {
        public int Channel { get; init; }              // 1..99
        public bool IsEmpty { get; init; }
        public long FrequencyHz { get; init; }
        public string Mode { get; init; } = "USB";
        public int Filter { get; init; } = 1;          // 1=FIL1, 2=FIL2, 3=FIL3
        public bool SplitOn { get; init; }
        public long TxFrequencyHz { get; init; }
        public string TxMode { get; init; } = "USB";
        public string Name { get; init; } = "";        // up to 16 chars

        // Read only: IWC never writes these to a channel. CTCSS in tenths of a
        // Hz, 0 = none; null = not known (another radio's layout, or DTCS).
        public int? ToneTxTenths { get; init; }
        public int? ToneRxTenths { get; init; }
        /// <summary>The radio's own duplex shift, signed Hz; 0 = simplex, null = this radio has none.</summary>
        public int? DuplexOffsetHz { get; init; }
        /// <summary>Marked SEL on the radio, so its select memory scan visits it. Read only, as above.</summary>
        public bool Selected { get; init; }
    }

    /// <summary>
    /// The outcome of one IF filter-width step, in protocol-free terms.
    /// <para>
    /// <see cref="Hz"/> is the width now in effect, or -1 when the mode has no
    /// adjustable width (FM) or the read failed. <see cref="AtLimit"/> says the
    /// step was refused because the ladder had run out — the width is correct
    /// and unchanged, not wrong.
    /// </para>
    /// <para>
    /// The distinction exists because the caller cannot infer it. The ladder is
    /// uneven, so "the number didn't change" is the *only* signal that a step
    /// was refused, and a caller comparing before and after would have to read
    /// the width first — an extra CI-V round trip on a 19200 bus to learn
    /// something the controller already knew. It matters most to voice: an
    /// operator who cannot see the control hears the same read-back whether the
    /// filter moved or not.
    /// </para>
    /// </summary>
    public readonly record struct IfFilterWidthStep(int Hz, bool AtLimit);

    /// <summary>
    /// The radio's own RTTY tone settings, in Hz: where it puts the mark tone
    /// in the receive audio and how far the space tone is from it.
    ///
    /// <para>These belong to <b>FSK</b> - the radio's built-in RTTY mode. In an
    /// AFSK mode (DATA-L, DATA-U, LSB, USB) the tones are made by the
    /// operator's software and the radio knows nothing about them, so these
    /// values say nothing useful and the caller should not apply them.</para>
    ///
    /// <para><b>The radio may not be using what it reports.</b> On the IC-7300,
    /// when its own internal RTTY decoder is running the radio forces 2125 Hz
    /// and 170 Hz whatever the SET menu says (Basic manual, SET &gt; Function).
    /// What this reads is the menu, so it is the operator's stated intent
    /// rather than a guaranteed measurement of the audio. Offer it, do not
    /// apply it silently.</para>
    /// </summary>
    public readonly record struct RttyToneSettings(int MarkHz, int ShiftHz);

    /// <summary>
    /// What the radio actually took when asked to change its RTTY tones.
    /// A field is the value written, or <c>null</c> when this radio has no
    /// setting for what was asked: the menu items are one-byte indexes into a
    /// short fixed list, not free values, so 450 Hz and 850 Hz - both perfectly
    /// ordinary on the air, and both offered by the tuner - simply have no rung
    /// on an IC-7300. The caller says so rather than pretending it worked.
    /// </summary>
    public readonly record struct RttyToneWrite(int? MarkHz, int? ShiftHz);

    /// <summary>
    /// The semantic seam IWC introduces (the thing YWC lacked — see
    /// docs/design/iwc-clone-split-plan.md). Everything above this line —
    /// touch UI (CatController), voice (IntentDispatcher), Hamlib (RigctldServer),
    /// meter polling — speaks in radio concepts (frequency in Hz, mode name,
    /// S-meter units) and knows nothing about the wire protocol.
    ///
    /// Exactly one class below this line emits bytes on the wire:
    ///   - <see cref="StubRadioController"/> today (canned values, no hardware)
    ///   - CivRadioController from Phase 2 (the only class that emits CI-V)
    ///
    /// Frequencies are always in Hz. Modes are the app's display strings
    /// (e.g. "USB", "LSB", "CW-U"), matching what RadioStateService stores.
    /// </summary>
    /// <param name="OnNetwork">IWC is connected to the radio over the network now.</param>
    /// <param name="Proved">This model's time-out timer is known to stop it.</param>
    /// <param name="TimerMinutes">The timer: minutes, 0 for off, null if not read.</param>
    /// <param name="Refusal">Why IWC won't transmit over the network, or null when it will.</param>
    /// <param name="Problem">Why the timer wasn't set, when that was asked for.</param>
    public sealed record NetworkTransmitStatus(bool OnNetwork, bool Proved, int? TimerMinutes, string? Refusal, string? Problem);

    public interface IRadioController
    {
        /// <summary>Open the link to the radio. Returns false on failure (no throw for the common "radio absent" case).</summary>
        Task<bool> ConnectAsync(CancellationToken cancellationToken = default);

        /// <summary>Close the link to the radio.</summary>
        Task DisconnectAsync();

        /// <summary>True once the link is up.</summary>
        bool IsConnected { get; }

        /// <summary>
        /// Re-broadcast the current scope status ("SdrStatus") now, and again on
        /// the next sweep, instead of waiting for the periodic re-announce. Called
        /// when a browser connects: the spectrum panel's state comes from
        /// SdrStatus, so without this a late-joining client watches an empty gap
        /// while frames are already arriving — and if no frames are arriving it
        /// never hears why at all (GitHub #1). Default no-op — a controller with
        /// no scope has nothing to announce.
        /// </summary>
        void RequestScopeStatusAnnounce() { }

        /// <summary>
        /// The radio's self-reported model identifier, read from the radio at
        /// connect (never hard-coded). Null until known. For CI-V this is the
        /// value returned by the transceiver-ID query.
        /// </summary>
        string? ModelId { get; }

        Task<long> GetFrequencyHzAsync(RadioVfo vfo, CancellationToken cancellationToken = default);
        /// <summary>False when the radio refused the frequency or didn't answer.</summary>
        Task<bool> SetFrequencyHzAsync(RadioVfo vfo, long frequencyHz, CancellationToken cancellationToken = default);

        Task<string> GetModeAsync(RadioVfo vfo, CancellationToken cancellationToken = default);
        Task SetModeAsync(RadioVfo vfo, string mode, CancellationToken cancellationToken = default);

        /// <summary>Signal strength as a raw 0–255 meter reading (same scale RadioStateService/calibration expect).</summary>
        Task<int> ReadSMeterAsync(RadioVfo vfo, CancellationToken cancellationToken = default);

        /// <summary>Whether the radio's noise or S-meter squelch is open. Null if the radio didn't answer.</summary>
        Task<bool?> ReadSquelchOpenAsync(CancellationToken cancellationToken = default);

        Task<bool> GetTransmitAsync(CancellationToken cancellationToken = default);
        Task SetTransmitAsync(bool transmit, CancellationToken cancellationToken = default);

        /// <summary>
        /// Why IWC won't key the radio over the link in use, or null when it will.
        /// Anything that could make it transmit by another way, such as playing
        /// audio into it (VOX), must check this first.
        /// </summary>
        string? TransmitRefusal => null;

        /// <summary>Why VOX can't be switched on over the link in use, or null when it can.</summary>
        string? VoxRefusal => null;

        /// <summary>
        /// Where transmitting over the network stands, for the Settings page: reads the radio's
        /// CI-V Time-Out Timer. With <paramref name="setTimer"/>, sets that to 3 minutes first.
        /// Never transmits.
        /// </summary>
        Task<NetworkTransmitStatus> GetNetworkTransmitAsync(bool setTimer, CancellationToken cancellationToken = default) =>
            Task.FromResult(new NetworkTransmitStatus(false, false, null, null, setTimer ? "IWC isn't connected to the radio over the network." : null));

        // -- Antenna tuner (CI-V 1C 01) -----------------------------------------
        // The IC-7300's internal ATU. Unlike the Yaesu AC command, CI-V reports a
        // tuning cycle in progress, so state is a small integer, not a bool:
        //   0 = OFF (through), 1 = ON (in line), 2 = tuning cycle in progress.

        /// <summary>Read the antenna-tuner state: 0=OFF, 1=ON, 2=TUNING (CI-V 1C 01 read). -1 on a miss.</summary>
        Task<int> GetTunerAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Set the antenna tuner: 0=OFF, 1=ON, 2=start a tuning cycle
        /// (CI-V 1C 01 set). Values outside 0–2 are ignored.
        /// </summary>
        Task SetTunerAsync(int state, CancellationToken cancellationToken = default);

        // -- RF output power set (CI-V 14 0A) -----------------------------------
        // Power is expressed to the app as a 0–100 % level (the radio's native
        // form for CI-V 14 0A). The 100 W IC-7300 family maps watts 1:1 to
        // percent; a future higher-power radio would scale in its own controller.

        /// <summary>Read RF output power as a 0–100 % level (CI-V 14 0A read). -1 on a miss.</summary>
        Task<int> GetRfPowerPercentAsync(CancellationToken cancellationToken = default);

        /// <summary>Set RF output power as a 0–100 % level (CI-V 14 0A set, scaled to 0–255).</summary>
        Task SetRfPowerPercentAsync(int percent, CancellationToken cancellationToken = default);

        // -- AF (volume) level (CI-V 14 01) -------------------------------------
        // Receiver-wide 0–255 audio level (the IC-7300 has one receiver, so no
        // per-VFO addressing). Same 14-family form as RF power.

        /// <summary>Read AF (volume) level as a raw 0–255 value (CI-V 14 01 read). -1 on a miss.</summary>
        Task<int> GetAfGainAsync(CancellationToken cancellationToken = default);

        /// <summary>Set AF (volume) level as a raw 0–255 value (CI-V 14 01 set).</summary>
        Task SetAfGainAsync(int value, CancellationToken cancellationToken = default);

        // -- RX controls (receiver-wide on the IC-7300) -------------------------
        // The single-receiver IC-7300 has one set of these, so — like AF gain
        // and Twin PBT — they take no VFO. Levels are raw 0–255; the multi-state
        // functions use the radio's own small integer codes. All read methods
        // return -1 on a miss.

        // 14-family levels (0–255).
        Task<int> GetRfGainAsync(CancellationToken cancellationToken = default);
        Task SetRfGainAsync(int value, CancellationToken cancellationToken = default);
        Task<int> GetSquelchAsync(CancellationToken cancellationToken = default);
        Task SetSquelchAsync(int value, CancellationToken cancellationToken = default);
        Task<int> GetNrLevelAsync(CancellationToken cancellationToken = default);
        Task SetNrLevelAsync(int value, CancellationToken cancellationToken = default);
        Task<int> GetNbLevelAsync(CancellationToken cancellationToken = default);
        Task SetNbLevelAsync(int value, CancellationToken cancellationToken = default);
        /// <summary>Manual-notch position, 0–255 with 128 = centre of the passband (CI-V 14 0D).</summary>
        Task<int> GetNotchPositionAsync(CancellationToken cancellationToken = default);
        Task SetNotchPositionAsync(int value, CancellationToken cancellationToken = default);

        /// <summary>Preamp: 0=OFF, 1=P.AMP1, 2=P.AMP2 (CI-V 16 02).</summary>
        Task<int> GetPreampAsync(CancellationToken cancellationToken = default);
        Task SetPreampAsync(int value, CancellationToken cancellationToken = default);
        /// <summary>AGC time constant: 1=FAST, 2=MID, 3=SLOW (CI-V 16 12).</summary>
        Task<int> GetAgcAsync(CancellationToken cancellationToken = default);
        Task SetAgcAsync(int value, CancellationToken cancellationToken = default);
        /// <summary>Noise blanker on/off (CI-V 16 22).</summary>
        Task<bool> GetNoiseBlankerAsync(CancellationToken cancellationToken = default);
        Task SetNoiseBlankerAsync(bool on, CancellationToken cancellationToken = default);
        /// <summary>Noise reduction on/off (CI-V 16 40).</summary>
        Task<bool> GetNoiseReductionAsync(CancellationToken cancellationToken = default);
        Task SetNoiseReductionAsync(bool on, CancellationToken cancellationToken = default);
        /// <summary>Auto-notch filter on/off (CI-V 16 41).</summary>
        Task<bool> GetAutoNotchAsync(CancellationToken cancellationToken = default);
        Task SetAutoNotchAsync(bool on, CancellationToken cancellationToken = default);
        /// <summary>Manual-notch filter on/off (CI-V 16 48).</summary>
        Task<bool> GetManualNotchAsync(CancellationToken cancellationToken = default);
        Task SetManualNotchAsync(bool on, CancellationToken cancellationToken = default);
        /// <summary>Manual-notch filter width: 0=WIDE, 1=MID, 2=NAR (CI-V 16 57).</summary>
        Task<int> GetManualNotchWidthAsync(CancellationToken cancellationToken = default);
        Task SetManualNotchWidthAsync(int value, CancellationToken cancellationToken = default);
        /// <summary>IF DSP filter shape: 0=SHARP, 1=SOFT (CI-V 16 56).</summary>
        Task<int> GetIfFilterShapeAsync(CancellationToken cancellationToken = default);
        Task SetIfFilterShapeAsync(int value, CancellationToken cancellationToken = default);

        // -- IF passband filter width + FIL slot (CI-V 1A 03 / 26) --------------
        // The width of the currently-selected FIL slot for the VFO's current
        // mode, in Hz. Valid Hz values depend on the mode group (SSB/CW, RTTY,
        // AM); FM has no adjustable width. The controller snaps any requested Hz
        // to the nearest value the radio supports. FIL1/2/3 is the preset slot
        // the width applies to, carried in the command 26 mode frame.

        /// <summary>Read the IF passband width in Hz for the current mode (CI-V 1A 03). -1 on a miss or when the mode has no width (FM).</summary>
        Task<int> GetIfFilterWidthHzAsync(RadioVfo vfo, CancellationToken cancellationToken = default);

        /// <summary>Set the IF passband width, snapping <paramref name="hz"/> to the nearest value the current mode supports (CI-V 1A 03).</summary>
        Task SetIfFilterWidthHzAsync(RadioVfo vfo, int hz, CancellationToken cancellationToken = default);

        /// <summary>
        /// Move the IF passband width by whole filter steps — positive wider,
        /// negative narrower — and report the width now in effect.
        /// <para>
        /// "One step" is a radio concept; how big a step is in Hz is not. The
        /// IC-7300's ladder is uneven (50 Hz below 500, 100 Hz above, 200 Hz flat
        /// in AM) and mode-dependent, so a caller that wanted to nudge by Hz would
        /// have to keep its own copy of that table above the seam. This keeps the
        /// table in one place, below it. Callers that know the width they want in
        /// Hz should use <see cref="SetIfFilterWidthHzAsync"/> instead.
        /// </para>
        /// </summary>
        Task<IfFilterWidthStep> NudgeIfFilterWidthAsync(RadioVfo vfo, int steps, CancellationToken cancellationToken = default);

        /// <summary>Read the selected filter slot: 1=FIL1, 2=FIL2, 3=FIL3 (from the CI-V 26 mode reply). -1 on a miss.</summary>
        Task<int> GetSelectedFilterAsync(RadioVfo vfo, CancellationToken cancellationToken = default);

        /// <summary>Select filter slot 1/2/3 for the VFO, preserving its mode (CI-V 26).</summary>
        Task SetSelectedFilterAsync(RadioVfo vfo, int fil, CancellationToken cancellationToken = default);

        // -- RX Tone Control: HPF/LPF audio filter (CI-V 1A 05) ----------------
        // Per-mode receive audio high-pass (low-cut) and low-pass (high-cut)
        // edges — the IC-7300's equivalent of the Yaesu Audio Filter. Both edges
        // are reported/set in Hz with 0 = Through (no filtering). The controller
        // picks the menu item from the VFO's current mode; SSB-DATA and modes
        // without Tone Control report (-1, -1) / ignore the set.

        /// <summary>Read the RX HPF (low-cut) and LPF (high-cut) edges in Hz for the current mode; 0 = Through. (-1, -1) when unavailable (CI-V 1A 05).</summary>
        Task<(int hpfHz, int lpfHz)> GetRxFilterAsync(RadioVfo vfo, CancellationToken cancellationToken = default);

        /// <summary>Set the RX HPF (low-cut) and LPF (high-cut) edges in Hz for the current mode; 0 = Through. Snaps to the radio's 100 Hz steps (CI-V 1A 05).</summary>
        Task SetRxFilterAsync(RadioVfo vfo, int hpfHz, int lpfHz, CancellationToken cancellationToken = default);

        // -- RX Tone Control: Bass/Treble (CI-V 1A 05) -------------------------
        // The other half of the same SET > Tone Control > RX menu group: a bass
        // and a treble shelf, each −5…+5 with 0 flat. Narrower coverage than the
        // HPF/LPF pair above — the radio has these for SSB, AM and FM only, so
        // CW, RTTY and SSB-DATA report unavailable rather than a level.

        /// <summary>Read the RX Bass and Treble levels (−5…+5, 0 = flat) for the VFO's current mode (CI-V 1A 05). <c>available</c> is false in CW/RTTY/SSB-DATA or on a miss.</summary>
        Task<(bool available, int bass, int treble)> GetRxToneAsync(RadioVfo vfo, CancellationToken cancellationToken = default);

        /// <summary>Set the RX Bass and Treble levels (−5…+5, 0 = flat) for the VFO's current mode (CI-V 1A 05). Ignored when the mode has no Bass/Treble.</summary>
        Task SetRxToneAsync(RadioVfo vfo, int bass, int treble, CancellationToken cancellationToken = default);

        /// <summary>Attenuator: the IC-7300's single 20 dB pad, on/off (CI-V 11).</summary>
        Task<bool> GetAttenuatorAsync(CancellationToken cancellationToken = default);
        Task SetAttenuatorAsync(bool on, CancellationToken cancellationToken = default);

        // -- CW keyer (CI-V 17 / 14 0C / 14 09 / 14 0F / 16 47) ----------------
        // Memory-keyer send plus the keyer settings, in the operator's natural
        // units (WPM / Hz / dots / 0–1–2 break-in mode). The controller converts
        // to/from the radio's 0–255 code. Note break-in delay is in DOTS on the
        // IC-7300, not milliseconds.

        /// <summary>Key a memory message as Morse (CI-V 17). Non-sendable chars are dropped and the text capped at 30 chars; returns the cleaned text actually sent.</summary>
        Task<string> SendCwMessageAsync(string message, CancellationToken cancellationToken = default);

        /// <summary>Abort a CW message currently being keyed (CI-V 17 FF).</summary>
        Task StopCwAsync(CancellationToken cancellationToken = default);

        /// <summary>Read the keyer speed in WPM (6–48). -1 on a miss (CI-V 14 0C).</summary>
        Task<int> GetCwSpeedWpmAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the keyer speed in WPM (clamped 6–48; CI-V 14 0C).</summary>
        Task SetCwSpeedWpmAsync(int wpm, CancellationToken cancellationToken = default);

        /// <summary>Read the CW pitch/sidetone in Hz (300–900). -1 on a miss (CI-V 14 09).</summary>
        Task<int> GetCwPitchHzAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the CW pitch/sidetone in Hz (clamped 300–900; CI-V 14 09).</summary>
        Task SetCwPitchHzAsync(int hz, CancellationToken cancellationToken = default);

        /// <summary>Read the break-in delay in dots (2.0–13.0). -1 on a miss (CI-V 14 0F).</summary>
        Task<double> GetCwBreakInDelayDotsAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the break-in delay in dots (clamped 2.0–13.0; CI-V 14 0F).</summary>
        Task SetCwBreakInDelayDotsAsync(double dots, CancellationToken cancellationToken = default);

        /// <summary>Read the break-in mode: 0=OFF, 1=SEMI, 2=FULL. -1 on a miss (CI-V 16 47).</summary>
        Task<int> GetCwBreakInAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the break-in mode (0=OFF, 1=SEMI, 2=FULL; CI-V 16 47).</summary>
        Task SetCwBreakInAsync(int mode, CancellationToken cancellationToken = default);

        // -- RTTY (FSK) tones --------------------------------------------------

        /// <summary>
        /// Read the radio's RTTY mark pitch and shift width, in Hz, so the RTTY
        /// tuner can offer to match them rather than making the operator copy
        /// two menu items across by hand.
        ///
        /// <para>Paired with <see cref="SetRttyToneSettingsAsync"/>. This one
        /// was read-only at first, on the reasoning that the radio is the
        /// authority and a receive-side tuning aid should follow it rather than
        /// move the radio's own decoder and FSK transmit tones. Colin asked for
        /// the other direction on 2026-09-24 and that is his call to make: an
        /// operator who has set the tuner to the shift they can actually hear
        /// expects the radio to agree, and having to key the same number into a
        /// front-panel menu afterwards is the hand-copying this feature existed
        /// to remove.</para>
        ///
        /// <para>Null when the radio cannot be asked - not connected, or it did
        /// not answer. See <see cref="RttyToneSettings"/> for the two caveats
        /// that come with the answer.</para>
        /// </summary>
        Task<RttyToneSettings?> GetRttyToneSettingsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Put the RTTY tuner's mark pitch and shift width into the radio's own
        /// SET menu, so the two agree without the operator keying the numbers in
        /// twice.
        ///
        /// <para><b>This writes a transmit setting.</b> The same two menu items
        /// govern the radio's FSK transmit tones, not just its decoder, so a
        /// station that keys FSK from this radio will send on whatever is
        /// written here. That is understood and intended; it is not a reason to
        /// quietly skip the write.</para>
        ///
        /// <para>Takes Hz and maps to the radio's codes internally - the same
        /// way round as <c>SetIfFilterWidthHzAsync</c>, and for the same reason:
        /// which rungs exist is a fact about the radio and belongs below this
        /// line. The result says what was taken; a value with no rung comes back
        /// null rather than snapped to a neighbour, because silently moving an
        /// operator's shift by 25 Hz is worse than telling them it will not
        /// fit.</para>
        /// </summary>
        Task<RttyToneWrite> SetRttyToneSettingsAsync(int markHz, int shiftHz, CancellationToken cancellationToken = default);

        // -- TX audio chain: mic, speech compressor, monitor (CI-V 14 / 16) ----
        // Percentages, not raw 0–255: these are the units the sliders and the
        // radio's own menus use, and the controller does the 0–255 scaling. The
        // compressor level is the exception the IC-7300 forces on us — its
        // 0000–0255 wire range shows on the panel as 0–10, so the percentage
        // here is of full scale, not the panel number.

        /// <summary>Read microphone gain as 0–100 %. -1 on a miss (CI-V 14 0B).</summary>
        Task<int> GetMicGainPercentAsync(CancellationToken cancellationToken = default);

        /// <summary>Set microphone gain as 0–100 % (CI-V 14 0B, scaled to 0–255).</summary>
        Task SetMicGainPercentAsync(int percent, CancellationToken cancellationToken = default);

        /// <summary>Read the speech-compressor on/off state (CI-V 16 44).</summary>
        Task<bool> GetSpeechCompressorAsync(CancellationToken cancellationToken = default);

        /// <summary>Turn the speech compressor on or off (CI-V 16 44).</summary>
        Task SetSpeechCompressorAsync(bool on, CancellationToken cancellationToken = default);

        /// <summary>Read the speech-compressor level as 0–100 % of full scale. -1 on a miss (CI-V 14 0E).</summary>
        Task<int> GetCompressorLevelPercentAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the speech-compressor level as 0–100 % of full scale (CI-V 14 0E).</summary>
        Task SetCompressorLevelPercentAsync(int percent, CancellationToken cancellationToken = default);

        /// <summary>Read the TX monitor on/off state (CI-V 16 45).</summary>
        Task<bool> GetMonitorAsync(CancellationToken cancellationToken = default);

        /// <summary>Turn the TX monitor on or off (CI-V 16 45).</summary>
        Task SetMonitorAsync(bool on, CancellationToken cancellationToken = default);

        /// <summary>Read the monitor audio level as 0–100 %. -1 on a miss (CI-V 14 15).</summary>
        Task<int> GetMonitorLevelPercentAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the monitor audio level as 0–100 % (CI-V 14 15).</summary>
        Task SetMonitorLevelPercentAsync(int percent, CancellationToken cancellationToken = default);

        // -- VOX (CI-V 16 46 / 14 16 / 14 17 / 1A 05 02 67) --------------------
        // Sensitivity and ANTI-VOX are percentages; the delay is in
        // MILLISECONDS at the seam because that is what an operator sets, but
        // the radio stores 0.1 s steps up to 2.0 s, so the controller rounds and
        // clamps. Note ANTI-VOX runs the other way to sensitivity: a HIGHER
        // value makes VOX LESS likely to trip on receiver audio.

        /// <summary>Read the VOX on/off state (CI-V 16 46).</summary>
        Task<bool> GetVoxAsync(CancellationToken cancellationToken = default);

        /// <summary>Turn VOX on or off (CI-V 16 46).</summary>
        Task SetVoxAsync(bool on, CancellationToken cancellationToken = default);

        /// <summary>Read VOX sensitivity as 0–100 %. -1 on a miss (CI-V 14 16).</summary>
        Task<int> GetVoxGainPercentAsync(CancellationToken cancellationToken = default);

        /// <summary>Set VOX sensitivity as 0–100 % (CI-V 14 16).</summary>
        Task SetVoxGainPercentAsync(int percent, CancellationToken cancellationToken = default);

        /// <summary>Read ANTI-VOX as 0–100 %; higher = less sensitive. -1 on a miss (CI-V 14 17).</summary>
        Task<int> GetAntiVoxPercentAsync(CancellationToken cancellationToken = default);

        /// <summary>Set ANTI-VOX as 0–100 %; higher = less sensitive (CI-V 14 17).</summary>
        Task SetAntiVoxPercentAsync(int percent, CancellationToken cancellationToken = default);

        /// <summary>Read the VOX hang delay in ms (0–2000, 100 ms steps). -1 on a miss (CI-V 1A 05 02 67).</summary>
        Task<int> GetVoxDelayMsAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the VOX hang delay in ms; rounded to the radio's 100 ms steps and clamped to 0–2000 (CI-V 1A 05 02 67).</summary>
        Task SetVoxDelayMsAsync(int ms, CancellationToken cancellationToken = default);

        // -- APF: Audio Peak Filter (CI-V 16 32) -------------------------------
        // CW only, and not a simple on/off — OFF is one of four positions, the
        // other three being the filter width. The audible width of each position
        // depends on the APF TYPE menu setting (SHARP: 320/160/80 Hz, SOFT:
        // wider), which IWC does not change.

        /// <summary>Read the APF setting: 0=OFF, 1=WIDE, 2=MID, 3=NAR. -1 on a miss (CI-V 16 32).</summary>
        Task<int> GetApfAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the APF: 0=OFF, 1=WIDE, 2=MID, 3=NAR. Values outside 0–3 are ignored (CI-V 16 32).</summary>
        Task SetApfAsync(int setting, CancellationToken cancellationToken = default);

        // -- RIT / ΔTX (CI-V 21) -----------------------------------------------
        // The IC-7300's receive-incremental-tuning offset, which is what the
        // app's "clarifier" controls drive. One offset serves both RIT and ΔTX,
        // exactly as on the radio's own screen — turning ΔTX on makes the same
        // offset apply to transmit. Offset is in Hz, ±9990, in 10 Hz steps.

        /// <summary>Read the RIT offset in Hz (±9990). Returns 0 on a miss (CI-V 21 00).</summary>
        Task<int> GetRitOffsetHzAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the RIT offset in Hz, clamped to ±9990 and rounded to 10 Hz (CI-V 21 00).</summary>
        Task SetRitOffsetHzAsync(int hz, CancellationToken cancellationToken = default);

        /// <summary>Read whether RIT is on (CI-V 21 01).</summary>
        Task<bool> GetRitEnabledAsync(CancellationToken cancellationToken = default);

        /// <summary>Turn RIT on or off (CI-V 21 01).</summary>
        Task SetRitEnabledAsync(bool on, CancellationToken cancellationToken = default);

        /// <summary>Read whether ΔTX is on — the RIT offset also applied to transmit (CI-V 21 02).</summary>
        Task<bool> GetDeltaTxEnabledAsync(CancellationToken cancellationToken = default);

        /// <summary>Turn ΔTX on or off (CI-V 21 02).</summary>
        Task SetDeltaTxEnabledAsync(bool on, CancellationToken cancellationToken = default);

        // -- FM repeater tone (CI-V 16 42 / 16 43 / 1B 00 / 1B 01) -------------
        // Sub-audible tone for FM repeater access. "Tone" is the transmitted
        // CTCSS tone; "tone squelch" (TSQL) additionally gates the receiver on
        // the same tone. Each has its own frequency, in tenths of a Hz at the
        // seam so 88.5 Hz is 885 — the standard CTCSS set is not integral.

        /// <summary>Read whether the repeater tone is on (CI-V 16 42).</summary>
        Task<bool> GetRepeaterToneAsync(CancellationToken cancellationToken = default);

        /// <summary>Turn the repeater tone on or off (CI-V 16 42).</summary>
        Task SetRepeaterToneAsync(bool on, CancellationToken cancellationToken = default);

        /// <summary>Read whether tone squelch (TSQL) is on (CI-V 16 43).</summary>
        Task<bool> GetToneSquelchAsync(CancellationToken cancellationToken = default);

        /// <summary>Turn tone squelch (TSQL) on or off (CI-V 16 43).</summary>
        Task SetToneSquelchAsync(bool on, CancellationToken cancellationToken = default);

        /// <summary>Read the repeater tone frequency in TENTHS of a Hz (885 = 88.5 Hz). -1 on a miss (CI-V 1B 00).</summary>
        Task<int> GetRepeaterToneTenthsHzAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the repeater tone frequency in TENTHS of a Hz (885 = 88.5 Hz; CI-V 1B 00).</summary>
        Task SetRepeaterToneTenthsHzAsync(int tenthsHz, CancellationToken cancellationToken = default);

        /// <summary>Read the tone-squelch (TSQL) frequency in TENTHS of a Hz. -1 on a miss (CI-V 1B 01).</summary>
        Task<int> GetToneSquelchTenthsHzAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the tone-squelch (TSQL) frequency in TENTHS of a Hz (CI-V 1B 01).</summary>
        Task SetToneSquelchTenthsHzAsync(int tenthsHz, CancellationToken cancellationToken = default);

        /// <summary>Read the FM split (repeater) offset in Hz for the current band. -1 on a miss (CI-V 1A 05 00 34 / 00 35).</summary>
        Task<int> GetFmSplitOffsetHzAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the FM split (repeater) offset in Hz for the current band; the controller picks the HF or 50 MHz menu item (CI-V 1A 05 00 34 / 00 35).</summary>
        Task SetFmSplitOffsetHzAsync(int hz, CancellationToken cancellationToken = default);

        // -- VFO / split (Phase 3 block 5) --------------------------------------
        // GetFrequencyHzAsync / SetFrequencyHzAsync / GetModeAsync / SetModeAsync
        // above already take a RadioVfo and, from block 5, address each VFO
        // independently (CI-V 25/26). The members below add the operations that
        // have no per-VFO frequency/mode equivalent.

        /// <summary>Make <paramref name="vfo"/> the operating (selected) VFO (CI-V 07 00/01). False if the radio didn't accept it.</summary>
        Task<bool> SelectVfoAsync(RadioVfo vfo, CancellationToken cancellationToken = default);

        /// <summary>Exchange the contents of VFO A and VFO B; the selected VFO stays selected (CI-V 07 B0).</summary>
        Task ExchangeVfosAsync(CancellationToken cancellationToken = default);

        /// <summary>Make both VFOs equal — Icom "equalize" (CI-V 07 A0).</summary>
        Task<bool> EqualizeVfosAsync(CancellationToken cancellationToken = default);

        /// <summary>Read split state — true when transmitting on the other VFO (CI-V 0F).</summary>
        Task<bool> GetSplitAsync(CancellationToken cancellationToken = default);

        /// <summary>Turn split on or off (CI-V 0F 01/00).</summary>
        Task SetSplitAsync(bool on, CancellationToken cancellationToken = default);

        /// <summary>
        /// Set the radio's repeater duplex: the offset (CI-V 0D), then simplex, DUP−
        /// or DUP+ (0F 10/11/12) by the sign. False on a radio without duplex, or
        /// if the radio refused.
        /// </summary>
        Task<bool> SetDuplexAsync(int signedOffsetHz, CancellationToken cancellationToken = default);

        // -- Twin PBT (Digital Passband Tuning, CI-V 14 07 / 14 08) -------------
        // A single receiver-wide passband adjustment (the IC-7300 has one
        // receiver, so no per-VFO addressing). Each edge is a 0–255 shift with
        // 128 as centre (no shift): the inner shift (PBT1) and the outer shift
        // (PBT2). Narrowing both toward opposite ends tightens the passband,
        // giving independent control of the low and high edges — the IC-7300's
        // equivalent of the Yaesu LCUT/HCUT audio filter.

        /// <summary>Read the PBT inner (PBT1) shift as a 0–255 value, 128=centre. -1 on a miss.</summary>
        Task<int> GetPbtInnerAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the PBT inner (PBT1) shift (0–255, 128=centre).</summary>
        Task SetPbtInnerAsync(int value, CancellationToken cancellationToken = default);

        /// <summary>Read the PBT outer (PBT2) shift as a 0–255 value, 128=centre. -1 on a miss.</summary>
        Task<int> GetPbtOuterAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the PBT outer (PBT2) shift (0–255, 128=centre).</summary>
        Task SetPbtOuterAsync(int value, CancellationToken cancellationToken = default);

        // -- Spectrum scope span (Phase 3 block 6, CI-V 27 15) -----------------

        /// <summary>
        /// Set the scope span (Center mode). <paramref name="spanHz"/> is the radio
        /// SPAN ± half-width in Hz: 2500, 5000, 10000, 25000, 50000, 100000,
        /// 250000 or 500000. The displayed full width is twice this.
        /// </summary>
        Task SetScopeSpanAsync(int spanHz, CancellationToken cancellationToken = default);

        /// <summary>
        /// Set the scope mode (CI-V 27 14): Center or Fixed. Center keeps the
        /// sweep centred on the operating frequency — the assumption the web
        /// SpectrumPanel's axis is built on — so <paramref name="center"/> = true
        /// is the aligned mode; false selects Fixed. Retried until acknowledged.
        /// </summary>
        Task SetScopeModeAsync(bool center, CancellationToken cancellationToken = default);

        /// <summary>True when the radio's scope has a sweep speed to set.</summary>
        bool HasScopeSpeed { get; }

        /// <summary>
        /// The scope's sweep speed (CI-V 27 1A): 0 FAST, 1 MID, 2 SLOW, or -1 if
        /// the radio didn't say. Asked of the radio at most every two seconds,
        /// however many pages ask.
        /// </summary>
        Task<int> GetScopeSpeedAsync(CancellationToken cancellationToken = default);

        /// <summary>Set the scope's sweep speed. False if the radio didn't accept it.</summary>
        Task<bool> SetScopeSpeedAsync(int speed, CancellationToken cancellationToken = default);

        /// <summary>
        /// Turn the spectrum scope and its waveform-to-controller output on or off
        /// (CI-V 27 10 / 27 11). Off stops the radio streaming 27 00 frames, so the
        /// web spectrum goes quiet. A manual off is remembered so a reconnect
        /// doesn't switch the scope back on. Also the operator's control for
        /// testing whether the scope stream is the source of receiver noise.
        /// </summary>
        Task SetScopeEnabledAsync(bool enabled, CancellationToken cancellationToken = default);

        /// <summary>
        /// Set the pseudo-dual watch panel's crop half-width in Hz (Phase 5,
        /// "ZoomIn" span mode). This is a display-only crop of the single physical
        /// sweep around the watch VFO — it emits no CI-V and never affects the
        /// primary panel or the real scope. <paramref name="halfHz"/> uses the same
        /// ± half-width values as <see cref="SetScopeSpanAsync"/>; 0 (or a value
        /// wider than the available sweep) means "auto" — the widest crop that fits.
        /// </summary>
        Task SetWatchCropSpanAsync(int halfHz, CancellationToken cancellationToken = default);

        // -- Power on/off (Phase 3 block 7, CI-V command 18) -------------------

        /// <summary>
        /// Turn the transceiver on or off (CI-V 18 01 / 18 00). Power-ON prepends
        /// the baud-dependent 0xFE wake-up preamble the asleep CI-V circuit needs.
        /// Caveat: over the IC-7300's USB CI-V the serial port is powered by the
        /// radio, so a full power-OFF drops the port entirely and remote power-ON
        /// only works over a separately-powered CI-V remote-jack link.
        /// Returns why the command could not be sent, or null if it was.
        /// </summary>
        Task<string?> SetPowerAsync(bool on, CancellationToken cancellationToken = default);

        // -- Radio memory channels (CI-V 1A 00) --------------------------------
        // The transceiver's own 99 internal memory channels, read/written as
        // whole-channel content so the operating VFO is never disturbed. These
        // back the Memories page's "Import from Radio" / "Export to Radio"
        // buttons; the app's own memory list is a separate store. Memory
        // read/write does not transmit.

        /// <summary>Read the full content of memory channel <paramref name="channel"/> (1–99) via CI-V 1A 00. Returns a channel flagged <see cref="RadioMemoryChannel.IsEmpty"/> when blank, or null on a transaction miss.</summary>
        Task<RadioMemoryChannel?> ReadMemoryChannelAsync(int channel, CancellationToken cancellationToken = default);

        /// <summary>Put the radio in memory mode (CI-V bare 08) or back in VFO mode (bare 07). Returns false if not acknowledged.</summary>
        Task<bool> SetMemoryModeAsync(bool memory, CancellationToken cancellationToken = default);

        /// <summary>Select one of the radio's memory channels in memory mode (CI-V 08 00 cc; on the IC-7100 the bank first, 08 A0 0b). Numbered as <see cref="ReadMemoryChannelAsync"/>. Returns false if not acknowledged.</summary>
        Task<bool> SelectMemoryChannelAsync(int channel, CancellationToken cancellationToken = default);

        /// <summary>Select memory bank 1–5 (A–E) on a radio with banks (CI-V 08 A0 0b). Returns false if not acknowledged.</summary>
        Task<bool> SelectMemoryBankAsync(int bank, CancellationToken cancellationToken = default);

        /// <summary>Start or stop one of the radio's own scans, or set scan resume (CI-V 0E). Returns false if not acknowledged.</summary>
        Task<bool> RadioScanAsync(RadioScanAction action, CancellationToken cancellationToken = default);

        /// <summary>Send one CI-V 0E sub-command (scan start, stop, ΔF span or resume). Returns false if not acknowledged.</summary>
        Task<bool> RadioScanCodeAsync(byte sub, CancellationToken cancellationToken = default);

        /// <summary>Write the full content of a memory channel via CI-V 1A 00. Returns false if the write was not acknowledged.</summary>
        Task<bool> WriteMemoryChannelAsync(RadioMemoryChannel memory, CancellationToken cancellationToken = default);

        /// <summary>Clear (blank) memory channel <paramref name="channel"/> (1–99) via CI-V 1A 00 … FF. Returns false if not acknowledged.</summary>
        Task<bool> ClearMemoryChannelAsync(int channel, CancellationToken cancellationToken = default);

        // -- Radio menu save and load (CI-V 1A 05) ------------------------------
        // The SET menu walked item by item for Settings → Radio Menu. The write
        // is only for Load and Change radio settings, which check each value
        // against the menu table first and read it back after.

        /// <summary>
        /// Read SET-menu item <paramref name="number"/> (1–9999, sent as 1A 05 hi lo
        /// in BCD) and return the data bytes that follow the item number in the
        /// reply, or null on a miss or a rejection. Default: no radio, no menu.
        /// </summary>
        Task<byte[]?> ReadMenuItemAsync(int number, CancellationToken cancellationToken = default)
            => Task.FromResult<byte[]?>(null);

        /// <summary>
        /// Write SET-menu item <paramref name="number"/> as 1A 05 hi lo <paramref name="data"/>.
        /// True when the radio acknowledged (FB), false when it refused (FA),
        /// null on no reply or when <paramref name="data"/> is empty, which would
        /// be a read. Default: no radio, nothing written.
        /// </summary>
        Task<bool?> WriteMenuItemAsync(int number, byte[] data, CancellationToken cancellationToken = default)
            => Task.FromResult<bool?>(null);

        // -- Front panel save (Settings > Radio menu) ---------------------------
        // The radio menu save keeps the front panel settings too: about thirty
        // knobs and buttons (RF GAIN, NB, AGC, PREAMP, MIC GAIN and so on), each
        // read and set as the radio's own raw value. Only commands in
        // RadioMenu.RadioKnobs' tables are sent; anything else (VOX on, PTT)
        // is refused, so this can never transmit.

        /// <summary>
        /// Read one front panel setting: 14 &lt;sub&gt; (a 0–255 level),
        /// 16 &lt;sub&gt; (a function code) or 11 (the attenuator byte). -1 if
        /// the radio does not answer or the command is not a front panel one.
        /// </summary>
        Task<int> ReadPanelSettingAsync(byte command, byte sub, CancellationToken cancellationToken = default)
            => Task.FromResult(-1);

        /// <summary>
        /// Set one front panel setting (see <see cref="ReadPanelSettingAsync"/>).
        /// True if the radio acknowledged it; false if it did not, or the
        /// command is not a front panel one.
        /// </summary>
        Task<bool> WritePanelSettingAsync(byte command, byte sub, int value, CancellationToken cancellationToken = default)
            => Task.FromResult(false);

        // -- Raw command escape hatch ------------------------------------------
        // Every other member above is semantic by design. This one is not, and
        // it exists for exactly one caller: user-defined voice macros (Settings →
        // Voice Control → Custom Commands), which are a data-driven extension
        // point — the user names a command the app has no intent for and IWC
        // sends it. Giving that a home on the seam keeps the rule intact that
        // only the concrete controller builds frames and touches the port: the
        // caller supplies a command body, never a framed, addressed message.
        // The operator's CAT buttons use it too, after CatButtonCommands has passed
        // the command. Nothing else should; add a semantic member instead.

        /// <summary>
        /// Send one raw command body — command byte, optional sub-command byte,
        /// then data — and report whether the radio acknowledged it. The
        /// controller adds its own framing and address. Returns false on a
        /// rejection, a timeout, or an empty body.
        /// </summary>
        Task<bool> SendRawCommandAsync(IReadOnlyList<byte> commandBody, CancellationToken cancellationToken = default);

        /// <summary>
        /// Plays Voice TX memory T1-T8 (CI-V 28 00 0n), which TRANSMITS it, or
        /// stops playback with channel 0 (28 00 00). Only the Voice Keyer page
        /// calls this, from the operator's button press; it checks the mode
        /// first. Returns whether the radio acknowledged it.
        /// </summary>
        Task<bool> PlayVoiceMemoryAsync(int channel, CancellationToken cancellationToken = default);

        /// <summary>
        /// Band-scope health for the About page's diagnostics block. "No spectrum"
        /// bug reports are unanswerable without it — whether the scope is switched
        /// on, whether sweeps are arriving at all, and how many are being dropped
        /// separate three completely different faults. Default: a controller with
        /// no scope has nothing to report.
        /// </summary>
        ScopeDiagnostics GetScopeDiagnostics() => new(false, 0, 0, null, null);

        /// <summary>
        /// Look for a radio on the PC's serial ports without knowing which port
        /// or rate it is on: the "Find my radio" button in Settings (issue #43).
        /// Reports where one answered so the operator can save that; it never
        /// changes settings itself. A controller that is already connected
        /// reports the live link rather than probing under itself. Default: a
        /// controller with no hardware has nothing to look for.
        /// </summary>
        Task<RadioDiscovery> FindRadioAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new RadioDiscovery(false, null, 0, null, Array.Empty<string>(), Array.Empty<string>()));
    }

    /// <summary>
    /// Result of <see cref="IRadioController.FindRadioAsync"/>.
    /// </summary>
    /// <param name="Found">A radio answered.</param>
    /// <param name="Port">The serial port it answered on, in Settings' spelling ("COM3").</param>
    /// <param name="Baud">The rate it answered at.</param>
    /// <param name="Model">The Settings <c>RadioModel</c> value for what answered ("IC-7300", "IC-7300MK2").</param>
    /// <param name="PortsProbed">Ports that were opened and stayed silent — or, when found, the ones tried before it.</param>
    /// <param name="PortsBusy">Ports another program (or this one) holds open, so they could not be tried.</param>
    public record RadioDiscovery(
        bool Found,
        string? Port,
        int Baud,
        string? Model,
        IReadOnlyList<string> PortsProbed,
        IReadOnlyList<string> PortsBusy);

    /// <summary>
    /// Snapshot of the band scope's state, for diagnostics only.
    /// </summary>
    /// <param name="Enabled">False once the operator has switched the scope off.</param>
    /// <param name="SweepsCompleted">Fully-assembled sweeps since app start.</param>
    /// <param name="SweepsDiscarded">Sweeps dropped on a lost or out-of-order segment.</param>
    /// <param name="SecondsSinceLastSweep">Null when no sweep has ever arrived.</param>
    /// <param name="SweepsPerSecond">
    /// Measured delivery rate over the last completed sampling window, or null
    /// when the scope is not currently streaming. This is the number that says
    /// whether the trace can resolve CW: it is the transport's rate, not the
    /// radio's — the radio's own display is unaffected by it. ~4/s over USB on
    /// an IC-7300 MkII, because the radio dribbles each sweep out as 11 CI-V
    /// segments about 21 ms apart; the [LAN] port sends a sweep in one frame
    /// and measures ~30/s. Worth showing rather than logging, because "why is
    /// my waterfall smoother on the radio's own screen" is a recurring
    /// question and this answers it with a number.
    /// </param>
    /// <param name="BlockedReason">
    /// Why the radio will not stream, when it has explicitly refused the
    /// waveform-output command, else null. The operator-facing sentence, not a
    /// code — it is printed verbatim.
    ///
    /// This is here because leaving it out cost a bug report. The original
    /// IC-7300 refuses the command below 115200 baud, and the app knew that,
    /// knew the radio menu to change and knew what to change it to — but none of
    /// it reached the About block the manual asks users to paste, which could
    /// only say "no sweep has ever arrived". That reads as a mystery, and
    /// produced one (GitHub #47, and #2 before it). A refusal outranks the
    /// counters: with no sweep ever assembled they are all zero and say nothing,
    /// while this says exactly what to do.
    /// </param>
    /// <param name="NoScope">
    /// The connected radio has no spectrum scope, so there is nothing to switch on.
    /// </param>
    public record ScopeDiagnostics(
        bool Enabled,
        long SweepsCompleted,
        long SweepsDiscarded,
        double? SecondsSinceLastSweep,
        double? SweepsPerSecond,
        string? BlockedReason = null,
        bool NoScope = false);
}
