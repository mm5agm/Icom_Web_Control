namespace IcomWebControl.Tests;

/// <summary>The radio's scope SPEED (27 1A 00): what is sent, and what each answer is taken to mean.</summary>
public class ScopeSpeedTests
{
    private const byte Mk2 = 0xB6;

    private static async Task<(Icom_Web_Control.Services.CivRadioController, SimulatedRadioClient)> Connected(byte address = Mk2)
    {
        var bus = new SimulatedRadioClient(address);
        var (controller, _) = TestHost.NewController(bus);
        await controller.ConnectAsync();
        bus.Sent.Clear();
        return (controller, bus);
    }

    [Theory]
    [InlineData(0xB6)]
    [InlineData(0x94)]
    [InlineData(0xA2)]
    public async Task ItIsReadFromTheRadioOnceForSeveralPages(byte address)
    {
        var (controller, bus) = await Connected(address);
        bus.Replies["27 1A 00 FD"] = new byte[] { 0x27, 0x1A, 0x00, 0x02 };
        Assert.True(controller.HasScopeSpeed);
        Assert.Equal(2, await controller.GetScopeSpeedAsync());
        Assert.Equal(2, await controller.GetScopeSpeedAsync());
        Assert.Equal(new[] { $"FE FE {address:X2} E0 27 1A 00 FD" }, bus.SentHex);
    }

    [Fact]
    public async Task AnAcceptedChangeIsSentAndRemembered()
    {
        var (controller, bus) = await Connected();
        bus.Replies["27 1A 00 01 FD"] = new byte[] { 0xFB };
        Assert.True(await controller.SetScopeSpeedAsync(1));
        Assert.Equal(1, await controller.GetScopeSpeedAsync());
        Assert.Equal(new[] { "FE FE B6 E0 27 1A 00 01 FD" }, bus.SentHex);
    }

    [Fact]
    public async Task ARefusedChangeSaysSo()
    {
        var (controller, bus) = await Connected();
        bus.Replies["27 1A 00 00 FD"] = new byte[] { 0xFA };
        Assert.False(await controller.SetScopeSpeedAsync(0));
    }

    [Theory]
    [InlineData(new byte[] { 0xFA })]
    [InlineData(new byte[] { 0x27, 0x1A, 0x00 })]
    [InlineData(new byte[] { 0x27, 0x1A, 0x00, 0x07 })]
    public async Task AnAnswerThatMakesNoSenseIsUnknown(byte[] answer)
    {
        var (controller, bus) = await Connected();
        bus.Replies["27 1A 00 FD"] = answer;
        Assert.Equal(-1, await controller.GetScopeSpeedAsync());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public async Task ASpeedTheRadioDoesNotHaveIsNotSent(int speed)
    {
        var (controller, bus) = await Connected();
        Assert.False(await controller.SetScopeSpeedAsync(speed));
        Assert.Empty(bus.Sent);
    }
}
