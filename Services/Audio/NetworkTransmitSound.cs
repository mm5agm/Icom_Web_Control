using System.Buffers.Binary;
using System.Diagnostics;
using Icom_Web_Control.Services.Civ.Lan;
using RadioWebControl.Core.Services.TxSafety;

namespace Icom_Web_Control.Services.Audio
{
    /// <summary>
    /// Set while a program on the rigctld port (WSJT-X) holds transmit. Its sound goes to
    /// the radio over the network only then, never in the operator's own transmission.
    /// </summary>
    public sealed class ProgramKeying
    {
        private volatile bool _keyed;
        public bool Keyed { get => _keyed; set => _keyed = value; }
    }

    /// <summary>
    /// The one thing that sends sound to the radio over the network. It never keys the radio.
    /// While IWC holds the radio in transmit over the network it sends 20 ms of 48 kHz sound
    /// at a time, on the computer's clock: a recorded message if one is playing, else the
    /// operator's microphone, else the program that keyed the radio, else silence. Nothing
    /// from before the radio was keyed is ever sent. The link refuses sound at any other
    /// time as well (<see cref="CivNetworkBusService.SendSound"/>).
    /// </summary>
    public sealed class NetworkTransmitSound : BackgroundService, IRemoteAudioOutput
    {
        internal const int BlockMs = 20, BlockSamples = AudioConstants.SampleRate / 1000 * BlockMs;
        /// <summary>Sent this far ahead, because Windows can wake a program 15 ms late.</summary>
        internal const int LeadMs = 40;
        /// <summary>Later than this, the lost time is skipped and not sent in a burst.</summary>
        internal const int StalledMs = 200;
        /// <summary>Silence after a message, while the radio plays what it has waiting.</summary>
        internal const int TailMs = 260;

        internal delegate bool Sender(ReadOnlySpan<byte> pcm);

        private readonly Func<string?> _problem;
        private readonly Func<bool> _pttHeld, _operatorKeyed, _programKeyed;
        private readonly Sender _send;
        private readonly ILogger _logger;

        private sealed record Message(float[] Samples, Action Ended) { public int At; }

        private readonly object _lock = new();
        private Message? _message;
        private volatile SteadyBuffer _mic = NewMic(), _program = NewProgram();
        private volatile bool _micOpen, _on;
        private string? _toldAtOpen;
        private long _start, _blocks;
        private readonly float[] _block = new float[BlockSamples];
        private readonly byte[] _bytes = new byte[BlockSamples * 2];

        public NetworkTransmitSound(CivLinkSelector link, TxWatchdog watchdog, ProgramKeying programs, ILogger<NetworkTransmitSound> logger)
            : this(() => link.TransmitSoundProblem, () => link.PttHeld, () => watchdog.Armed, () => programs.Keyed, link.SendSound, logger) { }

        internal NetworkTransmitSound(Func<string?> problem, Func<bool> pttHeld, Func<bool> operatorKeyed, Func<bool> programKeyed, Sender send, ILogger logger)
        {
            _problem = problem;
            _pttHeld = pttHeld;
            _operatorKeyed = operatorKeyed;
            _programKeyed = programKeyed;
            _send = send;
            _logger = logger;
        }

        private static SteadyBuffer NewMic() => new(targetMs: 120, mostMs: 500);
        private static SteadyBuffer NewProgram() => new(targetMs: 100, mostMs: 500);

        /// <summary>Why sound can't go to the radio over the network, or null when it can.</summary>
        public string? Problem => _problem();

        // ── the microphone, from Remote Audio ────────────────────────────────

        /// <summary>
        /// Opened even when it returns a problem: the radio may connect later, and then the
        /// microphone works without starting the sound again.
        /// </summary>
        public string? Open(string device)
        {
            _toldAtOpen = Problem;
            _micOpen = true;
            return _toldAtOpen;
        }

        public string? Open() => Open("");
        public void Write(ReadOnlySpan<float> samples) { if (_on && _micOpen) _mic.Write(samples); }
        public void Close() => _micOpen = false;
        /// <summary>A problem that has come since it was opened.</summary>
        public string? Error => _micOpen && Problem is { } now && now != _toldAtOpen ? now : null;

        // ── another program's transmit sound ─────────────────────────────────

        public void WriteProgram(ReadOnlySpan<float> samples) { if (_on) _program.Write(samples); }

        // ── recorded messages ────────────────────────────────────────────────

