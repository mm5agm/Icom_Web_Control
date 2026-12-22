using Icom_Web_Control.Services.Civ;

namespace IcomWebControl.Tests;

/// <summary>
/// The memory scan: bare 08 (Memory mode), 0E 22 (start) and 0E 00 (stop), from
/// each model's CI-V reference. Nothing here has been near a real radio.
/// </summary>
public class MemoryScanProfileTests
{
    private static byte[] Frame(byte address, params byte[] body) =>
        CivProtocol.BuildFrame(address, CivProtocol.ControllerAddress, body);

    public static TheoryData<string> Models => new() { "IC-7300MK2", "IC-7300", "IC-7100", "IC-9700" };

    [Theory]
    [MemberData(nameof(Models))]
    public void EveryModelCanScan(string model)
    {
        var p = RadioProfile.ForModel(model)!;
        Assert.True(p.HasMemoryScan);
        Assert.True(p.Allows(Frame(0x00, 0x08)));
        Assert.True(p.Allows(Frame(0x00, 0x0E, 0x22)));
        Assert.True(p.Allows(Frame(0x00, 0x0E, 0x00)));
    }

    [Theory]
    [InlineData("IC-7100")]
    [InlineData("IC-9700")]
    public void OnlyTheMemoryScanIsAllowedWhereThereIsATable(string model)
    {
        var p = RadioProfile.ForModel(model)!;
        Assert.False(p.Allows(Frame(0x00, 0x08, 0x00, 0x01)));   // 08 with a channel: not used
        Assert.False(p.Allows(Frame(0x00, 0x0E, 0x01)));         // programmed scan
        Assert.False(p.Allows(Frame(0x00, 0x0E, 0xD3)));         // scan resume setting
    }
}
