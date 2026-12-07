namespace Icom_Web_Control.Services
{
    /// <summary>
    /// The choices the setup wizard offers, the same as the Settings page's
    /// Radio Model, Baud Rate and Band Plan boxes. Also what
    /// SetupWizardController checks a request against, so the wizard can only
    /// ever save a model, rate or band plan Settings could.
    /// </summary>
    public static class SetupWizardOptions
    {
        public sealed record Option(string Value, string Label, string? Note = null);

        public static readonly IReadOnlyList<Option> Models =
        [
            new("IC-7300MK2", "IC-7300 MkII", "100 W, HF, 6 m and 4 m (EU), band scope"),
            new("IC-7300", "IC-7300", "100 W, HF and 6 m, band scope"),
            new("IC-7100", "IC-7100 (under test)", "HF to 70 cm, no band scope; IWC doesn't transmit on it yet"),
            new("IC-9700", "IC-9700", "2 m, 70 cm and 23 cm, band scope; Main band only"),
        ];

        public static readonly IReadOnlyList<int> Bauds = [4800, 9600, 19200, 38400, 57600, 115200];

        public static readonly IReadOnlyList<Option> BandPlans =
        [
            new("Region1", "IARU Region 1: Europe, Africa, Middle East"),
            new("Region2", "IARU Region 2: the Americas"),
            new("Region3", "IARU Region 3: Asia-Pacific"),
            new("Japan", "Japan (JARL)"),
        ];

        /// <summary>
        /// The rate the wizard pre-selects, as the Settings page advises:
        /// 115200 on the original IC-7300 (no scope data below it) and the
        /// IC-9700, 19200 on the MkII and the IC-7100.
        /// </summary>
        public static int SuggestedBaud(string model) => model switch
        {
            "IC-7300" or "IC-9700" => 115200,
            _ => 19200,
        };

        public static bool IsModel(string? v) => Models.Any(m => m.Value == v);
        public static bool IsBaud(int v) => Bauds.Contains(v);
        public static bool IsBandPlan(string? v) => BandPlans.Any(b => b.Value == v);

        /// <summary>
        /// Looks like a callsign: letters, digits and '/', 3 to 15 long, with a
        /// digit and a letter (the wizard's cleanCallsign, core/js/setup).
        /// </summary>
        public static bool IsCallsign(string? v) =>
            v != null && System.Text.RegularExpressions.Regex.IsMatch(v, "^[A-Z0-9/]{3,15}$")
            && v.Any(char.IsDigit) && v.Any(char.IsLetter);
    }
}
