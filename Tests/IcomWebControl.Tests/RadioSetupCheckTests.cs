using System.Reflection;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.RadioSetup;

namespace IcomWebControl.Tests;

/// <summary>
/// The Radio setup check: which settings each radio gets, what counts as wrong,
/// what "Set it for me" sends, and that everything is read back.
/// </summary>
public class RadioSetupCheckTests
{
    private static (FakeRadio Fake, RadioSetupCheck Check) New(string model = "IC-7300MK2", bool fullNetwork = false, bool transmitting = false, bool networkTransmit = false)
    {
        var radio = DispatchProxy.Create<IRadioController, FakeRadio>();
        var fake = (FakeRadio)(object)radio;
        fake.Model = model;
        return (fake, new RadioSetupCheck(radio, fullNetwork, RadioVfo.A, () => transmitting, networkTransmit));
    }

    [Theory]
    [InlineData("IC-7300MK2", false, "data-mod,data-filter,data-off-mod,network-control")]
    [InlineData("IC-7300", false, "data-mod,data-filter,data-off-mod")]
    [InlineData("IC-9700", false, "data-mod,data-filter,data-off-mod")]
    [InlineData("IC-7100", false, "data-filter")]
    [InlineData("IC-7300MK2", true, "data-filter,network-control")]
    [InlineData("STUB", false, "")]
    public void EachRadioGetsItsOwnItems(string model, bool fullNetwork, string ids) =>
        Assert.Equal(ids, string.Join(",", New(model, fullNetwork).Check.Ids));

    // Over the network the radio's transmit sound comes from LAN.
    [Fact]
    public async Task TransmittingOverTheNetworkNeedsLan()
    {
        var (fake, check) = New(fullNetwork: true, networkTransmit: true);
        Assert.Null(check.LeftOut);
        fake.Menu[85] = [1];
        fake.Menu[84] = [3];
        var got = await check.ReadAllAsync();
        Assert.Equal(("fix", "LAN"), (got.Single(i => i.Id == "data-mod").State, got.Single(i => i.Id == "data-mod").Want));
        Assert.Equal("optional", got.Single(i => i.Id == "data-off-mod").State);
        Assert.Equal("ok", (await check.SetAsync("data-mod")).Item!.State);
        Assert.Equal(new[] { "menu 85=5" }, fake.Sets);
        // Not on a radio whose timer hasn't been tested.
        Assert.DoesNotContain("data-mod", New("IC-9700", true, networkTransmit: true).Check.Ids);
    }

    [Fact]
    public void WhatIsLeftOutIsSaid()
    {
        Assert.Null(New().Check.LeftOut);
        Assert.Contains("network", New(fullNetwork: true).Check.LeftOut);
        Assert.Contains("IC-7100", New("IC-7100").Check.LeftOut);
    }

    [Theory]
    [InlineData("IC-7300MK2", 85, 0, "fix")]       // MIC
    [InlineData("IC-7300MK2", 85, 1, "ok")]        // USB
    [InlineData("IC-7300MK2", 85, 3, "ok")]        // MIC,USB
    [InlineData("IC-7300MK2", 85, 5, "fix")]       // LAN
    [InlineData("IC-7300", 67, 1, "fix")]          // ACC
    [InlineData("IC-7300", 67, 3, "ok")]           // USB
    [InlineData("IC-9700", 116, 5, "fix")]         // LAN
    [InlineData("IC-7300MK2", 85, 9, "unread")]    // not a choice
    public async Task DataModNeedsUsb(string model, int item, byte value, string state)
    {
        var (fake, check) = New(model);
        fake.Menu[item] = new[] { value };
        var got = (await check.ReadAllAsync()).Single(i => i.Id == "data-mod");
        Assert.Equal(state, got.State);
        Assert.Empty(fake.Sets);
    }

    [Theory]
    [InlineData("IC-7300MK2", "data-mod", 85, 1)]
    [InlineData("IC-7300", "data-mod", 67, 3)]
    [InlineData("IC-9700", "data-mod", 116, 3)]
    [InlineData("IC-7300MK2", "data-off-mod", 84, 3)]
    [InlineData("IC-7300", "data-off-mod", 66, 4)]
    [InlineData("IC-9700", "data-off-mod", 115, 4)]
    [InlineData("IC-7300MK2", "network-control", 108, 1)]
    public async Task SettingSendsTheRadiosOwnValueAndReadsItBack(string model, string id, int item, byte value)
    {
        var (fake, check) = New(model);
        fake.Menu[item] = new byte[] { 0 };
        var r = await check.SetAsync(id);
        Assert.Null(r.Error);
        Assert.Equal("ok", r.Item!.State);
        Assert.Equal(new[] { $"menu {item}={value}" }, fake.Sets);
    }

