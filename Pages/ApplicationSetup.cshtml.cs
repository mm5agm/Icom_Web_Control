using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Icom_Web_Control.Services;

namespace Icom_Web_Control.Pages
{
    public class ApplicationSetupModel : PageModel
    {
        private readonly ISettingsService _settingsService;

        public ApplicationSetupModel(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        /// <summary>True when this browser is not on the PC running IWC: the command lines are read-only.</summary>
        public bool CommandLinesLocked => !ExternalAppCommandLines.FromThisPc(HttpContext);

        // App 1 (default: WSJT-X)
        [BindProperty]
        public bool ShowApp1Button { get; set; }

        [BindProperty]
        public string App1Name { get; set; } = "WSJT-X";

        [BindProperty]
        public string App1CommandLine { get; set; } = string.Empty;

        // App 2 (default: JTAlert)
        [BindProperty]
        public bool ShowApp2Button { get; set; }

        [BindProperty]
        public string App2Name { get; set; } = "JTAlert";

        [BindProperty]
        public string App2CommandLine { get; set; } = string.Empty;

        // App 3 (default: Log4OM)
        [BindProperty]
        public bool ShowApp3Button { get; set; }

        [BindProperty]
        public string App3Name { get; set; } = "Log4OM";

        [BindProperty]
        public string App3CommandLine { get; set; } = string.Empty;

        // App 4 (default: GridTracker)
        [BindProperty]
        public bool ShowApp4Button { get; set; }

        [BindProperty]
        public string App4Name { get; set; } = "GridTracker";

        [BindProperty]
        public string App4CommandLine { get; set; } = string.Empty;

        // App 5 (default: Fldigi)
        [BindProperty]
        public bool ShowApp5Button { get; set; }

        [BindProperty]
        public string App5Name { get; set; } = "Fldigi";

        [BindProperty]
        public string App5CommandLine { get; set; } = string.Empty;

        // App 6 (default: JS8Call)
        [BindProperty]
        public bool ShowApp6Button { get; set; }

        [BindProperty]
        public string App6Name { get; set; } = "JS8Call";

        [BindProperty]
        public string App6CommandLine { get; set; } = string.Empty;

        // WSJT-X UDP Settings
        [BindProperty]
        public string WsjtxUdpAddress { get; set; } = "127.0.0.1";

        [BindProperty]
        public int WsjtxUdpPort { get; set; } = 2237;

        [BindProperty]
        public bool WsjtxOnAnotherPc { get; set; }

        // Logger buttons (Models/LoggerApps.cs), keyed by logger id. A Show box
        // left unticked posts nothing, so a missing id means hidden.
        [BindProperty]
        public Dictionary<string, bool> LoggerShow { get; set; } = new();

        [BindProperty]
        public Dictionary<string, string> LoggerCommandLine { get; set; } = new();

        public async Task OnGetAsync()
        {
            var settings = await _settingsService.GetSettingsAsync();

            // App 1
            ShowApp1Button = settings.ShowWsjtxButton;
            App1Name = settings.App1Name;
            App1CommandLine = settings.WsjtxCommandLine;

            // App 2
            ShowApp2Button = settings.ShowJtalertButton;
            App2Name = settings.App2Name;
            App2CommandLine = settings.JtalertCommandLine;

            // App 3
            ShowApp3Button = settings.ShowLog4omButton;
            App3Name = settings.App3Name;
            App3CommandLine = settings.Log4omCommandLine;

            // App 4
            ShowApp4Button = settings.ShowGridtrackerButton;
            App4Name = settings.App4Name;
            App4CommandLine = settings.GridtrackerCommandLine;

            // App 5
            ShowApp5Button = settings.ShowFldigiButton;
            App5Name = settings.App5Name;
            App5CommandLine = settings.FldigiCommandLine;

            // App 6
            ShowApp6Button = settings.ShowJs8callButton;
            App6Name = settings.App6Name;
            App6CommandLine = settings.Js8callCommandLine;

            foreach (var app in Models.LoggerApps.All)
            {
                LoggerShow[app.Id] = Models.LoggerApps.Show(settings, app);
                LoggerCommandLine[app.Id] = Models.LoggerApps.CommandLine(settings, app);
            }

            // UDP Settings
            WsjtxUdpAddress = settings.WsjtxUdpAddress;
            WsjtxUdpPort = settings.WsjtxUdpPort;
            WsjtxOnAnotherPc = settings.WsjtxOnAnotherPc;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var settings = await _settingsService.GetSettingsAsync();
            var savedCommandLines = ExternalAppCommandLines.Take(settings);

            // App 1
            settings.ShowWsjtxButton = ShowApp1Button;
            settings.App1Name = App1Name;
            settings.WsjtxCommandLine = App1CommandLine;

            // App 2
            settings.ShowJtalertButton = ShowApp2Button;
            settings.App2Name = App2Name;
            settings.JtalertCommandLine = App2CommandLine;

            // App 3
            settings.ShowLog4omButton = ShowApp3Button;
            settings.App3Name = App3Name;
            settings.Log4omCommandLine = App3CommandLine;

            // App 4
            settings.ShowGridtrackerButton = ShowApp4Button;
            settings.App4Name = App4Name;
            settings.GridtrackerCommandLine = App4CommandLine;

            // App 5
            settings.ShowFldigiButton = ShowApp5Button;
            settings.App5Name = App5Name;
            settings.FldigiCommandLine = App5CommandLine;

            // App 6
            settings.ShowJs8callButton = ShowApp6Button;
            settings.App6Name = App6Name;
            settings.Js8callCommandLine = App6CommandLine;

            foreach (var app in Models.LoggerApps.All)
            {
                Models.LoggerApps.SetShow(settings, app, LoggerShow.TryGetValue(app.Id, out var show) && show);
                // A box the browser didn't send (an old page) keeps what was saved.
                if (LoggerCommandLine.TryGetValue(app.Id, out var line))
                    Models.LoggerApps.SetCommandLine(settings, app, line);
            }

            // UDP Settings
            settings.WsjtxUdpAddress = WsjtxUdpAddress;
            settings.WsjtxUdpPort = WsjtxUdpPort;
            settings.WsjtxOnAnotherPc = WsjtxOnAnotherPc;

            // Only a browser on this PC may change the programs IWC starts.
            bool keptCommandLines = !ExternalAppCommandLines.FromThisPc(HttpContext)
                && ExternalAppCommandLines.Restore(settings, savedCommandLines);

            await _settingsService.SaveSettingsAsync(settings);

            TempData["Message"] = keptCommandLines
                ? ExternalAppCommandLines.NotThisPcMessage
                : "Application settings saved successfully.";
            return RedirectToPage();
        }
    }
}
