using Icom_Web_Control.Services.RadioMenu;

namespace IcomWebControl.Tests;

/// <summary>
/// The front panel save on the IC-7300, IC-7100 and IC-9700, which have no
/// SET menu table: each radio's own preamp and attenuator settings from its
/// CI-V manual, no IP+ where the radio cannot read it, the VHF/UHF bands for
/// the per-band settings, and a file that holds only the front panel.
/// </summary>
public class FrontPanelAllIcomsTests
{
    private static readonly DateTime T0 = new(2026, 12, 9, 12, 0, 0);

    private static RadioKnob K(string model, string key) => RadioKnobs.TableFor(model)!.Single(k => k.Key == key);

    [Theory]
    [InlineData("IC-7300")]
    [InlineData("IC-7300MK2")]
    [InlineData("IC-7100")]
    [InlineData("IC-9700")]
    public void Every_IWC_radio_has_a_front_panel_table(string model)
    {
        var knobs = RadioKnobs.TableFor(model);
        Assert.NotNull(knobs);
        Assert.Contains(model, RadioKnobs.Models);
        // The keys are unique, and every command passes the port check.
        Assert.Equal(knobs!.Count, knobs.Select(k => k.Key).Distinct().Count());
        Assert.All(knobs, k => Assert.True(RadioKnobs.IsPanelCommand(k.Command, k.Sub), $"{model} {k.Name}"));
    }

    [Theory]
    [InlineData("IC-7300")]
    [InlineData("IC-7300MK2")]
    [InlineData("IC-7100")]
    [InlineData("IC-9700")]
    public void Nothing_that_transmits_is_in_any_table(string model)
    {
        var knobs = RadioKnobs.TableFor(model)!;
        Assert.DoesNotContain(knobs, k => k.Command == 0x16 && k.Sub == 0x46); // VOX on
        Assert.DoesNotContain(knobs, k => k.Command == 0x1C);                  // PTT, tuner
        Assert.DoesNotContain(knobs, k => k.Command == 0x17);                  // CW send
        Assert.DoesNotContain(knobs, k => k.Command == 0x14 && k.Sub == 0x01); // AF gain (volume)
    }

    [Fact]
    public void The_port_check_still_refuses_transmit_commands_with_every_table_joined()
    {
        Assert.False(RadioKnobs.IsPanelCommand(0x16, 0x46));
        Assert.False(RadioKnobs.IsPanelCommand(0x1C, 0x00));
        Assert.False(RadioKnobs.IsPanelCommand(0x1C, 0x01));
        Assert.False(RadioKnobs.IsPanelCommand(0x17, 0x00));
        Assert.False(RadioKnobs.IsPanelCommand(0x14, 0x01));
    }

    [Fact]
    public void The_original_IC7300_matches_the_MK2()
    {
        var mk1 = RadioKnobs.TableFor("IC-7300")!;
        var mk2 = RadioKnobs.TableFor("IC-7300MK2")!;
        Assert.Equal(mk2.Select(k => (k.Key, k.Command, k.Sub, k.Scope)), mk1.Select(k => (k.Key, k.Command, k.Sub, k.Scope)));
        Assert.Equal(0x20, RadioKnobs.Encode(K("IC-7300", "ATT"), "20dB", out _));
    }

    [Fact]
    public void IC7100_attenuator_is_12_dB_and_has_no_IP_plus()
    {
        var att = K("IC-7100", "ATT");
        Assert.Equal(0x12, RadioKnobs.Encode(att, "12dB", out _));
        Assert.Null(RadioKnobs.Encode(att, "20dB", out var error));
        Assert.Contains("12dB", error);
        Assert.Equal("12dB", att.Show(0x12));
        Assert.DoesNotContain(RadioKnobs.TableFor("IC-7100")!, k => k.Key == "IPPLUS");
        Assert.Equal("P.AMP2", K("IC-7100", "PREAMP").Show(2));
    }

