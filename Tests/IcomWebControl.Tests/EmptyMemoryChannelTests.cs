using Icom_Web_Control.Models;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using Xunit;

namespace IcomWebControl.Tests;

/// <summary>
/// On an empty memory channel an IC-7300MK2 answers a frequency read with
/// 03 FF, and everything else as usual (measured 2026-12-27). IWC took that for
/// no answer, dropped the link and could not reconnect until someone changed
/// channel on the radio.
/// </summary>
public class EmptyMemoryChannelTests
{
    private const string ReadFrequency = "03 FD";
    private static readonly byte[] EmptyChannel = { 0x03, 0xFF };
    private static readonly byte[] Refused = { 0xFA };
    private static readonly byte[] On7074 = { 0x03, 0x00, 0x40, 0x07, 0x07, 0x00 };

    private static async Task<bool> Until(Func<bool> condition, int ms = 10_000)
    {
        var until = DateTime.UtcNow.AddMilliseconds(ms);
        while (!condition() && DateTime.UtcNow < until) await Task.Delay(20);
        return condition();
    }

    private static int FrequencyReads(SimulatedRadioClient bus) =>
        bus.Sent.ToArray().Count(f => f.Length > 4 && CivRecording.Hex(f[4..]) == ReadFrequency);

    [Fact]
    public async Task Connects_on_an_empty_channel_and_says_so_until_a_channel_with_a_frequency()
    {
        var bus = new SimulatedRadioClient(0xB6);
        bus.Replies[ReadFrequency] = EmptyChannel;
        var (controller, state) = TestHost.NewController(bus);
        await controller.StartAsync(default);
        try
        {
            Assert.True(await Until(() => state.EmptyMemoryChannel));
            Assert.True(state.IsConnected);
            Assert.Equal("", state.ConnectionStatusText);
            // Programs asking for the frequency get "none", not 0 Hz.
            Assert.Equal(-1, await controller.GetFrequencyHzAsync(RadioVfo.A));

            bus.Replies[ReadFrequency] = On7074;
            Assert.True(await Until(() => !state.EmptyMemoryChannel));
            Assert.Equal(7_074_000, state.FrequencyA);
            Assert.True(state.IsConnected);
        }
        finally { await controller.StopAsync(default); }
    }

    [Fact]
    public async Task Landing_on_an_empty_channel_keeps_the_link_and_the_last_frequency()
    {
        var bus = new SimulatedRadioClient(0xB6);
        bus.Replies[ReadFrequency] = On7074;
        var (controller, state) = TestHost.NewController(bus);
        await controller.StartAsync(default);
        try
        {
            Assert.True(await Until(() => state.IsConnected && state.FrequencyA == 7_074_000));
            bus.Replies[ReadFrequency] = EmptyChannel;
            Assert.True(await Until(() => state.EmptyMemoryChannel));

            // Well past the five misses that drop a link.
            int from = FrequencyReads(bus);
            bool dropped = false;
            Assert.True(await Until(() => { dropped |= !state.IsConnected || !bus.IsOpen; return FrequencyReads(bus) >= from + 12; }, 20_000));
            Assert.False(dropped);
            Assert.Equal(7_074_000, state.FrequencyA);
        }
        finally { await controller.StopAsync(default); }
    }

    [Fact]
    public async Task A_radio_that_stops_giving_its_frequency_still_drops_the_link()
    {
        var bus = new SimulatedRadioClient(0xB6);
        bus.Replies[ReadFrequency] = EmptyChannel;
        var (controller, state) = TestHost.NewController(bus);
        await controller.StartAsync(default);
        try
        {
            Assert.True(await Until(() => state.EmptyMemoryChannel));
            bus.Replies[ReadFrequency] = Refused;
            Assert.True(await Until(() => !state.IsConnected, 20_000));
            Assert.False(state.EmptyMemoryChannel);
        }
        finally { await controller.StopAsync(default); }
    }

    [Theory]
    [InlineData(new byte[] { 0x03, 0xFF }, true)]
    [InlineData(new byte[] { 0x03 }, false)]
    [InlineData(new byte[] { 0x04, 0xFF }, false)]
    [InlineData(new byte[] { 0x03, 0x00, 0x40, 0x07, 0x07, 0x00 }, false)]
    public void Only_03_FF_is_an_empty_channel(byte[] body, bool expected) =>
        Assert.Equal(expected, CivProtocol.IsEmptyChannelReply(new CivFrame { To = 0xE0, From = 0xB6, Body = body }));
}
