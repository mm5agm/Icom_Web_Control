using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;

namespace IcomWebControl.Tests;

/// <summary>
/// The original IC-7300 only streams its scope over USB when CI-V USB Port is
/// "Unlink from [REMOTE]" (and at 115200 baud). IWC reads that setting at
/// connect (1A 05 00 74, read only) so a refused scope can name the cause.
/// Suggested by Paul VK2AHB (IWC D#51).
/// </summary>
public class Ic7300UsbPortTests
{
    private const byte Ic7300 = 0x94;
    private const byte Ic7300Mk2 = 0xB6;
    private const string UsbPortRead = "1A 05 00 74 FD";

    [Fact]
    public void LinkIsNamedAsTheCause()
    {
        var s = CivRadioController.ScopeRefusedReason(true, 115200, CivProtocol.CivUsbPortLink);
        Assert.Contains("is set to \"Link to [REMOTE]\"", s);
        Assert.Contains("Unlink from [REMOTE]\" first", s);
    }

    [Fact]
    public void LinkWinsOverALowBaudRate()
    {
        var s = CivRadioController.ScopeRefusedReason(true, 19200, CivProtocol.CivUsbPortLink);
        Assert.Contains("is set to \"Link to [REMOTE]\"", s);
    }

    [Theory]
    [InlineData(CivProtocol.CivUsbPortUnlink)]
    [InlineData(-1)]
    public void LowBaudKeepsTheBaudAdvice(int usbPort)
    {
        var s = CivRadioController.ScopeRefusedReason(true, 19200, usbPort);
        Assert.Contains("this connection is 19200", s);
    }

    [Fact]
    public void UnknownAt115200KeepsTheGeneralAdvice()
    {
        var s = CivRadioController.ScopeRefusedReason(true, 115200, -1);
        Assert.Contains("refused the scope waveform-output command", s);
    }

    [Fact]
    public void OtherModelsNeverGetTheIc7300Advice()
    {
        var s = CivRadioController.ScopeRefusedReason(false, 19200, CivProtocol.CivUsbPortLink);
        Assert.Contains("refused the scope waveform-output command", s);
    }

    [Fact]
    public async Task TheOriginalIc7300IsAsked()
    {
        var radio = new SimulatedRadioClient(Ic7300);
        var (controller, _, _, _) = TestHost.NewControllerWithHub(radio);
        await controller.ConnectAsync();
        Assert.Contains(radio.SentHex, h => h.EndsWith(UsbPortRead));
    }

    [Fact]
    public async Task TheMkIIIsNeverAsked()
    {
        // The MkII numbers its SET menu differently; 00 74 means something else there.
        var radio = new SimulatedRadioClient(Ic7300Mk2);
        var (controller, _, _, _) = TestHost.NewControllerWithHub(radio);
        await controller.ConnectAsync();
        Assert.DoesNotContain(radio.SentHex, h => h.EndsWith(UsbPortRead));
    }

    [Fact]
    public async Task ARefusedScopeOnLinkSaysSo()
    {
        var radio = new SimulatedRadioClient(Ic7300);
        radio.Replies[UsbPortRead] = new byte[] { 0x1A, 0x05, 0x00, 0x74, 0x00 };
        radio.Replies["27 11 01 FD"] = new byte[] { CivProtocol.AckNg };
        var (controller, _, _, _) = TestHost.NewControllerWithHub(radio);
        await controller.ConnectAsync();
        Assert.Contains("Link to [REMOTE]\", and the radio", controller.GetScopeDiagnostics().BlockedReason);
    }

    [Fact]
    public async Task ARefusedScopeOnUnlinkDoesNotBlameLink()
    {
        var radio = new SimulatedRadioClient(Ic7300);
        radio.Replies[UsbPortRead] = new byte[] { 0x1A, 0x05, 0x00, 0x74, 0x01 };
        radio.Replies["27 11 01 FD"] = new byte[] { CivProtocol.AckNg };
        var (controller, _, _, _) = TestHost.NewControllerWithHub(radio);
        await controller.ConnectAsync();
        var reason = controller.GetScopeDiagnostics().BlockedReason;
        Assert.NotNull(reason);
        Assert.DoesNotContain("is set to \"Link to [REMOTE]\"", reason);
    }
}
