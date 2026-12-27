using Icom_Web_Control.Services.Civ;

namespace Icom_Web_Control.Services.RadioSetup
{
    /// <summary>
    /// One line of the Radio setup check, as the page shows it.
    /// State: ok, fix (wrong for WSJT-X), optional (only some people need it),
    /// manual (can't be read just now; Note says why) or unread (no answer).
    /// Want is what "Set it for me" would set. Choices, where there is more than
    /// one right value, is what the operator may pick instead.
    /// </summary>
    public sealed record RadioSetupItem(string Id, string Title, string Why, string? Now, string? Want,
        string State, string? Note = null, string? Caution = null, IReadOnlyList<string>? Choices = null);

    /// <summary>What happened to one "Set it for me": the item read again, and the error if it wasn't set.</summary>
    public sealed record RadioSetupResult(RadioSetupItem? Item, string? Error);

    /// <summary>
    /// Reads the few radio menu settings IWC and WSJT-X need, says which are
    /// wrong, and sets one when asked, so nobody has to hunt for them in the
    /// radio's menus. Checking only reads.
    ///
    /// The items are fixed here and the page only sends an item's name, and for
    /// the filter one of the widths listed here. None of them keys the radio, and nothing is set while it is
    /// transmitting. USB SEND, USB Keying and the CI-V settings are left out on
    /// purpose: a wrong one can make the radio transmit or cut IWC off.
    /// Every setting is read back after it is set.
    /// </summary>
    public sealed class RadioSetupCheck
    {
        public const string DataMod = "data-mod";
        public const string DataFilter = "data-filter";
        public const string DataOffMod = "data-off-mod";
        public const string NetworkControl = "network-control";

        /// <summary>FT8 fills about 200 to 3000 Hz of sound. A 2400 Hz filter is usable; narrower than that and WSJT-X misses many stations.</summary>
        public const int EnoughWidthHz = 2400;

        /// <summary>
        /// The widths offered, widest first. 3600 Hz is the widest an Icom has in
        /// the data modes. WSJT-X takes in up to about 5000 Hz, so wider only shows it more.
        /// </summary>
        private static readonly string[] Widths = { "3600 Hz", "3300 Hz", "3000 Hz", "2700 Hz", "2400 Hz" };

        /// <summary>Network Control's 1A 05 item. Only the IC-7300MK2's menu is mapped (Ic7300Mk2Menu, item 108).</summary>
        private const int Mk2NetworkControl = 108;

        private readonly IRadioController _radio;
        private readonly RadioProfile? _profile;
        private readonly bool _fullNetwork, _networkTransmit;
        private readonly RadioVfo _vfo;
        private readonly Func<bool> _transmitting;

        /// <param name="fullNetwork">The radio's sound goes by network, so the USB sound settings don't matter.</param>
        /// <param name="networkTransmit">Transmitting over the network is on. With <paramref name="fullNetwork"/>, sound for the radio comes from LAN.</param>
        /// <param name="vfo">The VFO in use: the filter is read in its mode.</param>
        public RadioSetupCheck(IRadioController radio, bool fullNetwork, RadioVfo vfo, Func<bool> transmitting, bool networkTransmit = false)
        {
            _radio = radio;
            _profile = RadioProfile.ForModel(radio.ModelId);
            _fullNetwork = fullNetwork;
            _networkTransmit = networkTransmit && _profile?.CivTimeOutTimerItem is not null;
            _vfo = vfo;
            _transmitting = transmitting;
        }

        /// <summary>The items this radio has, in the order they are shown. Empty for a radio with none mapped.</summary>
        public IReadOnlyList<string> Ids
        {
            get
            {
                var ids = new List<string>();
                if (_profile is null) return ids;
                bool sound = _profile.ModInput is not null && (!_fullNetwork || _networkTransmit);
                if (sound) ids.Add(DataMod);
                ids.Add(DataFilter);
                if (sound) ids.Add(DataOffMod);
                if (_profile.Model == "IC-7300MK2") ids.Add(NetworkControl);
                return ids;
            }
        }

        /// <summary>The values the operator may pick for this item. Empty for one with a single right value.</summary>
        public IReadOnlyList<string> ChoicesFor(string id) => id == DataFilter ? Widths : Array.Empty<string>();

        /// <summary>What was left out, and why. Null when nothing was.</summary>
        public string? LeftOut =>
            _profile is null ? null
            : _profile.ModInput is null
                ? $"IWC can't read the {_profile.Model}'s sound settings, so check on the radio that its data modes take their sound from USB."
            : _fullNetwork && !_networkTransmit
                ? "The radio is connected by network only, and transmitting over the network is off, so the settings for transmit sound aren't checked."
            : null;

        public async Task<IReadOnlyList<RadioSetupItem>> ReadAllAsync(CancellationToken ct = default)
        {
            var items = new List<RadioSetupItem>();
            foreach (var id in Ids) items.Add(await ReadAsync(id, ct));
            return items;
        }

