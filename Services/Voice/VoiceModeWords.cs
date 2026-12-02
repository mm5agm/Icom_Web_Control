using Icom_Web_Control.Services.Civ;

namespace Icom_Web_Control.Services.Voice
{
    /// <summary>
    /// The mode words of the shipped English voice pack, one entry for each
    /// mode in the main page's mode dropdown, in the dropdown's order. Kept
    /// apart from <c>VoicePhraseStore</c> because it needs no Windows speech
    /// code. The same idea as Yaesu Web Control's, with the Icom mode list.
    /// Colin, 2026-12-02: Voice Setup's mode tiles should match the dropdown
    /// (DATA-U, DATA-L and so on), "ritty" is how RTTY is said, and "see
    /// double you" isn't needed.
    /// </summary>
    public static class VoiceModeWords
    {
        /// <summary>Every mode, in the order of the mode dropdown (Pages/Index.cshtml), then the modes only some models have.</summary>
        public static readonly IReadOnlyList<string> Order =
        [
            "LSB", "USB", "CW-U", "CW-L", "FM", "AM", "RTTY-L", "RTTY-U",
            "DATA-L", "DATA-U", "DATA-FM", "WFM", "DV",
        ];

        /// <summary>The mode as the dropdown shows it.</summary>
        public static string Label(string mode) => mode;

        /// <summary>
        /// Whether the radio's dropdown has the mode. WFM is on the IC-7100,
        /// DV on the IC-7100 and IC-9700 (RadioProfile.HasMode). Null model: show all.
        /// </summary>
        public static bool OnRadio(string mode, string? radioModel) =>
            radioModel == null || RadioProfile.OrDefault(radioModel).HasMode(mode);

        public static Dictionary<string, List<string>> Defaults() => new()
        {
            ["LSB"]     = ["l s b", "lower sideband"],
            ["USB"]     = ["u s b", "upper sideband"],
            ["CW-U"]    = ["c w", "c w upper"],
            ["CW-L"]    = ["c w lower"],
            ["FM"]      = ["f m"],
            ["AM"]      = ["a m"],
            ["RTTY-L"]  = ["ritty", "r t t y"],
            ["RTTY-U"]  = ["ritty upper", "r t t y upper"],
            ["DATA-L"]  = ["data lower", "data l"],
            ["DATA-U"]  = ["data", "data upper", "digital"],
            ["DATA-FM"] = ["data f m"],
            ["WFM"]     = ["wide f m"],
            // Not "digital voice": "digital" alone is DATA-U, and the engine
            // could stop at "digital" before the second word.
            ["DV"]      = ["d v"],
        };

        /// <summary>
        /// Brings an English pack up to the full mode list: adds the missing
        /// modes and words, and takes "see double you" out of CW-U when "c w"
        /// is there. A pack whose USB words aren't the English ones is left
        /// alone, so a translated pack keeps its own words.
        /// </summary>
        public static void AddToEnglishPack(Dictionary<string, List<string>> vocab)
        {
            if (!vocab.TryGetValue("USB", out var usb) || usb == null ||
                !usb.Any(w => string.Equals(w?.Trim(), "u s b", StringComparison.OrdinalIgnoreCase)))
                return;

            if (vocab.TryGetValue("CW-U", out var cw) && cw != null &&
                cw.Any(w => string.Equals(w?.Trim(), "c w", StringComparison.OrdinalIgnoreCase)))
                cw.RemoveAll(w => string.Equals(w?.Trim(), "see double you", StringComparison.OrdinalIgnoreCase));

            foreach (var (key, words) in Defaults())
            {
                if (!vocab.TryGetValue(key, out var have) || have == null)
                    vocab[key] = have = new List<string>();
                foreach (var w in words)
                    if (!have.Contains(w, StringComparer.OrdinalIgnoreCase))
                        have.Add(w);
            }
        }
    }
}
