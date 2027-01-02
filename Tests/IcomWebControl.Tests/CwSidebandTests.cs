using Icom_Web_Control.Services.Cw;

namespace IcomWebControl.Tests
{
    /// <summary>
    /// Zero-in, Auto and the list of all stations all go by this. Wrong, and
    /// they tune away from the station: this radio's ordinary CW has its carrier above the signal.
    /// </summary>
    public class CwSidebandTests
    {
        [Theory]
        [InlineData("CW-U", true)]
        [InlineData("CW-L", false)]
        public void Which_way_the_dial_goes(string mode, bool lower)
            => Assert.Equal(lower, CwReaderService.IsLowerSideband(mode));
    }
}
