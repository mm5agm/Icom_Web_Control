using System;
using System.Collections.Generic;

namespace Icom_Web_Control.Services.Civ
{
    /// <summary>
    /// What one radio model is, and which CI-V frames IWC may send it.
    ///
    /// IWC's CI-V code was written for the IC-7300 family. A model whose command
    /// table differs gets an allow-list, written from that radio's manual. A frame
    /// not on the list is never sent, so 7300 bytes cannot change the wrong setting
    /// on another radio. That matters most for 1A 05: the item numbers are different
    /// on every model, and a radio accepts an item number it reads differently.
    /// </summary>
    /// <summary>
    /// A radio's MOD input items: DATA OFF MOD and DATA MOD, and the choices
    /// each takes, indexed by the value the radio stores (00, 01, ...).
    /// </summary>
    public sealed record ModInputItems(int DataOffItem, int DataItem, IReadOnlyList<string> Choices);

    public sealed class RadioProfile
    {
        private readonly IReadOnlyDictionary<byte, CommandRule>? _allowed;
        private readonly IReadOnlySet<int> _menuItems;

        private RadioProfile(string model, byte civAddress, byte attenuatorOn, bool hasScope,
            RadioFrequencies frequencies, IReadOnlyDictionary<byte, CommandRule>? allowed,
            IReadOnlySet<int>? menuItems = null)
        {
            Model = model;
            CivAddress = civAddress;
            AttenuatorOn = attenuatorOn;
            HasScope = hasScope;
            Frequencies = frequencies;
            _allowed = allowed;
            _menuItems = menuItems ?? new HashSet<int>();
        }

        public string Model { get; }

        /// <summary>
        /// The radio's default CI-V address, which is the ID byte its 19 00 reply
        /// gives. A radio whose address has been changed from the default identifies
        /// by the new one, so it is not recognised as this model.
        /// </summary>
        public byte CivAddress { get; }

        /// <summary>The data byte for attenuator on, which is its size in dB as BCD: 20 dB is 0x20.</summary>
        public byte AttenuatorOn { get; }

        /// <summary>Whether the radio has a spectrum scope it can send over CI-V.</summary>
        public bool HasScope { get; }

        /// <summary>What the radio tunes and transmits on, and the bands and modes it adds to the HF set.</summary>
        public RadioFrequencies Frequencies { get; }

        /// <summary>The name and model number Hamlib knows this radio by, for rigctld clients.</summary>
        public (string Name, int Id) Hamlib => Model switch
        {
            "IC-7100" => ("IC-7100", 3070),
            "IC-9700" => ("IC-9700", 3081),
            _ => ("IC-7300", 3073),
        };

        /// <summary>
        /// True for a radio with a Main and a Sub band (the IC-9700). IWC drives
        /// only the Main band: it selects Main at connect, and reads Main's scope.
        /// </summary>
        public bool HasSubBand => Model == "IC-9700";

        /// <summary>True for a radio with a LAN socket and Icom's network control.</summary>
        public bool HasNetwork => Model is "IC-7300MK2" or "IC-9700";

        /// <summary>
        /// True for a model whose transmit commands have never reached a real radio
        /// (the "under test" ones). IWC sends it no frame that transmits: no PTT on
        /// (1C 00 01), no tuner tune (1C 01 02), no CW text (17, except 17 FF which
        /// stops keying). PTT off and the reads still go, so IWC can always let go.
        /// Paddle keying by DTR is refused too (CwKeyingService). Lift it per model
        /// once a tester has confirmed receive on a real radio. The IC-9700's was
        /// lifted in v1.7.0-pre9 after a tester confirmed receive (IWC #137).
        /// </summary>
        public bool TransmitBlocked => Model is "IC-7100";

        /// <summary>True when the model named here is <see cref="TransmitBlocked"/>.</summary>
        public static bool TransmitBlockedFor(string? model) => ForModel(model)?.TransmitBlocked == true;

