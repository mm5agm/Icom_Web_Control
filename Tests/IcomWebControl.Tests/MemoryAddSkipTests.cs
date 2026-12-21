using Icom_Web_Control.Controllers;
using RadioWebControl.Core.Models;

namespace IcomWebControl.Tests;

/// <summary>
/// Export to Radio (Add) leaves out a memory the radio already holds with the
/// same frequency and mode. Until this, Import followed by Export (Add) copied
/// every channel a second time (seen on the IC-7300MK2, 2026-12-21).
/// </summary>
public class MemoryAddSkipTests
{
    private static AppMemory M(string label, long hz, string mode) => new() { Label = label, FrequencyHz = hz, Mode = mode };

    [Fact]
    public void Skips_a_memory_with_the_same_frequency_and_mode()
    {
        var onRadio = new[] { (14_074_000L, "DATA-U"), (7_100_000L, "LSB") };
        var list = new[]
        {
            M("Same", 14_074_000, "DATA-U"),
            M("OtherMode", 14_074_000, "USB"),
            M("OtherFreq", 7_101_000, "LSB"),
            M("SameLsb", 7_100_000, "LSB"),
        };

        var (toWrite, skipped) = MemoryController.SkipAlreadyOnRadio(list, onRadio);

        Assert.Equal(2, skipped);
        Assert.Equal(new[] { "OtherMode", "OtherFreq" }, toWrite.Select(m => m.Label));
    }

    [Fact]
    public void Compares_modes_ignoring_case_and_counts_no_mode_as_USB()
    {
        var onRadio = new[] { (14_074_000L, "data-u"), (14_250_000L, "USB") };
        var list = new[] { M("A", 14_074_000, "DATA-U"), M("B", 14_250_000, "") };

        var (toWrite, skipped) = MemoryController.SkipAlreadyOnRadio(list, onRadio);

        Assert.Empty(toWrite);
        Assert.Equal(2, skipped);
    }

    [Fact]
    public void Writes_everything_when_the_radio_is_empty()
    {
        var list = new[] { M("A", 14_074_000, "USB"), M("B", 7_074_000, "DATA-U") };

        var (toWrite, skipped) = MemoryController.SkipAlreadyOnRadio(list, Array.Empty<(long, string)>());

        Assert.Equal(2, toWrite.Count);
        Assert.Equal(0, skipped);
    }
}