    [Fact]
    public async Task ASettingTheRadioIgnoresIsNotReportedAsDone()
    {
        var (fake, check) = New();
        fake.Menu[85] = new byte[] { 0 };
        fake.IgnoreSets = true;
        var r = await check.SetAsync("data-mod");
        Assert.Equal("The radio still has MIC.", r.Error);
        Assert.Equal("fix", r.Item!.State);
    }

    [Theory]
    [InlineData("DATA-U", 350, "fix")]
    [InlineData("DATA-L", 1200, "fix")]
    [InlineData("DATA-U", 2400, "ok")]
    [InlineData("DATA-U", 3600, "ok")]
    [InlineData("DATA-U", -1, "unread")]
    [InlineData("USB", 350, "manual")]
    [InlineData("CW-U", 500, "manual")]
    public async Task TheFilterIsOnlyJudgedInADataMode(string mode, int hz, string state)
    {
        var (fake, check) = New();
        (fake.Mode, fake.WidthHz) = (mode, hz);
        Assert.Equal(state, (await check.ReadAllAsync()).Single(i => i.Id == "data-filter").State);
    }

    [Fact]
    public async Task ANarrowFilterIsOpenedToTheWidest()
    {
        var (fake, check) = New("IC-7100");
        (fake.Mode, fake.WidthHz) = ("DATA-U", 350);
        Assert.Null((await check.SetAsync("data-filter")).Error);
        Assert.Equal(new[] { "width 3600" }, fake.Sets);
    }

    [Fact]
    public async Task NothingIsSentWhenItShouldNotBe()
    {
        var (tx, onAir) = New(transmitting: true);
        tx.Menu[85] = new byte[] { 0 };
        Assert.Contains("transmitting", (await onAir.SetAsync("data-mod")).Error);

        var (silent, unread) = New();
        Assert.NotNull((await unread.SetAsync("data-mod")).Error);           // no answer to the read

        Assert.NotNull((await unread.SetAsync("usb-send")).Error);           // not one of ours

        silent.Menu[85] = new byte[] { 1 };
        Assert.Null((await unread.SetAsync("data-mod")).Error);              // right already

        Assert.Empty(tx.Sets);
        Assert.Empty(silent.Sets);
    }

    [Fact]
    public async Task FromAnotherModeItOpensTheDataFilterAndStaysThere()
    {
        var (fake, check) = New();
        (fake.Mode, fake.Fil) = ("CW-U", 2);
        fake.Widths["CW-U"] = 250;
        fake.Widths["DATA-U"] = 350;

        var before = (await check.ReadAllAsync()).Single(i => i.Id == "data-filter");
        Assert.Equal(("manual", "3600 Hz"), (before.State, before.Want));
        Assert.Contains("CW-U", before.Note);
        Assert.Empty(fake.Sets);                                   // checking never changes the mode

        var r = await check.SetAsync("data-filter");
        Assert.Null(r.Error);
        Assert.Equal(("ok", "3600 Hz"), (r.Item!.State, r.Item.Now));
        Assert.Equal("The radio is in USB-D now. It was in CW-U.", r.Item.Note);
        Assert.Equal(new[] { "mode DATA-U", "width 3600" }, fake.Sets);
        Assert.Equal(250, fake.Widths["CW-U"]);                    // CW's own filter is left alone
    }

    [Fact]
    public async Task FromAnotherModeAFilterThatHasTheWidthIsLeftAlone()
    {
        var (fake, check) = New();
        fake.Mode = "USB";
        fake.Widths["DATA-U"] = 3600;
        Assert.Equal("ok", (await check.SetAsync("data-filter")).Item!.State);
        Assert.Equal(new[] { "mode DATA-U" }, fake.Sets);
    }

