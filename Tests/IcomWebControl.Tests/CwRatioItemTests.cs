using Icom_Web_Control.Services.Civ;

namespace IcomWebControl.Tests;

/// <summary>
/// The keyer's Dot/Dash Ratio item per model, which CW Send times its pieces
/// by (YWC D#686). From each radio's CI-V manual; not yet read on a radio.
/// </summary>
public class CwRatioItemTests
{
    [Theory]
    [InlineData("IC-7300MK2", 221)]
    [InlineData("IC-7300", 161)]
    [InlineData("IC-9700", 224)]
    public void Mapped(string model, int item) => Assert.Equal(item, RadioProfile.ForModel(model)!.CwRatioItem);

    [Fact]
    public void Ic7100HasNone() => Assert.Null(RadioProfile.ForModel("IC-7100")!.CwRatioItem);
}
