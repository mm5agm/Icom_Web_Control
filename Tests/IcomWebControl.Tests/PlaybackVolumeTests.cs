using Icom_Web_Control.Services.Audio;

namespace IcomWebControl.Tests;

/// <summary>Remote Audio warns when Windows has the radio's sound device muted or nearly off.</summary>
public sealed class PlaybackVolumeTests
{
    private const string Device = "Speakers (3- USB Audio Device)";

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(PlaybackVolume.LowPercent)]
    public void Low_volume_is_named_with_its_percent(int percent)
    {
        var warning = new PlaybackVolume(percent, false).Warning(Device);
        Assert.Contains(Device, warning);
        Assert.Contains($"{percent}%", warning);
    }

    [Theory]
    [InlineData(PlaybackVolume.LowPercent + 1)]
    [InlineData(50)]
    [InlineData(100)]
    public void Enough_volume_says_nothing(int percent) =>
        Assert.Null(new PlaybackVolume(percent, false).Warning(Device));

    [Fact]
    public void Muted_is_reported_whatever_the_volume() =>
        Assert.Contains("muted", new PlaybackVolume(80, true).Warning(Device));
}
