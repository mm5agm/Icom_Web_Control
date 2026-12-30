using Icom_Web_Control.Services;

namespace Icom_Web_Control.Pages
{
    /// <summary>
    /// Radio-style front panel at /radio - a second view beside Classic. Same
    /// server state as Index; the page itself is drawn by the shared
    /// core/js/radio-panel module and fed by wwwroot/js/ui/radio-panel-icom.js.
    /// </summary>
    public class RadioPanelModel : IndexModel
    {
        public int MaxPowerW => 100;

        public RadioPanelModel(RadioStateService radioStateService, ISettingsService settingsService)
            : base(radioStateService, settingsService)
        {
        }

        /// <summary>
        /// True at /radio-s, the same page with a slider for each of the small
        /// knobs (its second route is added in Program.cs).
        /// </summary>
        public bool Sliders => string.Equals(
            PageContext?.HttpContext?.Request.Path.Value?.TrimEnd('/'), "/radio-s", StringComparison.OrdinalIgnoreCase);

        protected override string? ViewKey => Sliders ? Models.AppViews.RadioS : Models.AppViews.Radio;
    }
}