        /// <summary>
        /// True when this frame body (from the command byte, without FD) makes the
        /// radio transmit: PTT on, a tuner tune cycle, CW text to send, or a
        /// voice memory to play. VOX on counts too: sound in the room can then key it.
        /// </summary>
        public static bool IsTransmitBody(ReadOnlySpan<byte> body)
        {
            if (body.Length == 0) return false;
            if (body[0] == CivProtocol.CmdCwSend)
                return !(body.Length == 2 && body[1] == CivProtocol.CwStop) && body.Length > 1;
            if (body[0] == CivProtocol.CmdTransmit && body.Length >= 3)
            {
                if (body[1] == CivProtocol.SubTxStatus) return body[2] != 0x00;
                if (body[1] == CivProtocol.SubTuner) return body[2] == CivProtocol.TunerTune;
            }
            if (body.Length >= 3 && body[0] == 0x28 && body[1] == 0x00) return body[2] != 0x00;   // 28 00 00 stops it
            if (body.Length >= 3 && body[0] == 0x16 && body[1] == 0x46) return body[2] != 0x00;   // VOX
            return false;
        }

        /// <summary>
        /// The 1A 05 items that let the USB port's DTR and RTS lines transmit or key
        /// the radio, each OFF when it reads 00. From each radio's own manual. The
        /// IC-7100's manual lists no such item, so there is nothing to read on it.
        /// </summary>
        public IReadOnlyList<(int Item, string Name)> UsbLineItems => Model switch
        {
            "IC-7300MK2" => new[] { (96, "USB SEND"), (97, "USB Keying (CW)"), (98, "USB Keying (RTTY)") },
            "IC-7300" => new[] { (78, "USB SEND"), (79, "USB Keying (CW)"), (80, "USB Keying (RTTY)") },
            "IC-9700" => new[] { (120, "USB SEND"), (121, "USB Keying (CW)"), (122, "USB Keying (RTTY)") },
            _ => Array.Empty<(int, string)>(),
        };

        /// <summary>
        /// The two 1A 05 items that choose where transmit audio comes from: DATA OFF
        /// MOD (used outside the data modes) and DATA MOD (in them), and the choices
        /// in the order the radio numbers them, 00 first. From each radio's own
        /// manual: the MkII and the IC-9700 have the same six choices in a different
        /// order, and the original IC-7300 has no LAN. Null for a radio with no
        /// mapped items (IWC #144). Changing them never keys the radio.
        /// </summary>
        public ModInputItems? ModInput => Model switch
        {
            "IC-7300MK2" => new(84, 85, new[] { "MIC", "USB", "ACC", "MIC,USB", "MIC,ACC", "LAN" }),
            "IC-7300" => new(66, 67, new[] { "MIC", "ACC", "MIC,ACC", "USB", "MIC,USB" }),
            "IC-9700" => new(115, 116, new[] { "MIC", "ACC", "MIC,ACC", "USB", "MIC,USB", "LAN" }),
            _ => null,
        };

        /// <summary>
        /// The 1A 05 item holding the keyer's Dot/Dash Ratio (CW-KEY SET), one BCD
        /// byte 28-45 for 1:1:2.8 to 1:1:4.5. CW Send times its pieces by it. From
        /// each radio's CI-V manual; not yet read on a radio. Null where IWC has
        /// no item for it (the IC-7100's could not be found in its manual).
        /// </summary>
        public int? CwRatioItem => Model switch
        {
            "IC-7300MK2" => 221,
            "IC-7300" => 161,
            "IC-9700" => 224,
            _ => null,
        };

        /// <summary>
        /// The 1A 05 item that makes the radio stop transmitting by itself after a set
        /// time when CI-V keyed it: 00 off, 01 to 05 for 3, 5, 10, 20 or 30 minutes. IWC
        /// transmits over the network only where this is known to work. The IC-7300MK2's
        /// ("Time-Out Timer (CI-V)") was proved on a dummy load, 2026-12-27. The IC-9700
        /// has a "Time-Out Timer" at 41, but its manual describes that only for DV repeaters.
        /// </summary>
        public int? CivTimeOutTimerItem => Model == "IC-7300MK2" ? 32 : null;

        /// <summary>
        /// True where IWC may switch the radio's own TX Inhibit (16 66) on as it closes.
        /// Proved on an IC-7300MK2 and a dummy load, 2026-12-28: the mic, TRANSMIT, TUNER
        /// and VOX all stayed in receive, and switching the radio off and on cleared it, so
        /// nobody is left with a radio that won't transmit. The IC-7300 and IC-7610 manuals
        /// list the same command, but what clears it there hasn't been tried.
        /// </summary>
        public bool HasTxInhibit => Model == "IC-7300MK2";

        /// <summary>The attenuator's size. The CI-V value is the dB figure in BCD.</summary>
        public int AttenuatorDb => (AttenuatorOn >> 4) * 10 + (AttenuatorOn & 0x0F);