        private async Task<RadioSetupItem> ReadAsync(string id, CancellationToken ct) => id switch
        {
            DataMod => await ReadModAsync(dataMode: true, ct),
            DataOffMod => await ReadModAsync(dataMode: false, ct),
            DataFilter => await ReadFilterAsync(ct),
            _ => await ReadNetworkAsync(ct),
        };

        /// <summary>Sets one item to what the check wants, and reads it back.</summary>
        public async Task<RadioSetupResult> SetAsync(string id, CancellationToken ct = default, string? choice = null)
        {
            if (!Ids.Contains(id)) return new(null, "That isn't a setting IWC sets on this radio.");
            if (choice is not null && !ChoicesFor(id).Contains(choice)) return new(null, "That isn't one of the choices for this setting.");
            if (_transmitting()) return new(null, "The radio is transmitting. Try again when it has stopped.");

            var before = await ReadAsync(id, ct);
            if (id == DataFilter)
            {
                var hz = choice ?? before.Want!;
                return before.State == "manual" ? await SetFilterFromAnotherModeAsync(before, hz, ct) : await SetFilterHereAsync(before, hz, ct);
            }
            if (before.State == "ok") return new(before, null);
            if (before.State is not ("fix" or "optional"))
                return new(before, before.Note ?? "The radio didn't answer, so nothing was sent.");

            var items = _profile!.ModInput!;
            switch (id)
            {
                case DataMod:
                    await ModInput.SetAsync(_radio, items, dataMode: true, Choice(_fullNetwork ? "LAN" : "USB"), ct);
                    break;
                case DataOffMod:
                    await ModInput.SetAsync(_radio, items, dataMode: false, Choice(_fullNetwork ? "LAN" : "MIC,USB"), ct);
                    break;
                case NetworkControl:
                    await _radio.WriteMenuItemAsync(Mk2NetworkControl, new byte[] { 0x01 }, ct);
                    break;
            }

            var after = await ReadAsync(id, ct);
            return new(after, Problem(after));
        }

        /// <summary>What to say about an item read back after it was sent. Null when it is right.</summary>
        private static string? Problem(RadioSetupItem after) => after.State switch
        {
            "ok" => null,
            "unread" => "It was sent, but the radio didn't answer when IWC read it back.",
            _ => $"The radio still has {after.Now}.",
        };

        private int Choice(string name) => _profile!.ModInput!.Choices.ToList().IndexOf(name);

        private async Task<RadioSetupItem> ReadModAsync(bool dataMode, CancellationToken ct)
        {
            var items = _profile!.ModInput!;
            int? value = ModInput.Decode(await _radio.ReadMenuItemAsync(dataMode ? items.DataItem : items.DataOffItem, ct), items);
            string? now = value is int v ? items.Choices[v] : null;
            if (_fullNetwork)
                return new(dataMode ? DataMod : DataOffMod, dataMode ? "DATA MOD" : "DATA OFF MOD",
                    dataMode ? "Where the transmit sound comes from in the data modes (USB-D and LSB-D). WSJT-X over the network needs LAN; without it the radio transmits no power."
                        : "The same for SSB, AM and FM. IWC's Voice Keyer and Remote Audio need LAN to reach the radio over the network.",
                    now, "LAN", now is null ? "unread" : now == "LAN" ? "ok" : dataMode ? "fix" : "optional",
                    Caution: dataMode ? "Set it back to USB if you go back to the USB lead."
                        : "Only needed if you use the Voice Keyer or Remote Audio. The radio's own microphone doesn't work while this is LAN. Set it back to MIC,USB if you go back to the USB lead.");
            bool usb = now?.Contains("USB", StringComparison.Ordinal) == true;
            return dataMode
                ? new(DataMod, "DATA MOD",
                    "Where the transmit sound comes from in the data modes (USB-D and LSB-D). WSJT-X needs USB; without it the radio transmits no power.",
                    now, "USB", now is null ? "unread" : usb ? "ok" : "fix",
                    Caution: "Leave it if your computer's sound goes in through the radio's ACC socket.")
                : new(DataOffMod, "DATA OFF MOD",
                    "The same for SSB, AM and FM. IWC's Voice Keyer and Remote Audio need USB in it. With MIC,USB the microphone still works.",
                    now, "MIC,USB", now is null ? "unread" : usb ? "ok" : "optional",
                    Caution: "Only needed if you use the Voice Keyer or Remote Audio. The computer's sounds then go out as well when you transmit by voice, if they are played to the radio.");
        }

        private async Task<RadioSetupItem> ReadFilterAsync(CancellationToken ct)
        {
            var mode = await _radio.GetModeAsync(_vfo, ct);
            if (mode is "DATA-U" or "DATA-L") return await ReadFilterHereAsync(ct);
            return new(DataFilter, FilterTitle, FilterWhy, null, Widths[0], "manual",
                $"The radio is in {(string.IsNullOrEmpty(mode) ? "another mode" : mode)}, so IWC can't see the USB-D filter yet. Set it for me changes the radio to USB-D, the mode WSJT-X uses, and sets the filter. The radio stays in USB-D. Nothing is transmitted.", Choices: Widths);
        }