    [Fact]
    public async Task FromAnotherModeTheModeAndFilComeBackWhenTheWidthIsNotTaken()
    {
        var (fake, check) = New();
        (fake.Mode, fake.Fil, fake.IgnoreSets, fake.ModeChangePicksFil1) = ("USB", 3, true, true);
        fake.Widths["DATA-U"] = 350;
        var r = await check.SetAsync("data-filter");
        Assert.Equal("The radio still has 350 Hz.", r.Error);
        Assert.Equal(("manual", "3600 Hz"), (r.Item!.State, r.Item.Want));
        Assert.Equal(("USB", 3), (fake.Mode, fake.Fil));
    }

    [Fact]
    public async Task AWidthThatIsOkCanStillBeChanged()
    {
        var (fake, check) = New();
        Assert.Equal("3600 Hz", (await check.SetAsync("data-filter", choice: "3600 Hz")).Item!.Now);
        Assert.Equal("2700 Hz", (await check.SetAsync("data-filter", choice: "2700 Hz")).Item!.Now);
        Assert.Equal(new[] { "width 3600", "width 2700" }, fake.Sets);

        fake.Sets.Clear();
        Assert.NotNull((await check.SetAsync("data-filter", choice: "350 Hz")).Error);     // not on the list
        Assert.NotNull((await check.SetAsync("data-mod", choice: "LAN")).Error);           // nothing to choose there
        Assert.Empty(fake.Sets);
    }

    [Fact]
    public async Task AModeThatDoesNotComeBackIsSaid()
    {
        var (fake, check) = New();
        (fake.Mode, fake.StuckInData, fake.IgnoreSets) = ("USB", true, true);
        fake.Widths["DATA-U"] = 350;
        var r = await check.SetAsync("data-filter");
        Assert.Equal("The radio still has 350 Hz. The radio didn't go back to USB: choose USB again.", r.Error);
        Assert.Equal("manual", r.Item!.State);
    }

    [Fact]
    public async Task WithNoFilterNumberNothingIsSent()
    {
        var (fake, check) = New();
        (fake.Mode, fake.Fil) = ("USB", -1);
        Assert.NotNull((await check.SetAsync("data-filter")).Error);
        Assert.Empty(fake.Sets);
    }

    /// <summary>A radio with a menu, a mode and a filter width for each mode. Any other call fails the test.</summary>
    public class FakeRadio : DispatchProxy
    {
        public string Model = "IC-7300MK2";
        public string Mode = "DATA-U";
        public Dictionary<string, int> Widths { get; } = new();
        public int WidthHz { get => Widths.GetValueOrDefault(Mode, 3000); set => Widths[Mode] = value; }
        public int Fil = 1;
        public bool ModeChangePicksFil1;
        public bool StuckInData;
        public bool IgnoreSets;
        public Dictionary<int, byte[]> Menu { get; } = new();
        public List<string> Sets { get; } = new();

        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            switch (method!.Name)
            {
                case "get_ModelId": return Model;
                case nameof(IRadioController.GetModeAsync): return Task.FromResult(Mode);
                case nameof(IRadioController.SetModeAsync):
                    Sets.Add($"mode {args![1]}");
                    if (!StuckInData || Mode != "DATA-U") Mode = (string)args[1]!;
                    if (ModeChangePicksFil1) Fil = 1;
                    return Task.CompletedTask;
                case nameof(IRadioController.GetSelectedFilterAsync): return Task.FromResult(Fil);
                case nameof(IRadioController.SetSelectedFilterAsync):
                    Fil = (int)args![1]!;
                    return Task.CompletedTask;
                case nameof(IRadioController.GetIfFilterWidthHzAsync): return Task.FromResult(WidthHz);
                case nameof(IRadioController.SetIfFilterWidthHzAsync):
                    Sets.Add($"width {args![1]}");
                    if (!IgnoreSets) WidthHz = (int)args[1]!;
                    return Task.CompletedTask;
                case nameof(IRadioController.ReadMenuItemAsync):
                    return Task.FromResult(Menu.TryGetValue((int)args![0]!, out var v) ? v : null);
                case nameof(IRadioController.WriteMenuItemAsync):
                    Sets.Add($"menu {args![0]}={string.Join(" ", (byte[])args[1]!)}");
                    if (!IgnoreSets) Menu[(int)args[0]!] = (byte[])args[1]!;
                    return Task.FromResult<bool?>(true);
                default: throw new InvalidOperationException($"The check must not call {method.Name}.");
            }
        }
    }
}