        /// <summary>True when the radio's scope has a sweep speed (27 1A).</summary>
        public bool HasScopeSpeed => HasScope && AllowsCommand(0x27, 0x1A);

        /// <summary>True when the radio has the CW audio peak filter (16 32).</summary>
        public bool HasApf => AllowsCommand(0x16, 0x32);

        /// <summary>How many memory banks the radio has. 0 means one plain list of 99.</summary>
        public int MemoryBanks => Model == "IC-7100" ? Ic7100MemoryCodec.Banks : 0;

        /// <summary>How many memory channels IWC can read, numbered from 1 through the banks.</summary>
        public int MemoryChannels => MemoryBanks > 0 ? MemoryBanks * Ic7100MemoryCodec.ChannelsPerBank : 99;

        /// <summary>True when IWC can read this radio's own memory channels (1A 00).</summary>
        public bool HasRadioMemories => AllowsCommand(0x1A, 0x00);

        /// <summary>True when IWC knows how to write this radio's memory channels.</summary>
        public bool CanWriteMemories => HasRadioMemories && MemoryBanks == 0;

        /// <summary>A channel's name when it has none of its own: "CH 001", or "A-01" on a radio with banks.</summary>
        public string ChannelLabel(int channel) =>
            MemoryBanks > 0 ? Ic7100MemoryCodec.Label(channel) : $"CH {channel:000}";

        /// <summary>True when IWC can switch the radio between VFO and memory mode and pick a channel (bare 07, 08).</summary>
        public bool HasMemoryMode => AllowsBare(0x07) && AllowsBare(0x08);

        /// <summary>True when IWC can start the radio's own memory and select-memory scans (0E 22, 0E 23).</summary>
        public bool HasRadioScan => AllowsCommand(0x0E, 0x22) && AllowsCommand(0x0E, 0x23) && AllowsCommand(0x0E, 0xD3);

        /// <summary>True when IWC can set the CTCSS tone frequencies (1B).</summary>
        public bool HasToneFrequency => AllowsCommand(0x1B, 0x00);

        /// <summary>
        /// True for a radio with its own repeater duplex, DUP− and DUP+ (0F 11, 12) and
        /// an offset of its own (0D). A 7300 has none: a repeater shift is split.
        /// </summary>
        public bool HasDuplex => Model == "IC-7100";

        /// <summary>True when the radio can offset its transmit frequency (21 02).</summary>
        public bool HasDeltaTx => AllowsCommand(0x21, 0x02);

        /// <summary>
        /// True when 16 02 also carries an external (mast-head) preamp, as on the
        /// IC-9700: 00 both off, 01 internal on, 02 external on, 03 both on. IWC's
        /// P.AMP key drives only the internal one (bit 0) and leaves the external
        /// one (bit 1) as the radio has it.
        /// </summary>
        public bool HasExternalPreamp => Model == "IC-9700";

        /// <summary>How many preamps the radio has on this frequency.</summary>
        public int PreampSteps(long hz) =>
            Frequencies.OnePreampFromHz > 0 && hz >= Frequencies.OnePreampFromHz ? 1 : 2;

        /// <summary>
        /// The most power on this frequency. Off the transmit bands it is the
        /// radio's highest, so the HF figure, as nothing goes out there anyway.
        /// </summary>
        public int MaxWattsAt(long hz)
        {
            int highest = 0;
            foreach (var range in Frequencies.Transmit)
            {
                if (hz >= range.LoHz && hz <= range.HiHz) return range.MaxWatts;
                highest = Math.Max(highest, range.MaxWatts);
            }
            return highest;
        }

        /// <summary>The radio's RF power level is a percentage of the most on that band.</summary>
        public int PercentFor(long hz, int watts) =>
            (int)Math.Round(watts * 100.0 / MaxWattsAt(hz), MidpointRounding.AwayFromZero);

        /// <summary>The watts a percentage of RF power level means on this frequency.</summary>
        public int WattsFor(long hz, int percent) =>
            (int)Math.Round(percent * MaxWattsAt(hz) / 100.0, MidpointRounding.AwayFromZero);

        internal bool AllowsCommand(byte command, byte sub) =>
            _allowed == null || (_allowed.TryGetValue(command, out var rule) && rule.Allows(true, sub));

        private bool AllowsBare(byte command) =>
            _allowed == null || (_allowed.TryGetValue(command, out var rule) && rule.Allows(false, 0));