        private const string FilterTitle = "Filter width in the data mode";
        private const string FilterWhy = "WSJT-X decodes everything in about 3000 Hz at once. A narrow filter hides most of the stations, and makes the sound quieter. The radio remembers a width for each mode.";

        /// <summary>The filter, with the radio in a data mode now.</summary>
        private async Task<RadioSetupItem> ReadFilterHereAsync(CancellationToken ct)
        {
            int hz = await _radio.GetIfFilterWidthHzAsync(_vfo, ct);
            return new(DataFilter, FilterTitle, FilterWhy, hz > 0 ? $"{hz} Hz" : null, Widths[0],
                hz <= 0 ? "unread" : hz >= EnoughWidthHz ? "ok" : "fix",
                Caution: "This changes the filter the radio is using now (FIL1, FIL2 or FIL3), in this mode only.", Choices: Widths);
        }

        /// <summary>Sets the filter to this width, with the radio in a data mode now, and reads it back.</summary>
        private async Task<RadioSetupResult> SetFilterHereAsync(RadioSetupItem now, string want, CancellationToken ct)
        {
            if (now.Now == want) return new(now, null);
            if (now.State == "unread") return new(now, "The radio didn't answer, so the filter was left as it was.");
            await _radio.SetIfFilterWidthHzAsync(_vfo, int.Parse(want[..^3]), ct);
            var after = await ReadFilterHereAsync(ct);
            return new(after, after.Now == want ? null : Problem(after) ?? $"The radio still has {after.Now}.");
        }

        // ── The filter, when the radio is in another mode ────────────────────

        private const string DataMode = "DATA-U";
        private const int Attempts = 3;

        /// <summary>
        /// The radio keeps a width for each mode, and answers only for the mode
        /// it is in. So: change to USB-D, set the filter, and stay there,
        /// where the operator sees it and can pick another width. When the
        /// filter wasn't set, the operator's mode comes back. Once the mode is
        /// changed the page closing doesn't stop it. SetModeAsync keeps FIL1, FIL2 or FIL3 as it is.
        /// </summary>
        private async Task<RadioSetupResult> SetFilterFromAnotherModeAsync(RadioSetupItem before, string want, CancellationToken ct)
        {
            var was = await _radio.GetModeAsync(_vfo, ct);
            int fil = await _radio.GetSelectedFilterAsync(_vfo, ct);
            if (string.IsNullOrEmpty(was) || fil < 1)
                return new(before, "The radio didn't say which mode and filter it is using, so nothing was sent.");

            RadioSetupItem item = before;
            string? error = "The filter was not set.";
            bool back = false;
            try
            {
                if (!await ChangeModeAsync(DataMode))
                    error = "The radio didn't change to USB-D.";
                else
                {
                    (var got, error) = await SetFilterHereAsync(
                        await ReadFilterHereAsync(CancellationToken.None), want, CancellationToken.None);
                    item = got!;
                }
            }
            finally
            {
                for (int i = 0; error is not null && i < Attempts && !back; i++) back = await ChangeModeAsync(was);
                if (back && await _radio.GetSelectedFilterAsync(_vfo, CancellationToken.None) != fil)
                    await _radio.SetSelectedFilterAsync(_vfo, fil, CancellationToken.None);
                await _radio.GetIfFilterWidthHzAsync(_vfo, CancellationToken.None);   // so the pages show this mode's width
            }

            if (error is null)
                return new(item with { Note = $"The radio is in USB-D now. It was in {was}." }, null);
            if (!back) error += $" The radio didn't go back to {was}: choose {was} again.";
            // Read in USB-D, so it says so: the radio is in another mode now.
            if (item.Now is not null)
                item = item with { Now = $"{item.Now} in USB-D (FIL{fil})", Note = back ? $"The radio is back in {was}." : null };
            return new(item with { State = "manual", Want = before.Want }, error);
        }

        /// <summary>Sets the mode and reads it back.</summary>
        private async Task<bool> ChangeModeAsync(string mode)
        {
            await _radio.SetModeAsync(_vfo, mode, CancellationToken.None);
            return await _radio.GetModeAsync(_vfo, CancellationToken.None) == mode;
        }

        private async Task<RadioSetupItem> ReadNetworkAsync(CancellationToken ct)
        {
            var data = await _radio.ReadMenuItemAsync(Mk2NetworkControl, ct);
            bool? on = data is { Length: 1 } && data[0] <= 1 ? data[0] == 1 : null;
            return new(NetworkControl, "Network Control",
                "Lets IWC connect to the radio through its network socket. Only needed if you want that.",
                on is bool b ? b ? "ON" : "OFF" : null, "ON", on is null ? "unread" : on.Value ? "ok" : "optional",
                Note: on == true ? "If it has only just been set, switch the radio off and on again: it doesn't work until you do. The network user ID and password can only be typed on the radio." : null,
                Caution: "Afterwards you switch the radio off and on again, and type a network user ID and password on the radio: IWC can't set those. A radio with Network Control on can be reached by anyone on your network who has them.");
        }
    }
}
