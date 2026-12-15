// Voice control is only in the Windows build.
#if WINDOWS
using Icom_Web_Control.Models;
using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Voice;

namespace IcomWebControl.Tests;

/// <summary>
/// 2 m and 70 cm band words (pack v14): on Voice Setup only for radios that
/// tune them, written "70 cm", and added to English packs only.
/// </summary>
public class VoiceBandWordsTests
{
    private static VoicePhrasesConfig Pack() => new()
    {
        SetBand = new()
        {
            Triggers = ["go to"],
            Vocabulary = new()
            {
                ["20"] = ["twenty metres"], ["4"] = ["four metres"],
                ["2"] = ["two metres"], ["70"] = ["seventy centimetres"],
            },
        },
    };

    private static IReadOnlyList<string> BandWords(string model) =>
        VoiceSetupCatalog.Find(VoiceSetupCatalog.Build(Pack(), hz => RadioProfile.OrDefault(model).CanTune(hz), model), "bands")!.Words;

    [Fact]
    public void The_IC_7100_shows_2_m_and_70_cm()
    {
        var words = BandWords("IC-7100");
        Assert.Contains("two metres", words);
        Assert.Contains("seventy centimetres", words);
    }

    [Fact]
    public void The_IC_7300MK2_has_no_2_m_or_70_cm()
    {
        var words = BandWords("IC-7300MK2");
        Assert.Contains("twenty metres", words);
        Assert.DoesNotContain("two metres", words);
        Assert.DoesNotContain("seventy centimetres", words);
    }

    [Fact]
    public void Seventy_is_centimetres()
    {
        Assert.Equal("70 cm", VoiceBandWords.Name("70"));
        Assert.Equal("2 m", VoiceBandWords.Name("2"));
        Assert.Equal("70 centimetres", VoiceBandWords.Spoken(70));
        Assert.Equal("17 metres", VoiceBandWords.Spoken(17));
    }

    [Fact]
    public void The_only_word_for_70_cm_says_70_cm()
    {
        var r = VoiceSetupNotForMe.Remove(Pack(), "bands", "seventy centimetres");
        Assert.Contains("only word for 70 cm", r.Note);
    }

    [Fact]
    public void An_English_pack_gets_both_once_and_keeps_its_own()
    {
        var vocab = new Dictionary<string, List<string>> { ["20"] = ["twenty metres"], ["2"] = ["two meter"] };
        VoiceBandWords.AddToEnglishPack(vocab);
        VoiceBandWords.AddToEnglishPack(vocab);
        Assert.Equal(["two meter", "two metres"], vocab["2"]);
        Assert.Equal(["seventy centimetres"], vocab["70"]);
    }

    [Fact]
    public void A_translated_pack_is_left_alone()
    {
        var vocab = new Dictionary<string, List<string>> { ["20"] = ["zwanzig meter"] };
        VoiceBandWords.AddToEnglishPack(vocab);
        Assert.False(vocab.ContainsKey("2"));
        Assert.False(vocab.ContainsKey("70"));
    }

    private static VoiceSetupGroup Numbers(string model)
    {
        var pack = new VoicePhrasesConfig
        {
            SetFrequency = new() { Triggers = ["tune to"], Megahertz = ["megahertz"], Point = ["point"],
                FracDigits = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"],
                Mhz = VoiceMhzWords.Defaults() },
        };
        return VoiceSetupCatalog.Find(VoiceSetupCatalog.Build(pack, hz => RadioProfile.OrDefault(model).CanTune(hz), model), "numbers")!;
    }

    [Fact]
    public void Number_tiles_name_only_the_MHz_the_radio_tunes()
    {
        var hf = Numbers("IC-7300MK2");
        Assert.DoesNotContain(hf.Tiles, t => t.Uses.Contains("144 MHz") || t.Uses.Contains("430 MHz"));
        Assert.Contains(hf.Tiles, t => t.Uses.Contains("14 MHz"));

        var vu = Numbers("IC-7100");
        Assert.Contains(vu.Tiles, t => t.Uses.Contains("144 MHz"));
        Assert.Contains(vu.Tiles, t => t.Uses.Contains("432 MHz"));
    }
}
#endif
