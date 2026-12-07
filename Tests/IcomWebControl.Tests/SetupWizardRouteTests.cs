using Icom_Web_Control.Services;

namespace IcomWebControl.Tests;

// A user who can't connect should be offered the setup wizard, not only the
// long Settings page. The pages' connection messages link to it and the tray
// has a Setup wizard item. IWC keeps retrying the port, and a switched-off
// radio looks the same as a wrong port, so it doesn't open the wizard itself.
public class SetupWizardRouteTests
{
    [Fact]
    public void The_setup_url_is_the_wizard_on_this_host()
    {
        Assert.Equal("http://localhost:8080/setup", LaunchPage.SetupAt("http://localhost:8080"));
        Assert.Equal("http://localhost:8081/setup", LaunchPage.SetupAt("http://localhost:8081/"));
    }

    [Fact]
    public void The_connection_messages_offer_the_wizard()
    {
        string js = Read("wwwroot/js/ui/site.js");
        Assert.Contains("window.location.href = \"/setup\";", js);
        Assert.DoesNotContain("window.location.href = \"/Settings\";", js);
        Assert.Contains("path === \"/settings\" || path === \"/setup\"", js);
        Assert.Contains("<a href='/setup' id='initErrorSetupLink'", js);
        Assert.Contains("<a href='/setup' id='initDetailSetupLink'", js);
        Assert.Contains("<a href='/Settings#radio-cat'", js);
    }

    // Most users never find the tray icon, so Settings has the wizard as the
    // first thing in its tab row: a link, outside the tab list.
    [Fact]
    public void Settings_has_a_setup_wizard_tab_before_the_tabs()
    {
        string page = Read("Pages/Settings.cshtml");
        int link = page.IndexOf("<a href=\"/setup\" id=\"settingsSetupWizardTab\"", StringComparison.Ordinal);
        int nav = page.IndexOf("<nav id=\"settingsTabs\"", StringComparison.Ordinal);
        Assert.True(link > 0, "Setup wizard tab missing");
        Assert.True(nav > link, "the wizard tab comes before the tab list, not inside it");
        Assert.Contains("<span>Setup wizard</span>", page);
    }

    [Fact]
    public void The_tray_menu_opens_the_wizard()
    {
        string src = Read("Services/SystemTrayService.cs");
        Assert.Contains("new ToolStripMenuItem(\"Setup wizard\"", src);
        Assert.Contains("LaunchPage.SetupAt(_portInfo.RootUrl)", src);
    }

    private static string Read(string file) => File.ReadAllText(Path.Combine(FindRepoRoot(), file));

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Icom_Web_Control.csproj"))) dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("repo root");
    }
}