        /// <summary>
        /// Plays a 48 kHz 16-bit mono .wav file into the transmission IWC is already making.
        /// <paramref name="ended"/> is called once when it has been sent, or can't be. Null on success, else why not.
        /// </summary>
        public string? Play(string path, Action ended)
        {
            if (Problem is { } problem) return problem;
            float[] samples;
            try { samples = ReadWav(File.ReadAllBytes(path)); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                _logger.LogWarning(ex, "Couldn't read a recorded message");
                return "Couldn't read the message's sound file.";
            }
            if (!_pttHeld()) return "The radio isn't transmitting, so the message wasn't sent.";
            lock (_lock) _message = new Message(samples, ended);
            return null;
        }

        public void StopPlaying() { lock (_lock) _message = null; }

        private void EndMessage()
        {
            Message? message;
            lock (_lock) { message = _message; _message = null; }
            // It unkeys the radio and waits for the answer, so not on this thread.
            if (message != null) _ = Task.Run(message.Ended);
        }

        internal static float[] ReadWav(ReadOnlySpan<byte> file)
        {
            if (file.Length < 12 || !file[..4].SequenceEqual("RIFF"u8) || !file.Slice(8, 4).SequenceEqual("WAVE"u8))
                throw new InvalidDataException("not a .wav file");
            bool right = false;
            for (int at = 12; at + 8 <= file.Length;)
            {
                var id = file.Slice(at, 4);
                long size = BinaryPrimitives.ReadUInt32LittleEndian(file[(at + 4)..]);
                var body = file.Slice(at + 8, (int)Math.Min(size, file.Length - at - 8));
                if (id.SequenceEqual("fmt "u8) && body.Length >= 16)
                    right = BinaryPrimitives.ReadUInt16LittleEndian(body) == 1 && BinaryPrimitives.ReadUInt16LittleEndian(body[2..]) == 1
                        && BinaryPrimitives.ReadUInt32LittleEndian(body[4..]) == AudioConstants.SampleRate && BinaryPrimitives.ReadUInt16LittleEndian(body[14..]) == 16;
                else if (id.SequenceEqual("data"u8))
                {
                    if (!right) break;
                    var samples = new float[body.Length / 2];
                    for (int i = 0; i < samples.Length; i++) samples[i] = BinaryPrimitives.ReadInt16LittleEndian(body[(2 * i)..]) / 32768f;
                    return samples;
                }
                if (size > file.Length) break;
                at += 8 + (int)size + ((int)size & 1);
            }
            throw new InvalidDataException("not 48 kHz 16-bit mono sound");
        }

        // ── sending ──────────────────────────────────────────────────────────

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var clock = Stopwatch.StartNew();
            try
            {
                while (true)
                {
                    try { Step(clock.ElapsedMilliseconds); }
                    catch (Exception ex) { _logger.LogWarning(ex, "Sending sound to the radio over the network failed"); }
                    await Task.Delay(_on ? 5 : 10, stoppingToken);
                }
            }
            catch (OperationCanceledException) { }
        }

        /// <summary>Sends what is due by <paramref name="now"/> (milliseconds, on any clock that only goes forward).</summary>
        internal void Step(long now)
        {
            if (!_pttHeld())
            {
                _on = false;
                EndMessage();
                return;
            }
            if (!_on)
            {
                (_mic, _program) = (NewMic(), NewProgram());
                (_start, _blocks) = (now, 0);
                _on = true;
            }
            long elapsed = now - _start;
            if (elapsed - _blocks * BlockMs > StalledMs) _blocks = elapsed / BlockMs;
            while (_blocks * BlockMs < elapsed + LeadMs)
            {
                bool ended = Fill(_block);
                for (int i = 0; i < _block.Length; i++)
                    BinaryPrimitives.WriteInt16LittleEndian(_bytes.AsSpan(2 * i), (short)(Math.Clamp(_block[i], -1f, 1f) * 32767f));
                if (!_send(_bytes)) { EndMessage(); return; }
                _blocks++;
                if (ended) EndMessage();
            }
        }

        /// <summary>The next 20 ms. True when it is the last of a message and the silence after it.</summary>
        private bool Fill(Span<float> block)
        {
            block.Clear();
            lock (_lock)
            {
                if (_message is { } m)
                {
                    int left = Math.Clamp(m.Samples.Length - m.At, 0, block.Length);
                    if (left > 0) m.Samples.AsSpan(m.At, left).CopyTo(block);
                    m.At += block.Length;
                    return m.At >= m.Samples.Length + TailMs * (AudioConstants.SampleRate / 1000);
                }
            }
            if (_micOpen && _operatorKeyed()) _mic.Read(block);
            else if (_programKeyed()) _program.Read(block);
            return false;
        }
    }
}
