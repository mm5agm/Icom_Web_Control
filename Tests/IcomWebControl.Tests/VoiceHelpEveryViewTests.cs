namespace IcomWebControl.Tests;

/// <summary>
/// The voice command list, with its Voice Setup link, opens from every page
/// that has a voice key: Classic's mic buttons and the Radio panel's VOICE key
/// (2026-12-03). Both pages have the dialog voice-control.js fills, and the
/// Radio panel wires a right-click on VOICE to it.
/// </summary>
public class VoiceHelpEveryViewTests
{
    [Theory]
    [InlineData("Pages/Index.cshtml")]
    [InlineData("Pages/RadioPanel.cshtml")]
    public void Page_has_the_command_list_with_a_Voice_Setup_link(string page)
    {
        var text = Read(page);
        Assert.Contains("id=\"voiceHelpDialog\"", text);
        Assert.Contains("id=\"voiceHelpBody\"", text);
        Assert.Contains("href=\"/voice-setup\"", text);
        Assert.Contains("css/voice-help.css", text);
    }

    [Fact]
    public void Radio_panel_VOICE_key_opens_the_list_on_right_click()
    {
        // Classic gets voice-control.js from _Layout; the Radio page has no layout.
        Assert.Contains("<script src=\"~/js/ui/voice-control.js", Read("Pages/RadioPanel.cshtml"));
        Assert.Contains("window[APP + 'Voice'] = { scan: scan, help: openVoiceHelp }", Read("core/js/ui/voice-control.js"));
        var adapter = Read("wwwroot/js/ui/radio-panel-icom.js");
        Assert.Contains("window.iwcVoice?.help()", adapter);
        Assert.Contains("'contextmenu'", adapter);
    }

    private static string Read(string rel) => File.ReadAllText(Path.Combine(RepoRoot(), rel));

    private static string RepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Icom_Web_Control.csproj"))) return dir.FullName;
        throw new DirectoryNotFoundException($"No Icom_Web_Control.csproj above {AppContext.BaseDirectory}.");
    }
}
