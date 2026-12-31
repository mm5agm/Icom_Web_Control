namespace IcomWebControl.Tests;

/// <summary>
/// A page that opens while a meter is steady (the Gauges page) is told its value,
/// but only once the radio has given one: 0 would be a made-up reading.
/// </summary>
public class MeterSnapshotTests
{
    [Fact]
    public void Steady_meters_are_in_the_snapshot_once_read()
    {
        var (_, _, state) = TestHost.NewController();
        string[] meters = ["SMeterA", "IDDMeter", "VDDMeter"];
        Assert.DoesNotContain(state.GetClientStateSnapshot(), p => meters.Contains(p.Key));

        state.SMeterA = 0;
        state.IDDMeter = 12;
        state.VDDMeter = 180;

        var sent = state.GetClientStateSnapshot().Where(p => meters.Contains(p.Key)).ToDictionary(p => p.Key, p => p.Value);
        Assert.Equal(new Dictionary<string, object> { ["SMeterA"] = 0, ["IDDMeter"] = 12, ["VDDMeter"] = 180 }, sent);
    }
}
