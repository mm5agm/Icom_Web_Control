using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Icom_Web_Control.Pages
{
    // SSB voice keyer: buttons that play the radio's Voice TX memories T1-T8
    // (CI-V 28 00 0n). TRANSMITS, from a button press only. The work is in
    // core/js/voicekeyer and /api/voicekeyer (VoiceKeyerController).
    public class VoiceKeyerModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
