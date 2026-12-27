using Icom_Web_Control.Services.Civ;
using RadioWebControl.Core.Services.VoiceKeyer;

namespace Icom_Web_Control.Services.VoiceKeyer
{
    /// <summary>
    /// The PC voice keyer: voice messages kept as .wav files on this PC,
    /// recorded from a PC microphone, played by keying the radio over CI-V
    /// (1C 00 01) and sending the sound to the radio's USB sound device, or
    /// over the network with full network operation (NetworkTransmitSound).
    ///
    /// Playing TRANSMITS, so the rules are strict:
    /// - only from the operator's press, never on its own;
    /// - only in LSB, USB, AM or FM, with the radio connected and receiving;
    /// - only when the radio takes SSB audio from USB (DATA OFF MOD is USB or
    ///   MIC,USB; LAN over the network), where IWC can read that setting;
    /// - only to a chosen USB sound device, never the Windows default, so the
    ///   radio is never keyed while the sound goes to the PC's speakers;
    /// - unkeyed when the sound ends, on Stop, if the sound fails, after the
    ///   message's length plus <see cref="WatchdogMarginSeconds"/> whatever
    ///   happens, and when IWC closes.
    /// Recording never keys the radio.
    /// </summary>
    public sealed class PcVoiceKeyerService : IHostedService
    {
        public const double MaxSeconds = 60;
        public const double WatchdogMarginSeconds = 3;
        public const int KeyToAudioMs = 150;

        private readonly IRadioController _radio;
        private readonly RadioStateService _state;
        private readonly ISettingsService _settings;
        private readonly PcVoiceMessageStore _store;
        private readonly IPcVoiceAudio _audio;
        private readonly ILogger<PcVoiceKeyerService> _logger;
        private readonly Func<global::Icom_Web_Control.Services.Audio.RadioAudioDevices.Found> _radioDevices;
        private readonly global::Icom_Web_Control.Services.Audio.NetworkTransmitSound? _network;
        private readonly SemaphoreSlim _gate = new(1, 1);

        private string? _playingId;
        private int _generation;
        private bool _keyed;
        private string? _recordingId;
        private string? _recordingPath;
        private DateTime _recordStarted;
        private CancellationTokenSource? _recordLimit;

        public PcVoiceKeyerService(IRadioController radio, RadioStateService state, ISettingsService settings,
            PcVoiceMessageStore store, IPcVoiceAudio audio, ILogger<PcVoiceKeyerService> logger,
            Func<global::Icom_Web_Control.Services.Audio.RadioAudioDevices.Found>? radioDevices = null,
            global::Icom_Web_Control.Services.Audio.NetworkTransmitSound? network = null)
        {
            _network = network;
            _radioDevices = radioDevices ?? global::Icom_Web_Control.Services.Audio.RadioAudioDevices.Find;
            _radio = radio;
            _state = state;
            _settings = settings;
            _store = store;
            _audio = audio;
            _logger = logger;
        }

        public PcVoiceMessageStore Store => _store;
        public IPcVoiceAudio Audio => _audio;
        public string? PlayingId => _playingId;
        public bool Recording => _recordingId is not null;
        public double RecordSecondsSoFar => Recording ? (DateTime.UtcNow - _recordStarted).TotalSeconds : 0;

        /// <summary>The transmit VFO, its mode, and why a message can't play now (null if it can, MOD input aside).</summary>
        public (string Vfo, string Mode, string? Refusal) Check()
        {
            int tx = _state.SplitMode > 0 ? 1 - _state.ActiveVfo : _state.ActiveVfo;
            var vfo = tx == 1 ? "B" : "A";
            var mode = (tx == 1 ? _state.ModeB : _state.ModeA) ?? "";

            if (_audio.Unavailable is { } why) return (vfo, mode, why);
            if (!_radio.IsConnected) return (vfo, mode, "The radio isn't connected.");
            if (_radio.TransmitRefusal is { } refused) return (vfo, mode, refused);
            if (string.IsNullOrEmpty(mode)) return (vfo, mode, "The radio's mode isn't known yet.");
            if (!VoiceKeyerCommands.IsVoiceMode(mode))
                return (vfo, mode, $"VFO {vfo} is in {mode}. Voice messages play only in LSB, USB, AM or FM.");
            return (vfo, mode, null);
        }

