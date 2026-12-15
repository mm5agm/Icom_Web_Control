// Voice control is only in the Windows build.
#if WINDOWS
using Icom_Web_Control.Services.Voice;

namespace IcomWebControl.Tests;

/// <summary>
/// The shipped pack's whole-MHz words: 2 m and 70 cm, digit by digit, and the v13
/// upgrade of a pack saved by an older build. Nothing here touches a radio.
/// </summary>
public class VoiceMhzPackTests
{
    private static Dictionary<string, List<string>> Mhz() => VoiceMhzWords.Defaults();

    [Theory]
    [InlineData("144", "one four four")]
    [InlineData("144", "one forty four")]
    [InlineData("144", "one hundred forty four")]
    [InlineData("144", "one hundred and forty four")]
    [InlineData("148", "one four eight")]
    [InlineData("430", "four three zero")]
    [InlineData("432", "four thirty two")]
    [InlineData("440", "four hundred and forty")]
    [InlineData("450", "four fifty")]
    [InlineData("14", "fourteen")]
    [InlineData("14", "one four")]
    [InlineData("50", "five zero")]
    [InlineData("10", "one zero")]
    [InlineData("7", "seven")]
    public void Shipped_pack_has_the_phrase(string mhz, string phrase) =>
        Assert.Contains(phrase, Mhz()[mhz]);

    [Fact]
    public void No_phrase_means_two_frequencies()
    {
        var seen = new Dictionary<string, string>();
        foreach (var (key, words) in Mhz())
            foreach (var w in words)
            {
                Assert.False(seen.TryGetValue(w, out var other), $"\"{w}\" is both {other} and {key}");
                seen[w] = key;
            }
    }

    [Fact]
    public void Single_digits_stay_single_words() =>
        Assert.Equal(["seven"], Mhz()["7"]);

    private static Dictionary<string, List<string>> OldEnglishPack() => new()
    {
        ["14"] = ["fourteen", "my fourteen"],
        ["21"] = ["twenty one"],
    };

    [Fact]
    public void Upgrade_adds_to_an_english_pack_and_keeps_the_users_words()
    {
        var mhz = OldEnglishPack();
        VoiceMhzWords.AddToEnglishPack(mhz);
        Assert.Equal(["fourteen", "my fourteen", "one four"], mhz["14"]);
        Assert.Contains("one forty four", mhz["144"]);
        Assert.Contains("four thirty two", mhz["432"]);
        Assert.Equal(["seven"], mhz["7"]);
    }

    [Fact]
    public void Upgrade_twice_adds_nothing_more()
    {
        var mhz = OldEnglishPack();
        VoiceMhzWords.AddToEnglishPack(mhz);
        int count = mhz.Sum(kv => kv.Value.Count);
        VoiceMhzWords.AddToEnglishPack(mhz);
        Assert.Equal(count, mhz.Sum(kv => kv.Value.Count));
    }

    [Fact]
    public void Upgrade_leaves_a_translated_pack_alone()
    {
        var mhz = new Dictionary<string, List<string>> { ["14"] = ["vierzehn"] };
        VoiceMhzWords.AddToEnglishPack(mhz);
        Assert.Single(mhz);
        Assert.Equal(["vierzehn"], mhz["14"]);
    }
}

public class VoiceMhzMigrationTests
{
    [Fact]
    public void A_v12_pack_moves_to_v13_with_the_new_words()
    {
        var config = VoicePhraseStore.BuildDefaults();
        config.Version = 12;
        config.SetFrequency.Mhz = new() { ["14"] = ["fourteen"] };
        VoicePhraseStore.MigrateToV13(config);
        Assert.Equal(13, config.Version);
        Assert.Contains("one four four", config.SetFrequency.Mhz["144"]);
    }

    [Fact]
    public void Shipped_defaults_are_v17() =>
        Assert.Equal(17, VoicePhraseStore.BuildDefaults().Version);

    [Fact]
    public void V14_drops_oh_unless_it_is_the_only_zero()
    {
        var config = VoicePhraseStore.BuildDefaults();
        config.SetFrequency.FracDigits = ["zero", "oh", "one"];
        VoicePhraseStore.MigrateToV14(config);
        Assert.Equal(14, config.Version);
        Assert.Equal(["zero", "one"], config.SetFrequency.FracDigits);

        config.SetFrequency.FracDigits = ["oh", "one"];
        VoicePhraseStore.MigrateToV14(config);
        Assert.Contains("oh", config.SetFrequency.FracDigits);
    }

    [Fact]
    public void V15_drops_mega_hertz_unless_it_is_the_only_word()
    {
        var config = VoicePhraseStore.BuildDefaults();
        config.SetFrequency.Megahertz = ["megahertz", "mega hertz"];
        VoicePhraseStore.MigrateToV15(config);
        Assert.Equal(15, config.Version);
        Assert.Equal(["megahertz"], config.SetFrequency.Megahertz);

        config.SetFrequency.Megahertz = ["mega hertz"];
        VoicePhraseStore.MigrateToV15(config);
        Assert.Equal(["mega hertz"], config.SetFrequency.Megahertz);
    }

    [Fact]
    public void V16_adds_every_mode_and_v17_the_vhf_bands()
    {
        var config = VoicePhraseStore.BuildDefaults();
        config.SetMode.Vocabulary = new() { ["USB"] = ["u s b"], ["CW-U"] = ["c w", "see double you"] };
        config.SetBand.Vocabulary = new() { ["20"] = ["twenty metres"] };
        VoicePhraseStore.MigrateToV16(config);
        VoicePhraseStore.MigrateToV17(config);
        Assert.Equal(17, config.Version);
        foreach (var key in VoiceModeWords.Order) Assert.True(config.SetMode.Vocabulary.ContainsKey(key), key);
        Assert.DoesNotContain("see double you", config.SetMode.Vocabulary["CW-U"]);
        Assert.Contains("two metres", config.SetBand.Vocabulary["2"]);
        Assert.Contains("seventy centimetres", config.SetBand.Vocabulary["70"]);
    }
}
#endif
