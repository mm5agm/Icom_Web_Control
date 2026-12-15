namespace IcomWebControl.Tests;

/// <summary>
/// The Radio view's TUNE key (D#51, 2026-12-06) transmits, so it takes two
/// presses, is left off on a model under test, and is the only route there to
/// the tune endpoint. ATU only switches the tuner in or out.
/// </summary>
public class RadioViewTuneTests
{
    private static string Read(string rel)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Icom_Web_Control.csproj")))
                return File.ReadAllText(Path.Combine(dir.FullName, rel));
        throw new DirectoryNotFoundException("No Icom_Web_Control.csproj above the test folder.");
    }

    private static readonly string Panel = Read("wwwroot/js/ui/radio-panel-icom.js");

    [Fact]
    public void Tune_is_left_off_on_a_model_under_test()
    {
        Assert.Contains("...(cfg.txBlocked ? [] : [{ id: 'tune'", Panel);
        Assert.Contains("txBlocked: @(Model.Profile.TransmitBlocked", Read("Pages/RadioPanel.cshtml"));
    }

    [Fact]
    public void Tune_is_sent_only_from_the_two_press_handler()
    {
        // Two sends: stop while tuning, and the second press. Both are in tunePress.
        var start = Panel.IndexOf("function tunePress()", StringComparison.Ordinal);
        Assert.True(start > 0);
        var body = Panel.Substring(start, Panel.IndexOf("// ---- the turned knobs", start, StringComparison.Ordinal) - start);
        var all = Panel.Split("/api/cat/atu/tune").Length - 1;
        var inHandler = body.Split("/api/cat/atu/tune").Length - 1;
        Assert.Equal(2, all);
        Assert.Equal(2, inHandler);
        Assert.Contains("if (!tuneArmed)", body);
        Assert.Contains("case 'tune': return tunePress();", Panel);
    }

    [Fact]
    public void Atu_key_only_switches_the_tuner()
    {
        Assert.Contains("case 'atu': return post('/api/cat/atu', { enabled: !r.atu });", Panel);
    }
}
