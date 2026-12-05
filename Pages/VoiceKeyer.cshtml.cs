using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Icom_Web_Control.Pages
{
    // Voice Keyer: one page, two places the messages can live, chosen at the
    // top. "This computer": .wav files played over USB audio while IWC keys
    // the radio (core/js/pcvoicekeyer, /api/pc-voice-keyer). "The radio": its
    // Voice TX memories T1-T8 on the SD card, played with CI-V 28 00 0n
    // (core/js/voicekeyer, /api/voicekeyer). Both TRANSMIT, from a button press only.
    public class VoiceKeyerModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