        /// <summary>The lowest frequency the radio receives.</summary>
        public long MinHz => Frequencies.Receive[0].LoHz;

        /// <summary>The highest frequency the radio receives. There can be a gap below it: see <see cref="CanTune"/>.</summary>
        public long MaxHz => Frequencies.Receive[^1].HiHz;

        /// <summary>True when the radio can receive on this frequency.</summary>
        public bool CanTune(long hz)
        {
            foreach (var range in Frequencies.Receive)
                if (hz >= range.LoHz && hz <= range.HiHz)
                    return true;
            return false;
        }

        /// <summary>
        /// True when the radio has this mode. Only the modes one model adds need
        /// asking about: an IC-7300 would refuse WFM and DV, so it is never sent them.
        /// </summary>
        public bool HasMode(string mode) =>
            !RadioFrequencies.ModesOnlySomeHave.Contains(mode) || Contains(Frequencies.ExtraModes, mode);

        private static bool Contains(IReadOnlyList<string> list, string value)
        {
            foreach (var item in list)
                if (string.Equals(item, value, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        /// <summary>The MkII: IWC's reference radio, with every command available.</summary>
        public static readonly RadioProfile Ic7300Mk2 = new("IC-7300MK2", 0xB6, CivProtocol.AttOn20dB, true, RadioFrequencies.Ic7300Family, null);

        /// <summary>The original IC-7300, which takes the same commands from IWC as the MkII.</summary>
        public static readonly RadioProfile Ic7300 = new("IC-7300", 0x94, CivProtocol.AttOn20dB, true, RadioFrequencies.Ic7300Family, null);

        /// <summary>
        /// IC-9700, from its CI-V reference (IC-9700_ENG_CI-V_4). It has a Main and a
        /// Sub band; IWC drives Main only (<see cref="HasSubBand"/>). Its scope takes
        /// the 7300's commands with the Main scope selected. Its 1A 05 table differs
        /// from the 7300's, so only the MOD input items (115, 116) and the USB SEND and
        /// keying items, which IWC only reads, are allowed. Memories (1A 00) start with a band byte, a layout IWC
        /// doesn't read yet, so they are not allowed. 07 B0 swaps Main and Sub on
        /// this radio, not VFO A and B, so it is left out. No APF (16 32), no delta
        /// TX (21 02), no tuner (1C 01), no voice keyer frames (28) until tested.
        /// </summary>
        public static readonly RadioProfile Ic9700 = new("IC-9700", 0xA2, 0x10, true, RadioFrequencies.Ic9700,
            new Dictionary<byte, CommandRule>
            {
                [0x03] = CommandRule.Any,                                   // read frequency
                [0x04] = CommandRule.Any,                                   // read mode
                [0x05] = CommandRule.Any,                                   // set frequency
                [0x06] = CommandRule.Any,                                   // set mode
                [0x07] = CommandRule.Subs(0x00, 0x01, 0xA0, 0xD0),          // VFO A, B, A=B, select Main band
                [0x0F] = CommandRule.ReadOrSubs(0x00, 0x01),                // split
                [0x11] = CommandRule.ReadOrSubs(0x00, 0x10),                // attenuator: off, 10 dB
                [0x14] = CommandRule.Subs(0x01, 0x02, 0x03, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C,
                                          0x0D, 0x0E, 0x0F, 0x12, 0x15, 0x16, 0x17),   // levels
                [0x15] = CommandRule.Subs(0x01, 0x02, 0x05, 0x07, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16), // meters
                [0x16] = CommandRule.Subs(0x02, 0x12, 0x22, 0x40, 0x41, 0x42, 0x43, 0x44, 0x45,
                                          0x46, 0x47, 0x48, 0x4F, 0x50, 0x56, 0x57, 0x58), // functions (no APF, 32)
                [0x17] = CommandRule.Any,                                   // CW send
                [0x18] = CommandRule.Subs(0x00, 0x01),                      // power off, on
                [0x19] = CommandRule.Subs(0x00),                            // read ID
                [0x1A] = CommandRule.Subs(0x03, 0x04, 0x05, 0x06),          // filter width, AGC time, menu (items below), data mode
                [0x1C] = CommandRule.Subs(0x00),                            // TX status (no tuner)
                [0x21] = CommandRule.Subs(0x00, 0x01),                      // RIT (no delta TX, 02)
                [0x25] = CommandRule.Any,                                   // VFO frequency
                [0x26] = CommandRule.Any,                                   // VFO mode
                [0x27] = CommandRule.Subs(0x00, 0x10, 0x11, 0x12, 0x14, 0x15, 0x1A), // scope: data, on, output, Main/Sub, mode, span, speed
            },
            new HashSet<int> { 115, 116, 120, 121, 122, 224 });

        /// <summary>
        /// IC-7100, from section 20 of its manual. It has no scope commands (27) and
        /// no voice keyer (28). Its whole 1A 05 table differs from the 7300's, so no
        /// item is allowed until it has been mapped; features that use one read as
        /// unavailable. Memories (1A 00) have their own layout: they can be read, and
        /// Allows refuses any 1A 00 frame that could write or clear one.
        /// </summary>
        public static readonly RadioProfile Ic7100 = new("IC-7100", 0x88, 0x12, false, RadioFrequencies.Ic7100,
            new Dictionary<byte, CommandRule>
            {
                [0x03] = CommandRule.Any,                                   // read frequency
                [0x04] = CommandRule.Any,                                   // read mode
                [0x05] = CommandRule.Any,                                   // set frequency
                [0x06] = CommandRule.Any,                                   // set mode
                [0x07] = CommandRule.ReadOrSubs(0x00, 0x01, 0xA0, 0xB0),    // VFO mode, VFO A, B, A=B, A/B
                [0x08] = CommandRule.Any,                                   // memory mode, channel, bank (A0 01-05)
                [0x0E] = CommandRule.Subs(0x00, 0x02, 0x03, 0x12, 0x13, 0x22, 0x23, 0x24,
                                          0xA1, 0xA2, 0xA3, 0xA4, 0xA5, 0xA6, 0xA7, 0xD0, 0xD3),  // scan: stop, programmed, ΔF, fine, memory, select, mode select, ΔF spans, resume off/on
                [0x0D] = CommandRule.Any,                                   // set duplex offset
                [0x0F] = CommandRule.ReadOrSubs(0x00, 0x01, 0x10, 0x11, 0x12),  // split; simplex, DUP−, DUP+
                [0x11] = CommandRule.ReadOrSubs(0x00, 0x12),                // attenuator: off, 12 dB
                [0x14] = CommandRule.Subs(0x01, 0x02, 0x03, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C,
                                          0x0D, 0x0E, 0x0F, 0x12, 0x15, 0x16, 0x17),   // levels
                [0x15] = CommandRule.Subs(0x01, 0x02, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16),   // squelch open, meters
                [0x16] = CommandRule.Subs(0x02, 0x12, 0x22, 0x40, 0x41, 0x42, 0x43, 0x44, 0x45,
                                          0x46, 0x47, 0x48, 0x56, 0x57),               // functions (no APF, 32)
                [0x17] = CommandRule.Any,                                   // CW send
                [0x18] = CommandRule.Subs(0x00, 0x01),                      // power off, on
                [0x19] = CommandRule.Subs(0x00),                            // read ID
                [0x1A] = CommandRule.Subs(0x00, 0x03, 0x04, 0x06),          // memory read, filter width, AGC time, data mode
                [0x1B] = CommandRule.Subs(0x00, 0x01),                      // repeater and TSQL tone
                [0x1C] = CommandRule.Subs(0x00, 0x01),                      // TX status, tuner
                [0x21] = CommandRule.Subs(0x00, 0x01),                      // RIT (no delta TX, 02)
                [0x25] = CommandRule.Any,                                   // VFO frequency
                [0x26] = CommandRule.Any,                                   // VFO mode
            });

        private static readonly RadioProfile[] Known = { Ic7300Mk2, Ic7300, Ic7100, Ic9700 };

        /// <summary>The profile for a model name, or null for a radio IWC has no table for.</summary>
        public static RadioProfile? ForModel(string? model)
        {
            foreach (var profile in Known)
                if (string.Equals(profile.Model, model, StringComparison.OrdinalIgnoreCase))
                    return profile;
            return null;
        }

        /// <summary>
        /// The profile for a model name, and for anything unknown the MkII, because
        /// that is what IWC's limits have always been.
        /// </summary>
        public static RadioProfile OrDefault(string? model) => ForModel(model) ?? Ic7300Mk2;

        /// <summary>
        /// The CI-V addresses to ask directly when a radio ignores the broadcast ID
        /// request: <paramref name="preferredModel"/>'s first (the one chosen in
        /// Settings), then every other model IWC knows. An original IC-7300 has
        /// been seen ignoring 19 00 on 00 while answering at 94 (IWC #128).
        /// </summary>
        public static IReadOnlyList<byte> AddressesToTry(string? preferredModel)
        {
            var list = new List<byte>(Known.Length);
            var preferred = ForModel(preferredModel);
            if (preferred != null) list.Add(preferred.CivAddress);
            foreach (var profile in Known)
                if (!list.Contains(profile.CivAddress))
                    list.Add(profile.CivAddress);
            return list;
        }

        /// <summary>The model name for the ID byte in a radio's 19 00 reply.</summary>
        public static string ModelNameForId(byte idByte)
        {
            foreach (var profile in Known)
                if (profile.CivAddress == idByte)
                    return profile.Model;
            return $"Icom({idByte:X2})";
        }

        /// <summary>
        /// True when this whole frame (FE FE to from cmd ... FD, with any number of
        /// leading FE) may go to this radio. A model with a list refuses a frame it
        /// cannot read.
        /// </summary>
        public bool Allows(byte[] frame)
        {
            if (_allowed == null) return true;

            int preamble = 0;
            while (preamble < frame.Length && frame[preamble] == CivProtocol.Preamble) preamble++;
            int cmdAt = preamble + 2;  // past To and From
            if (preamble < 2 || cmdAt >= frame.Length - 1 || frame[^1] != CivProtocol.End) return false;
            if (TransmitBlocked && IsTransmitFrame(frame)) return false;

            if (!_allowed.TryGetValue(frame[cmdAt], out var rule)) return false;
            bool hasData = cmdAt + 1 < frame.Length - 1;
            // Memories are read-only here: only a well-formed read of one channel.
            if (!CanWriteMemories && hasData && frame[cmdAt] == CivProtocol.CmdMenu
                && frame[cmdAt + 1] == CivProtocol.SubMemoryChannel
                && !Ic7100MemoryCodec.IsRead(frame.AsSpan(cmdAt + 1, frame.Length - 1 - (cmdAt + 1))))
                return false;
            // A 1A 05 frame names its item in two BCD bytes; only listed items pass.
            if (hasData && frame[cmdAt] == CivProtocol.CmdMenu && frame[cmdAt + 1] == 0x05)
            {
                if (cmdAt + 3 >= frame.Length - 1) return false;
                int item = CivProtocol.BcdByte(frame[cmdAt + 2]) * 100 + CivProtocol.BcdByte(frame[cmdAt + 3]);
                if (!_menuItems.Contains(item)) return false;
            }
            return rule.Allows(hasData, hasData ? frame[cmdAt + 1] : (byte)0);
        }

        /// <summary>True when this command body, without framing, may go to this radio.</summary>
        public bool AllowsBody(byte[] body) =>
            Allows(CivProtocol.BuildFrame(CivAddress, CivProtocol.ControllerAddress, body));

        /// <summary>True when this whole frame (FE FE to from cmd ... FD) makes the radio transmit.</summary>
        public static bool IsTransmitFrame(byte[] frame)
        {
            int preamble = 0;
            while (preamble < frame.Length && frame[preamble] == CivProtocol.Preamble) preamble++;
            int cmdAt = preamble + 2;
            if (preamble < 2 || cmdAt >= frame.Length - 1 || frame[^1] != CivProtocol.End) return false;
            return IsTransmitBody(frame.AsSpan(cmdAt, frame.Length - 1 - cmdAt));
        }

        private sealed class CommandRule
        {
            private readonly bool _any;
            private readonly bool _bareOk;
            private readonly HashSet<byte> _subs;

            private CommandRule(bool any, bool bareOk, byte[] subs)
            {
                _any = any;
                _bareOk = bareOk;
                _subs = new HashSet<byte>(subs);
            }

            /// <summary>Every frame of this command.</summary>
            public static readonly CommandRule Any = new(true, true, Array.Empty<byte>());

            /// <summary>Only these sub-commands: the first byte after the command must be one.</summary>
            public static CommandRule Subs(params byte[] subs) => new(false, false, subs);

            /// <summary>The bare command, which is a read, or these first data bytes.</summary>
            public static CommandRule ReadOrSubs(params byte[] subs) => new(false, true, subs);

            public bool Allows(bool hasData, byte first) => _any || (hasData ? _subs.Contains(first) : _bareOk);
        }
    }
}