        /// <summary>With full network operation messages go over the network, and the USB sound device isn't used.</summary>
        public async Task<bool> OverNetworkAsync() => (await _settings.GetSettingsAsync()).FullNetwork;

        /// <summary>Why the network can't take a message's sound, or null when it can or isn't used. Keying anyway would transmit nothing.</summary>
        public async Task<string?> NetworkSoundRefusalAsync() =>
            !await OverNetworkAsync() ? null : _network is null ? "IWC can't send sound to the radio over the network." : _network.Problem;

        /// <summary>The name every Icom and Yaesu USB sound device carries. As an input it is the receiver, not a microphone.</summary>
        public const string RadioCodec = "USB Audio CODEC";

        /// <summary>
        /// True for the radio's USB sound device. Windows may show the name with
        /// more than one space and in capitals (the IC-7300MK2 is "USB AUDIO  CODEC"),
        /// so any run of spaces and any case match.
        /// </summary>
        public static bool IsRadioCodec(string? name) =>
            !string.IsNullOrEmpty(name)
            && System.Text.RegularExpressions.Regex.IsMatch(name, @"USB\s+Audio\s+CODEC", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        /// <summary>
        /// Microphones on this PC, without the Icom's own sound device or any
        /// USB Audio CODEC (a radio's receiver: it would record the band, not a voice).
        /// </summary>
        public IReadOnlyList<string> Microphones()
        {
            var radio = _radioDevices();
            return _audio.InputDevices().Where(d => !IsRadioCodec(d) && !radio.IsRadio(d, input: true)).ToList();
        }

        /// <summary>The microphone to record from: the saved one if it's present, else the first one that isn't the radio.</summary>
        public async Task<string?> MicrophoneAsync()
        {
            var mics = Microphones();
            var saved = (await _settings.GetSettingsAsync()).PcVoiceKeyerInputDeviceName?.Trim();
            if (!string.IsNullOrEmpty(saved))
                return mics.FirstOrDefault(d => string.Equals(d, saved, StringComparison.OrdinalIgnoreCase));
            return mics.FirstOrDefault();
        }

        /// <summary>
        /// The sound device messages play to: the saved one if it's present, else
        /// the one Windows says is inside the Icom. Never a device found by name
        /// alone: a Yaesu's "USB AUDIO CODEC" plugged in beside the Icom has the
        /// same kind of name (2026-12-05, IC-7300MK2 with an FTdx101MP), and the
        /// message would go to the wrong radio. Never the Windows default.
        /// </summary>
        public async Task<string?> OutputDeviceAsync()
        {
            var devices = _audio.OutputDevices();
            var saved = (await _settings.GetSettingsAsync()).PcVoiceKeyerOutputDeviceName?.Trim();
            if (!string.IsNullOrEmpty(saved))
                return devices.FirstOrDefault(d => string.Equals(d, saved, StringComparison.OrdinalIgnoreCase));
            var radio = _radioDevices();
            return devices.FirstOrDefault(d => radio.IsRadio(d, input: false));
        }

        /// <summary>
        /// Null when DATA OFF MOD includes USB (over the network, when it is LAN), or when this radio's MOD input
        /// can't be read (then the operator's setup is trusted); otherwise why not.
        /// </summary>
        public async Task<string?> ModInputRefusalAsync(CancellationToken ct)
        {
            var items = RadioProfile.ForModel(_radio.ModelId)?.ModInput;
            if (items is null) return null;
            var state = await ModInput.ReadAsync(_radio, items, ct);
            if (state.DataOff is not int i) return "Couldn't read DATA OFF MOD from the radio, so IWC can't tell whether it takes audio from USB.";
            var name = items.Choices[i];
            if (await OverNetworkAsync())
                return name == "LAN" ? null
                    : $"DATA OFF MOD is {name}, so the radio won't hear IWC over the network. Set it to LAN with MOD IN on the Radio panel (the radio's own microphone doesn't work while it is on LAN).";
            return name.Contains("USB", StringComparison.Ordinal)
                ? null
                : $"DATA OFF MOD is {name}, so the radio won't hear the PC. Set it to MIC,USB with MOD IN on the Radio panel (the mic still works).";
        }

        public async Task<(bool Ok, int Status, string? Error)> PlayAsync(string? id, CancellationToken ct)
        {
            var message = _store.Find(id);
            if (message is null) return (false, 404, "No such message.");

            await _gate.WaitAsync(ct);
            try
            {
                if (Recording) return (false, 409, "Stop recording first.");
                if (_playingId is not null) return (false, 409, "A message is already playing. Press STOP first.");
                var (vfo, mode, refusal) = Check();
                if (refusal is not null) return Refuse(message, refusal);
                if (_state.IsTransmitting) return Refuse(message, "The radio is already transmitting.");
                if (await NetworkSoundRefusalAsync() is { } noSound) return Refuse(message, noSound);
                var network = await OverNetworkAsync() ? _network : null;
                var device = network is null ? await OutputDeviceAsync() : "the network";
                if (device is null) return Refuse(message, "Choose the radio's USB sound device under Sound devices first.");
                if (await ModInputRefusalAsync(ct) is { } mod) return Refuse(message, mod);

                int gen = ++_generation;
                _playingId = message.Id;
                _logger.LogInformation("PC voice message \"{Name}\" ({Seconds} s): key 1C 00 01, play to {Device} (VFO {Vfo}, {Mode})",
                    message.Name, message.Seconds, device, vfo, mode);
                _keyed = true;
                await _radio.SetTransmitAsync(true, ct);
                // Over the network the radio is asked again just before it is keyed.
                if (_radio.TransmitRefusal is { } late)
                {
                    await UnkeyLockedAsync("not keyed");
                    return Refuse(message, late);
                }
                await Task.Delay(KeyToAudioMs, ct);

                void Ended() => _ = UnkeyAsync(gen, "message ended");
                var path = _store.PathFor(message.Id);
                var error = network is null ? _audio.Play(path, device, Ended) : network.Play(path, Ended);
                if (error is not null)
                {
                    await UnkeyLockedAsync("sound failed: " + error);
                    return (false, 500, error);
                }

                // Unkey after the message's length plus a margin, whatever else happens.
                var limit = TimeSpan.FromSeconds(Math.Min(message.Seconds, MaxSeconds) + WatchdogMarginSeconds);
                _ = Task.Delay(limit).ContinueWith(_ => UnkeyAsync(gen, "watchdog"), TaskScheduler.Default);
                return (true, 200, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PC voice message failed");
                await UnkeyLockedAsync("error");
                return (false, 500, "Couldn't play the message.");
            }
            finally { _gate.Release(); }
        }

        private (bool, int, string?) Refuse(PcVoiceMessageStore.Message m, string why)
        {
            _logger.LogInformation("PC voice message \"{Name}\" refused: {Reason}", m.Name, why);
            return (false, 409, why);
        }

        /// <summary>Stops a message and unkeys, or stops a recording. Always allowed.</summary>
        public async Task StopAsync()
        {
            if (Recording) { await StopRecordingAsync(null); return; }
            await _gate.WaitAsync();
            try { await UnkeyLockedAsync("stop"); }
            finally { _gate.Release(); }
        }

        private async Task UnkeyAsync(int gen, string why)
        {
            await _gate.WaitAsync();
            try { if (gen == _generation) await UnkeyLockedAsync(why); }
            finally { _gate.Release(); }
        }

        private async Task UnkeyLockedAsync(string why)
        {
            _generation++;
            _playingId = null;
            try { _audio.StopPlaying(); } catch (Exception ex) { _logger.LogDebug(ex, "PC voice stop playing"); }
            _network?.StopPlaying();
            if (!_keyed) return;
            _keyed = false;
            _logger.LogInformation("PC voice message: unkey 1C 00 00 ({Why})", why);
            try { await _radio.SetTransmitAsync(false, CancellationToken.None); }
            catch (Exception ex) { _logger.LogError(ex, "PC voice message: unkey failed"); }
        }

        public async Task<(bool Ok, int Status, string? Error)> StartRecordingAsync()
        {
            await _gate.WaitAsync();
            try
            {
                if (_audio.Unavailable is { } why) return (false, 409, why);
                if (_playingId is not null) return (false, 409, "A message is playing. Press STOP first.");
                if (Recording) return (false, 409, "Already recording.");
                if (_store.IsFull) return (false, 409, $"There are already {PcVoiceMessageStore.MaxMessages} messages. Delete one first.");
                var input = await MicrophoneAsync();
                if (input is null)
                    return (false, 409, "No microphone found on this PC. The radio's USB Audio CODEC is its receiver, so it isn't offered. Plug in a microphone, or record in the browser.");
                var (id, path) = _store.NewFile();
                var error = _audio.StartRecording(input, path);
                if (error is not null) return (false, 500, error);
                _recordingId = id;
                _recordingPath = path;
                _recordStarted = DateTime.UtcNow;
                _recordLimit = new CancellationTokenSource();
                var token = _recordLimit.Token;
                _ = Task.Delay(TimeSpan.FromSeconds(MaxSeconds), token)
                    .ContinueWith(t => { if (!t.IsCanceled) _ = StopRecordingAsync(null); }, TaskScheduler.Default);
                _logger.LogInformation("PC voice record start (doesn't transmit)");
                return (true, 200, null);
            }
            finally { _gate.Release(); }
        }

        /// <summary>Stops recording and keeps it, unless it was too short to be speech.</summary>
        public async Task<PcVoiceMessageStore.Message?> StopRecordingAsync(string? name)
        {
            await _gate.WaitAsync();
            try
            {
                if (_recordingId is not { } id) return null;
                _recordLimit?.Cancel();
                _recordingId = null;
                var sound = _audio.StopRecording();
                if (sound is null || sound.Seconds < 0.3)
                {
                    try { if (_recordingPath is not null) File.Delete(_recordingPath); } catch { }
                    _logger.LogInformation("PC voice record stop: nothing kept");
                    return null;
                }
                var m = _store.Add(id, name, sound.Seconds, sound.PeakDb);
                _logger.LogInformation("PC voice record stop: \"{Name}\" {Seconds} s, peak {Peak} dBFS", m.Name, m.Seconds, m.PeakDb);
                return m;
            }
            finally { _gate.Release(); }
        }

        public (PcVoiceMessageStore.Message? Message, string? Error) Import(Stream wav, string? name)
        {
            if (_audio.Unavailable is { } why) return (null, why);
            if (_store.IsFull) return (null, $"There are already {PcVoiceMessageStore.MaxMessages} messages. Delete one first.");
            var (id, path) = _store.NewFile();
            var (sound, error) = _audio.Import(wav, path, MaxSeconds);
            if (sound is null)
            {
                try { File.Delete(path); } catch { }
                return (null, error ?? "Couldn't read that file.");
            }
            return (_store.Add(id, name, sound.Seconds, sound.PeakDb), null);
        }

        /// <summary>A playing message can't be deleted.</summary>
        public bool Delete(string id) => id != _playingId && _store.Delete(id);

        Task IHostedService.StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        /// <summary>IWC is closing: never leave the radio keyed.</summary>
        async Task IHostedService.StopAsync(CancellationToken cancellationToken)
        {
            // The host gives every service 2 s and then cancels the token. A
            // cancelled token must never skip the unkey (and used to throw
            // "A task was canceled", shown as a Startup Error), so wait on the
            // gate with our own short timeout and unkey regardless.
            if (Recording)
            {
                try { await StopRecordingAsync(null); }
                catch (Exception ex) { _logger.LogWarning(ex, "PC voice keyer: stopping the recording on close failed"); }
            }
            bool held = await _gate.WaitAsync(TimeSpan.FromSeconds(1));
            try { await UnkeyLockedAsync("IWC closing"); }
            catch (Exception ex) { _logger.LogWarning(ex, "PC voice keyer: unkey on close failed"); }
            finally { if (held) _gate.Release(); }
        }
    }
}