    [Fact]
    public void IC9700_has_10_dB_attenuator_four_preamp_settings_and_no_IP_plus()
    {
        var att = K("IC-9700", "ATT");
        Assert.Equal(0x10, RadioKnobs.Encode(att, "10dB", out _));
        Assert.False(RadioKnobs.IsValue(att, 0x20));
        var preamp = K("IC-9700", "PREAMP");
        Assert.Equal(["OFF", "P.AMP", "EXT P.AMP", "P.AMP+EXT"], preamp.Choices!.Select(c => c.Name));
        Assert.Equal(3, RadioKnobs.Encode(preamp, "P.AMP+EXT", out _));
        Assert.Equal(RadioKnobScope.Band, preamp.Scope);
        Assert.DoesNotContain(RadioKnobs.TableFor("IC-9700")!, k => k.Key == "IPPLUS");
    }

    [Theory]
    [InlineData(144_174_000L, "2m")]
    [InlineData(145_500_000L, "2m")]
    [InlineData(432_200_000L, "70cm")]
    [InlineData(1_296_200_000L, "23cm")]
    [InlineData(150_000_000L, "GEN")]
    public void VHF_and_UHF_bands_are_named(long hz, string band) => Assert.Equal(band, RadioKnobs.BandOf(hz));

    [Fact]
    public void A_file_line_reads_back_on_the_radio_it_was_saved_from()
    {
        var file = RadioMenuLoad.Parse("[File]\nRadio = IC-9700\n\n[Front panel]\nPREAMP (2m) = P.AMP+EXT   ; CI-V 16 02\nATT (70cm) = 10dB\nMIC GAIN = 40%\n");
        var preamp = file.Items.Single(i => i.Name.StartsWith("PREAMP"));
        Assert.Equal("knob:PREAMP@2m", preamp.Address);
        var knob = RadioKnobs.ByAddress(preamp.Address, "IC-9700", out var where);
        Assert.Equal("2m", where);
        Assert.Equal(3, RadioKnobs.Encode(knob!, preamp.Value, out _));
        Assert.NotNull(RadioKnobs.ByName("MIC GAIN"));
        Assert.Equal("IP+", RadioKnobs.ByName("IP+")!.Name);
    }

    [Fact]
    public void A_front_panel_only_file_says_so_and_loads()
    {
        var knob = K("IC-7100", "MIC");
        var ini = RadioMenuFile.ToIni("IC-7100", T0, Array.Empty<RadioMenuReading>())
            + RadioKnobs.ToIni([new RadioKnobReading(knob, 128), new RadioKnobReading(K("IC-7100", "ATT"), 0x12, "40m")]);
        Assert.Contains("front panel settings", ini);
        Assert.DoesNotContain("the radio's own SET menu", ini);
        var file = RadioMenuLoad.Parse(ini);
        Assert.Equal("IC-7100", file.Radio);
        Assert.All(file.Items, i => Assert.True(RadioKnobs.IsKnobAddress(i.Address)));
        Assert.Contains(file.Items, i => i.Address == "knob:ATT@40m" && i.Value == "12dB");
    }

    [Fact]
    public void The_reminder_compares_levels_on_a_radio_with_no_menu_table()
    {
        var ini = RadioMenuFile.ToIni("IC-9700", T0, Array.Empty<RadioMenuReading>())
            + RadioKnobs.ToIni([new RadioKnobReading(K("IC-9700", "MIC"), 128)]);
        var newest = new RadioMenuSaveInfo("x.ini", T0, ini);
        var live = new Dictionary<string, int?> { ["knob:MIC"] = 26 };
        var result = RadioMenuReminder.Check(newest, T0.AddDays(1), "IC-9700", live);
        Assert.Equal("changed", result.Kind);
        var (ask, _, _) = RadioMenuReminder.ExitCheck(newest, T0.AddDays(1), "IC-9700", live);
        Assert.True(ask);
    }

    [Fact]
    public void Only_the_MK2_counts_as_tested()
    {
        Assert.True(RadioKnobs.Tested("IC-7300MK2"));
        Assert.False(RadioKnobs.Tested("IC-7300"));
        Assert.False(RadioKnobs.Tested("IC-7100"));
        Assert.False(RadioKnobs.Tested("IC-9700"));
    }
}
