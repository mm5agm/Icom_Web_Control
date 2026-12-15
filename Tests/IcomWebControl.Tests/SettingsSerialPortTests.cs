using Icom_Web_Control.Pages;

namespace IcomWebControl.Tests;

/// <summary>
/// The Settings page accepts the port the operator chose: a COM port on
/// Windows, a /dev path on a Mac, Linux or a Pi (manual section 2.4 tells
/// Mac users to choose /dev/cu.*). It used to refuse anything but COM.
/// </summary>
public class SettingsSerialPortTests
{
    [Theory]
    [InlineData("COM3", true)]
    [InlineData("com12", true)]
    [InlineData("/dev/cu.SLAB_USBtoUART", false)]
    [InlineData("", true)]
    [InlineData("   ", false)]
    [InlineData(null, true)]
    public void WindowsTakesOnlyComPorts(string? port, bool ok) =>
        Assert.Equal(ok && !string.IsNullOrWhiteSpace(port), SettingsModel.IsValidSerialPort(port, windows: true));

    [Theory]
    [InlineData("/dev/cu.SLAB_USBtoUART", true)]
    [InlineData("/dev/cu.usbserial-1420", true)]
    [InlineData("/dev/ttyUSB0", true)]
    [InlineData("/dev/serial/by-id/usb-Silicon_Labs_CP2102_USB_to_UART_Bridge-if00-port0", true)]
    [InlineData("COM3", false)]
    [InlineData("", false)]
    public void MacLinuxAndPiTakeDevicePaths(string port, bool ok) =>
        Assert.Equal(ok, SettingsModel.IsValidSerialPort(port, windows: false));
}
