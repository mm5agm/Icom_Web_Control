using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Icom_Web_Control.Services.Civ
{
    /// <summary>
    /// Logs when the radio goes into transmit, split or changes its TX VFO, and
    /// whether IWC sent a CI-V command that could have done it. When none did,
    /// another program sharing the radio's port, or the radio's own controls,
    /// made the change. Also counts, once a minute, the frames the radio sent
    /// that IWC didn't ask for. Ported from YWC's RadioChangeWatch (YWC #666),
    /// written for a radio that went into transmit and split by itself.
    /// </summary>
    public sealed class RadioChangeWatch
    {
        public const int CauseWindowMs = 10_000;
        public const int SummaryEveryMs = 60_000;

        // Keys as made by CauseKey: the command byte, and the sub-command for 1C.
        private static readonly string[] TxCauses = { "1C00", "1C01", "17", "28" };
        private static readonly string[] SplitCauses = { "0F", "07" };

        private readonly ILogger _logger;
        private readonly Func<long> _now;
        private readonly object _lock = new();
        private readonly Dictionary<string, (string Hex, long At)> _sent = new();
        private readonly Dictionary<string, int> _unasked = new();
        private long _summaryFrom;
        private long _armedAt = long.MaxValue;
        private long _txStartedAt = -1;

        public RadioChangeWatch(ILogger logger, Func<long>? now = null)
        {
            _logger = logger;
            _now = now ?? (() => Stopwatch.GetTimestamp() * 1000 / Stopwatch.Frequency);
            _summaryFrom = _now();
        }

        /// <summary>Start logging changes <paramref name="afterMs"/> from now, so the first reads after connecting aren't taken for changes.</summary>
        public void Arm(int afterMs = 3000)
        {
            lock (_lock) { _armedAt = _now() + afterMs; _txStartedAt = -1; }
        }

        /// <summary>Stop logging changes: the radio is disconnected.</summary>
        public void Disarm()
        {
            lock (_lock) { _armedAt = long.MaxValue; _txStartedAt = -1; }
        }

        private bool Armed => _now() >= _armedAt;

        /// <summary>A whole CI-V frame (FE FE to from body FD) IWC is writing to the radio.</summary>
        public void NoteSent(byte[] frame)
        {
            var body = Body(frame);
            if (body == null || !IsSet(body)) return;
            var key = CauseKey(body);
            if (!TxCauses.Contains(key) && !SplitCauses.Contains(key)) return;
            lock (_lock) _sent[key] = (Convert.ToHexString(body), _now());
        }

        /// <summary>A frame from the radio that answered no request of IWC's.</summary>
        public void NoteUnasked(CivFrame frame)
        {
            // Scope waveform frames stream all the time; they'd drown the rest,
            // so they aren't counted, but they still bring the summary round.
            bool scope = frame.Cmd == CivProtocol.CmdScope && frame.Data.Length > 0 && frame.Data[0] == CivProtocol.SubScopeWaveform;
            string? line;
            lock (_lock)
            {
                if (!scope)
                {
                    string key = ReplyKey(frame.Body);
                    _unasked[key] = _unasked.TryGetValue(key, out int n) ? n + 1 : 1;
                }
                line = TakeSummaryLocked(force: false);
            }
            if (line != null) _logger.LogInformation("{Line}", line);
        }

        public void OnTransmitChanged(bool transmitting)
        {
            if (!Armed) return;
            if (transmitting)
            {
                lock (_lock) _txStartedAt = _now();
                var (text, fromIwc) = Explain("The radio went into transmit", TxCauses);
                if (fromIwc) _logger.LogInformation("[RadioChange] {Text}", text);
                else _logger.LogWarning("[RadioChange] {Text}", text);
            }
            else
            {
                long started;
                lock (_lock) { started = _txStartedAt; _txStartedAt = -1; }
                if (started < 0) return;
                double s = (_now() - started) / 1000.0;
                _logger.LogInformation("[RadioChange] The radio went back to receive after {Seconds:0.0} s of transmit.", s);
            }
        }

        public void OnSplitChanged(bool on)
        {
            if (!Armed) return;
            var (text, _) = Explain(on ? "Split went on" : "Split went off", SplitCauses);
            _logger.LogInformation("[RadioChange] {Text}", text);
        }

        public void OnTxVfoChanged(int vfo)
        {
            if (!Armed) return;
            var (text, _) = Explain($"The TX VFO changed to {(vfo == 1 ? "B" : "A")}", SplitCauses);
            _logger.LogInformation("[RadioChange] {Text}", text);
        }

        private (string Text, bool FromIwc) Explain(string change, string[] causes)
        {
            long now = _now();
            (string Hex, long At)? last = null;
            lock (_lock)
            {
                foreach (var key in causes)
                    if (_sent.TryGetValue(key, out var s) && now - s.At <= CauseWindowMs && (last == null || s.At > last.Value.At))
                        last = s;
            }
            if (last is { } l)
                return ($"{change}. Last CI-V command that could do this, from IWC or a program connected through it: {l.Hex}; {(now - l.At) / 1000.0:0.0} s before.", true);
            return ($"{change}, with no CI-V command that could do this from IWC or a program connected through it in the last {CauseWindowMs / 1000} s. Another program sharing the radio's port, or the radio's own controls, did it.", false);
        }

        internal string? TakeSummary(bool force)
        {
            lock (_lock) return TakeSummaryLocked(force);
        }

        private string? TakeSummaryLocked(bool force)
        {
            long now = _now();
            if (!force && now - _summaryFrom < SummaryEveryMs) return null;
            long span = (now - _summaryFrom) / 1000;
            _summaryFrom = now;
            if (_unasked.Count == 0) return null;
            var list = string.Join(", ", _unasked.OrderByDescending(p => p.Value).ThenBy(p => p.Key).Select(p => $"{p.Key} x{p.Value}"));
            _unasked.Clear();
            return $"[RadioChange] Frames from the radio that IWC didn't ask for, in the last {span} s: {list}. They are the radio reporting its own changes (CI-V transceive), late answers to IWC, or answers to another program sharing the port.";
        }

        /// <summary>The body of a CI-V frame: after FE FE to from, before FD. Null if it isn't one frame.</summary>
        internal static byte[]? Body(byte[] frame)
        {
            if (frame.Length < 6 || frame[0] != CivProtocol.Preamble || frame[1] != CivProtocol.Preamble || frame[^1] != CivProtocol.End)
                return null;
            return frame[4..^1];
        }

        internal static string CauseKey(byte[] body)
            => body.Length >= 2 && body[0] == 0x1C ? Convert.ToHexString(body, 0, 2) : Convert.ToHexString(body, 0, 1);

        // Command bytes whose next byte is a sub-command, for the unasked count.
        private static readonly byte[] WithSub = { 0x14, 0x15, 0x16, 0x1A, 0x1C, 0x27 };

        internal static string ReplyKey(byte[] body)
        {
            if (body.Length == 0) return "?";
            return body.Length >= 2 && WithSub.Contains(body[0]) ? Convert.ToHexString(body, 0, 2) : Convert.ToHexString(body, 0, 1);
        }

        /// <summary>Whether a command body sets something rather than reading it.</summary>
        internal static bool IsSet(byte[] body) => body.Length > 0 && body[0] switch
        {
            0x0F => body.Length >= 2,                        // 0F 00/01; 0F alone reads
            0x1C => body.Length >= 3,                        // 1C 00 01; 1C 00 reads
            0x07 => !(body.Length == 2 && body[1] == 0xD2), // 07 D2 reads main/sub
            0x17 => body.Length >= 2,                        // CW text
            0x28 => body.Length >= 3,                        // 28 00 nn plays a voice memory
            _ => false,
        };
    }
}
