using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Icom_Web_Control.Services.Civ
{
    /// <summary>
    /// What a CAT button may send. The operator types CI-V commands in hex, as
    /// in a voice macro ("16 40 01; 14 06 01 28;"), one or more lines of them. A
    /// line may start with a band and a colon ("20m: 26 00 01 01 01;"): it is then
    /// sent only on that band, after the lines with no band.
    ///
    /// <para><b>Nothing here may make the radio transmit, or change anything it
    /// keeps.</b> So this is a list of what is allowed, not of what is refused:
    /// receive and operating settings only, each with the length of its data.
    /// Not on it: transmit and the tuner (1C), CW text (17), the voice keyer
    /// (28), VOX and its levels (16 46, 14 16, 14 17), break-in (16 47), TX
    /// inhibit (16 66), power (18), memories and scans (08 to 0B, 0E, 1A 00 to
    /// 1A 02), the SET menu (1A 05), which holds USB SEND, and the scope's
    /// on/off and output (27 10 to 27 13), which IWC runs itself. The list is
    /// from the CI-V guides of the IC-7300MK2, IC-9700, IC-7300 and IC-7100.</para>
    ///
    /// <para>One command that isn't allowed refuses the whole button, with the
    /// command named: half a button sent is a radio in a state nobody chose.</para>
    /// </summary>
    public static class CatButtonCommands
    {
        private static readonly Regex BandPrefix = new(@"^\s*(\d+(?:\.\d+)?c?m)\s*:", RegexOptions.IgnoreCase);

        /// <summary>
        /// The commands to send for <paramref name="band"/> (such as "20m"; null
        /// for none), and what is wrong with the text. The commands are only to
        /// be sent when the problems are empty.
        /// </summary>
        public static (IReadOnlyList<byte[]> Commands, IReadOnlyList<string> Problems) For(string? text, string? band)
        {
            var common = new List<byte[]>();
            var banded = new List<byte[]>();
            var problems = new List<string>();

            foreach (var raw in (text ?? "").Split('\n'))
            {
                var line = raw.Trim();
                string? lineBand = null;
                var m = BandPrefix.Match(line);
                if (m.Success)
                {
                    lineBand = m.Groups[1].Value;
                    line = line[m.Length..];
                }
                if (line.Trim(' ', '\t', ';').Length == 0) continue;

                if (!CivMacroCodec.TryParse(line, out var parsed, out var error))
                {
                    problems.Add(error);
                    continue;
                }
                foreach (var body in parsed)
                {
                    if (Problem(body) is { } problem) problems.Add(problem);
                    else if (lineBand is null) common.Add(body);
                    else if (band is not null && string.Equals(lineBand, band, StringComparison.OrdinalIgnoreCase)) banded.Add(body);
                }
            }

            common.AddRange(banded);
            return (common, problems);
        }

        /// <summary>Why this command can't be on a button, or null when it can.</summary>
        public static string? Problem(byte[] body)
        {
            string hex = CivMacroCodec.Describe(body);
            if (body.Length == 0) return "an empty command";
            if (body[0] == CivProtocol.Preamble)
                return $"{hex} starts with FE: leave out the FE FE, the two addresses and the FD, which IWC adds";
            if (RadioProfile.IsTransmitBody(body))
                return $"{hex} is not allowed: it could transmit";

            var (min, max) = Length(body[0], body.Length > 1 ? body[1] : -1);
            if (max == 0)
                return $"{hex} is not allowed: a button can only send receive and operating settings";
            if (body.Length < min)
                return $"{hex} has no setting in it, or not all of one: a button can only set things, not read them";
            if (body.Length > max)
                return $"{hex} is too long for that command";
            return null;
        }

        /// <summary>
        /// The shortest and longest whole command, in bytes, that sets this; (0, 0)
        /// when it isn't allowed. A shorter one is a read. <paramref name="sub"/> is
        /// the second byte, or -1 when there is none.
        /// </summary>
        private static (int Min, int Max) Length(byte cmd, int sub) => cmd switch
        {
            0x05 => (6, 6),                                  // frequency, 5 bytes
            0x06 => (2, 3),                                  // mode, and filter
            0x07 => sub is -1 or 0x00 or 0x01 or 0xA0 or 0xB0 ? (2, 2) : (0, 0),   // VFO A, B, A=B, A/B
            0x0D => (4, 4),                                  // duplex offset
            0x0F => sub is -1 or 0x00 or 0x01 or 0x10 or 0x11 or 0x12 ? (2, 2) : (0, 0),   // split, simplex, duplex
            0x10 => (2, 2),                                  // tuning step
            0x11 => (2, 2),                                  // attenuator
            0x12 => sub is -1 or 0x00 ? (3, 3) : (0, 0),     // receive antenna; other subs choose the transmit one
            0x13 => (2, 2),                                  // speak the frequency, mode, S meter
            0x14 => sub switch                               // levels, 2 bytes
            {
                -1 or 0x01 or 0x02 or 0x03 or 0x05 or 0x06 or 0x07 or 0x08 or 0x09 or 0x0A or 0x0B
                    or 0x0C or 0x0D or 0x0E or 0x0F or 0x12 or 0x15 or 0x19 => (4, 4),
                _ => (0, 0),
            },
            0x16 => sub switch                               // functions, 1 byte
            {
                -1 or 0x02 or 0x12 or 0x22 or 0x32 or 0x40 or 0x41 or 0x42 or 0x43 or 0x44 or 0x45
                    or 0x48 or 0x4F or 0x50 or 0x56 or 0x57 or 0x58 or 0x65 => (3, 3),
                _ => (0, 0),
            },
            0x1A => sub switch
            {
                -1 or 0x03 or 0x04 => (3, 3),                // filter width, AGC time
                0x06 => (3, 4),                              // data mode, and filter
                _ => (0, 0),
            },
            0x1B => sub is -1 or 0x00 or 0x01 ? (4, 5) : (0, 0),   // repeater tone, tone squelch
            0x21 => sub switch                               // RIT
            {
                -1 or 0x00 => (5, 5),
                0x01 or 0x02 => (3, 3),
                _ => (0, 0),
            },
            0x25 => sub is -1 or 0x00 or 0x01 ? (7, 7) : (0, 0),   // a VFO's frequency
            0x26 => sub is -1 or 0x00 or 0x01 ? (3, 5) : (0, 0),   // a VFO's mode, data, filter
            0x27 => sub switch                               // scope: mode, span, edge, hold, level, speed, VBW
            {
                -1 or 0x14 or 0x16 or 0x17 or 0x1A or 0x1D => (4, 4),
                0x15 => (8, 8),
                0x19 => (6, 6),
                _ => (0, 0),
            },
            _ => (0, 0),
        };
    }
}
