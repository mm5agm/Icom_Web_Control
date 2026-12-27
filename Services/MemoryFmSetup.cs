using Icom_Web_Control.Services.Civ;
using RadioWebControl.Core.Models;

namespace Icom_Web_Control.Services
{
    /// <summary>
    /// A memory's CTCSS tones and repeater shift, sent to the radio when the
    /// memory is recalled (IWC D#318). Only for FM, only on the operating VFO,
    /// and only the parts the memory has: an empty one leaves the radio alone.
    /// Nothing here transmits.
    /// </summary>
    public static class MemoryFmSetup
    {
        public const string Simplex = "simplex", Minus = "minus", Plus = "plus";

        public const int ToneMinTenths = 670, ToneMaxTenths = 2541, OffsetMaxHz = 9_999_900;

        public static bool IsFm(string? mode) => mode is "FM" or "DATA-FM";

        private static bool IsTone(int? tenths) => tenths is >= ToneMinTenths and <= ToneMaxTenths;

        /// <summary>
        /// What to do with the radio's two tone switches: TONE sends a tone, TSQL
        /// sends one and keeps the receiver shut until it hears the same one. An
        /// Icom can't send one tone and listen for another, so when a memory asks
        /// for two the one it sends is right and the receiver is left open. Null
        /// leaves that switch alone.
        /// </summary>
        public static (bool? Tone, bool? Tsql, int Tenths) Tones(int? tx, int? rx)
        {
            if (tx != 0 && !IsTone(tx)) tx = null;
            if (rx != 0 && !IsTone(rx)) rx = null;
            if (tx == null && rx == null) return (null, null, 0);
            if (rx > 0 && (tx == null || tx == rx)) return (false, true, rx.Value);
            if (tx > 0) return (true, false, tx.Value);
            if (tx == 0) return (false, false, 0);
            return (null, false, 0);   // only "receive: none" was given
        }

        /// <summary>The transmit offset, signed. Null when the memory has no shift, or a shift and no offset.</summary>
        public static int? SignedOffsetHz(AppMemory m) => m.RepeaterShift switch
        {
            Simplex => 0,
            Minus when m.RepeaterOffsetHz is > 0 and <= OffsetMaxHz => -m.RepeaterOffsetHz.Value,
            Plus when m.RepeaterOffsetHz is > 0 and <= OffsetMaxHz => m.RepeaterOffsetHz.Value,
            _ => null,
        };

        /// <summary>The shift and offset between a channel's receive and transmit frequencies.</summary>
        public static (string? Shift, int? OffsetHz) ShiftBetween(long rxHz, long txHz)
        {
            long d = txHz - rxHz;
            if (d == 0) return (Simplex, null);
            return Math.Abs(d) > OffsetMaxHz ? (null, null) : (d < 0 ? Minus : Plus, (int)Math.Abs(d));
        }

        /// <summary>
        /// Call before the memory's mode and frequency are set. A shift made with
        /// split needs both VFOs, and a radio showing one of its own memory channels
        /// refuses to make them equal (IC-7300MK2, 2026-12-27), so put it on the VFO.
        /// </summary>
        public static async Task PrepareAsync(IRadioController radio, RadioStateService state,
            RadioVfo vfo, AppMemory m, CancellationToken ct = default)
        {
            var profile = RadioProfile.OrDefault(radio.ModelId);
            if (IsFm(m.Mode) && SignedOffsetHz(m) is not (null or 0)
                && profile.HasToneFrequency && !profile.HasDuplex
                && (state.ActiveVfo == 1) == (vfo == RadioVfo.B))
                await radio.SelectVfoAsync(vfo, ct);
        }

        /// <summary>Send it. Returns what the operator should know, or null when all of it went in.</summary>
        public static async Task<string?> ApplyAsync(IRadioController radio, RadioStateService state,
            RadioVfo vfo, AppMemory m, CancellationToken ct = default)
        {
            var (tone, tsql, tenths) = Tones(m.ToneTxTenths, m.ToneRxTenths);
            int? offset = SignedOffsetHz(m);
            bool hasTones = tone != null || tsql != null;
            if (!IsFm(m.Mode) || (!hasTones && string.IsNullOrEmpty(m.RepeaterShift))) return null;
            if ((state.ActiveVfo == 1) != (vfo == RadioVfo.B)) return null;

            var profile = RadioProfile.OrDefault(radio.ModelId);
            if (!profile.HasToneFrequency) return "IWC can't set the tone or shift on this radio yet.";

            string? note = null;
            if (hasTones)
            {
                // Both off first, so the old tone is never left on with a new switch.
                if (tone != null) await radio.SetRepeaterToneAsync(false, ct);
                await radio.SetToneSquelchAsync(false, ct);
                bool ok = true;
                if (tsql == true)
                {
                    await radio.SetToneSquelchTenthsHzAsync(tenths, ct);
                    ok = await radio.GetToneSquelchTenthsHzAsync(ct) == tenths;
                    if (ok) await radio.SetToneSquelchAsync(true, ct);
                }
                else if (tone == true)
                {
                    await radio.SetRepeaterToneTenthsHzAsync(tenths, ct);
                    ok = await radio.GetRepeaterToneTenthsHzAsync(ct) == tenths;
                    if (ok) await radio.SetRepeaterToneAsync(true, ct);
                }
                if (!ok) note = FormattableString.Invariant($"The radio didn't take the {tenths / 10.0:0.0} Hz tone, so its tone is off.");
                if (tone != null)
                {
                    state.CtcssMode = !ok || tenths == 0 ? "00" : tsql == true ? "02" : "01";
                    if (ok && tenths > 0) state.CtcssTone = tenths.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
            }

            if (offset == null && (m.RepeaterShift is Minus or Plus))
                note = (note == null ? "" : note + " ") + "This memory has a shift but no offset, so the shift wasn't changed.";
            if (offset is int hz && !await ApplyShiftAsync(radio, state, profile, vfo, m.FrequencyHz, hz, ct))
                note = (note == null ? "" : note + " ") + "The radio didn't take the repeater shift.";
            return note;
        }

        private static async Task<bool> ApplyShiftAsync(IRadioController radio, RadioStateService state,
            RadioProfile profile, RadioVfo vfo, long rxHz, int offsetHz, CancellationToken ct)
        {
            if (profile.HasDuplex)
            {
                await radio.SetSplitAsync(false, ct);
                if (!await radio.SetDuplexAsync(offsetHz, ct)) return false;
            }
            else if (offsetHz == 0)
            {
                await radio.SetSplitAsync(false, ct);
            }
            else
            {
                // No duplex on a 7300: the other VFO holds the transmit frequency.
                // Made equal first, so it has this VFO's mode and tone as well.
                long txHz = rxHz + offsetHz;
                if (txHz < profile.MinHz || txHz > profile.MaxHz) return false;
                var other = vfo == RadioVfo.B ? RadioVfo.A : RadioVfo.B;
                if (!await radio.EqualizeVfosAsync(ct)) return false;
                await radio.SetFrequencyHzAsync(other, txHz, ct);
                if (await radio.GetFrequencyHzAsync(other, ct) != txHz) return false;
                if (other == RadioVfo.B) state.FrequencyB = txHz; else state.FrequencyA = txHz;
                await radio.SetSplitAsync(true, ct);
            }
            state.FmShiftDir = offsetHz == 0 ? "0" : offsetHz > 0 ? "1" : "2";
            if (offsetHz != 0) state.FmOffsetHz = Math.Abs(offsetHz);
            return true;
        }
    }
}
