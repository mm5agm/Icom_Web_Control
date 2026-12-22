using System.Reflection;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;

namespace IcomWebControl.Tests;

/// <summary>
/// The radio's own scans (CI-V 0E) for the scan choice on every page: which
/// scans each model gets, the commands each scan sends, and stopping.
/// </summary>
public class IcomRadioScanTests
{
    [Fact]
    public void TheIc7300FamilyGetsEveryScanButModeSelect()
    {
        var kinds = IcomRadioScan.Kinds(RadioProfile.Ic7300Mk2);
        Assert.Contains("memory", kinds);
        Assert.Contains("select", kinds);
        Assert.Contains("programmed", kinds);
        Assert.Contains("fine-programmed", kinds);
        Assert.Contains("df-1m", kinds);
        Assert.Contains("fine-df", kinds);
        Assert.DoesNotContain("mode-select", kinds);
        Assert.Equal(new[] { "off", "on" }, IcomRadioScan.ResumeChoices(RadioProfile.Ic7300));
    }

    [Fact]
    public void TheIc7100GetsModeSelectToo()
    {
        var kinds = IcomRadioScan.Kinds(RadioProfile.Ic7100);
        Assert.Contains("mode-select", kinds);
        Assert.Equal(13, kinds.Count);
    }

    [Fact]
    public void TheIc9700GetsNone()
    {
        Assert.Empty(IcomRadioScan.Kinds(RadioProfile.Ic9700));
        Assert.Empty(IcomRadioScan.ResumeChoices(RadioProfile.Ic9700));
    }

    [Fact]
    public async Task AMemoryScanGoesToMemoryModeFirst()
    {
        var (radio, fake) = ScanRadio.Create("IC-7300MK2");
        var scan = new IcomRadioScan(radio, () => false, () => 7_074_000) { PollMs = 20 };
        Assert.Null(await scan.StartAsync("memory"));
        Assert.Equal(new[] { "mem", "0E 22" }, fake.Sent);
        Assert.True(scan.Current.Scanning);
        Assert.Equal(7_074_000, scan.Current.FrequencyHz);
        await scan.StopAsync();
        Assert.Equal("0E 00", fake.Sent[^1]);
        Assert.False(scan.Current.Scanning);
        Assert.Equal(IcomRadioScan.StopReason.Operator, scan.Current.StoppedBy);
    }

    [Fact]
    public async Task AProgrammedScanGoesToVfoMode()
    {
        var (radio, fake) = ScanRadio.Create("IC-7300MK2");
        var scan = new IcomRadioScan(radio, () => false, () => 0);
        Assert.Null(await scan.StartAsync("fine-programmed"));
        Assert.Equal(new[] { "vfo", "0E 12" }, fake.Sent);
        await scan.StopAsync();
    }

    [Fact]
    public async Task ADeltaFScanSetsTheSpanAndLeavesTheMode()
    {
        var (radio, fake) = ScanRadio.Create("IC-7300MK2");
        var scan = new IcomRadioScan(radio, () => false, () => 0);
        Assert.Null(await scan.StartAsync("df-50k"));
        Assert.Equal(new[] { "0E A4", "0E 03" }, fake.Sent);
        await scan.StopAsync();
    }

    [Fact]
    public async Task ARefusedSelectScanSaysSel()
    {
        var (radio, fake) = ScanRadio.Create("IC-7300MK2");
        fake.Refuse = 0x23;
        var scan = new IcomRadioScan(radio, () => false, () => 0);
        var why = await scan.StartAsync("select");
        Assert.Contains("SEL", why);
        Assert.False(scan.Current.Scanning);
        Assert.Equal(IcomRadioScan.StopReason.Error, scan.Current.StoppedBy);
    }

    [Fact]
    public async Task ModeSelectIsRefusedOnTheIc7300()
    {
        var (radio, fake) = ScanRadio.Create("IC-7300MK2");
        var scan = new IcomRadioScan(radio, () => false, () => 0);
        Assert.NotNull(await scan.StartAsync("mode-select"));
        Assert.Empty(fake.Sent);
    }

    [Fact]
    public async Task TransmittingEndsTheScan()
    {
        var (radio, _) = ScanRadio.Create("IC-7300MK2");
        bool tx = false;
        var scan = new IcomRadioScan(radio, () => tx, () => 0) { PollMs = 10 };
        Assert.Null(await scan.StartAsync("memory"));
        tx = true;
        for (int i = 0; i < 100 && scan.Current.Scanning; i++) await Task.Delay(10);
        Assert.False(scan.Current.Scanning);
        Assert.Equal(IcomRadioScan.StopReason.Transmit, scan.Current.StoppedBy);
    }

    [Fact]
    public async Task ResumeIsKeptAfterItIsSet()
    {
        var (radio, fake) = ScanRadio.Create("IC-7300MK2");
        var scan = new IcomRadioScan(radio, () => false, () => 0);
        Assert.Null(scan.Resume);
        Assert.Null(await scan.SetResumeAsync("on"));
        Assert.Equal("on", scan.Resume);
        Assert.Null(await scan.SetResumeAsync("off"));
        Assert.Equal(new[] { "0E D3", "0E D0" }, fake.Sent);
        Assert.NotNull(await scan.SetResumeAsync("time"));
    }

    /// <summary>A stand-in radio that records the scan and mode commands.</summary>
    public class ScanRadio : DispatchProxy
    {
        private string _model = "";
        public List<string> Sent { get; } = new();
        public byte? Refuse { get; set; }

        public static (IRadioController, ScanRadio) Create(string model)
        {
            var proxy = Create<IRadioController, ScanRadio>();
            var fake = (ScanRadio)(object)proxy;
            fake._model = model;
            return (proxy, fake);
        }

        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            switch (method!.Name)
            {
                case "get_ModelId": return _model;
                case "get_IsConnected": return true;
                case nameof(IRadioController.SetMemoryModeAsync):
                    Sent.Add((bool)args![0]! ? "mem" : "vfo");
                    return Task.FromResult(true);
                case nameof(IRadioController.RadioScanCodeAsync):
                    var sub = (byte)args![0]!;
                    Sent.Add($"0E {sub:X2}");
                    return Task.FromResult(sub != Refuse);
            }
            throw new NotSupportedException(method.Name);
        }
    }
}
