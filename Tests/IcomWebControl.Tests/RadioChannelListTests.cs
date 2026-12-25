using System.Collections.Concurrent;
using Icom_Web_Control.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace IcomWebControl.Tests;

/// <summary>
/// The radio's own channels are read in the background soon after it connects,
/// so M▸VFO opens at once (IWC D#318).
/// </summary>
public class RadioChannelListTests
{
    private sealed class FakeRadio
    {
        public volatile bool Connected = true, Transmitting, Silent;
        public volatile string Model = "IC-7300";
        public readonly ConcurrentQueue<int> Asked = new();
        public readonly ConcurrentDictionary<int, long> Hz = new() { [1] = 7_074_000, [3] = 14_025_000 };
        public Func<int, Task>? BeforeAnswer;
        public HashSet<int> Deaf = new();

        public async Task<RadioMemoryChannel?> Read(int ch, CancellationToken ct)
        {
            Asked.Enqueue(ch);
            var held = Hz.TryGetValue(ch, out var hz) ? new RadioMemoryChannel { Channel = ch, FrequencyHz = hz, Mode = "USB" }
                : new RadioMemoryChannel { Channel = ch, IsEmpty = true };
            if (BeforeAnswer != null) await BeforeAnswer(ch);
            return Silent || Deaf.Contains(ch) ? null : held;
        }
    }

    private static RadioChannelList List(FakeRadio r, int settleMs = 0, int gapMs = 0) =>
        new(r.Read, () => r.Connected, () => r.Transmitting, () => r.Model, NullLogger<RadioChannelList>.Instance)
        { SettleMs = settleMs, GapMs = gapMs, TickMs = 10 };

    private static async Task<bool> Until(Func<bool> condition, int ms = 10_000)
    {
        var until = DateTime.UtcNow.AddMilliseconds(ms);
        while (!condition() && DateTime.UtcNow < until) await Task.Delay(10);
        return condition();
    }

    [Theory]
    [InlineData("IC-7300", 99)]
    [InlineData("IC-7100", 495)]
    public async Task Read_after_connecting_without_being_asked(string model, int count)
    {
        var r = new FakeRadio { Model = model, Connected = false };
        var list = List(r);
        await list.StartAsync(default);
        try
        {
            await Task.Delay(100);
            Assert.Empty(r.Asked);
            r.Connected = true;
            Assert.True(await Until(() => r.Asked.Count == count));

            var (channels, misses) = await list.GetAsync();
            Assert.Equal(Enumerable.Range(1, count), channels.Select(c => c.Channel));
            Assert.Equal(14_025_000, channels[2].FrequencyHz);
            Assert.Equal(0, misses);
            await Task.Delay(100);
            Assert.Equal(count, r.Asked.Count);   // neither the list nor time reads them again
        }
        finally { await list.StopAsync(default); }
    }

    [Fact]
    public async Task Waits_for_the_radio_to_settle()
    {
        var r = new FakeRadio();
        var list = List(r, settleMs: 60_000);
        await list.StartAsync(default);
        try
        {
            await Task.Delay(150);
            Assert.Empty(r.Asked);
            Assert.Equal(99, (await list.GetAsync()).Channels.Count);   // but not when somebody asks
        }
        finally { await list.StopAsync(default); }
    }

    [Fact]
    public async Task Background_reading_waits_while_transmitting()
    {
        var r = new FakeRadio { Transmitting = true };
        var list = List(r);
        await list.StartAsync(default);
        try
        {
            await Task.Delay(150);
            Assert.Empty(r.Asked);
            r.Transmitting = false;
            Assert.True(await Until(() => r.Asked.Count == 99));
        }
        finally { await list.StopAsync(default); }
    }

    [Fact]
    public async Task Asking_joins_the_background_reading_and_drops_its_gaps()
    {
        var r = new FakeRadio();
        var list = List(r, gapMs: 300);   // 99 channels would take half a minute
        await list.StartAsync(default);
        try
        {
            Assert.True(await Until(() => r.Asked.Count >= 2));
            var both = await Task.WhenAll(list.GetAsync(), list.GetAsync()).WaitAsync(TimeSpan.FromSeconds(10));
            Assert.All(both, b => Assert.Equal(99, b.Channels.Count));
            Assert.Equal(99, r.Asked.Count);
        }
        finally { await list.StopAsync(default); }
    }

    [Fact]
    public async Task Read_again_reads_them_all_again()
    {
        var r = new FakeRadio();
        var list = List(r);
        await list.GetAsync();
        r.Hz[2] = 3_573_000;   // changed at the front panel
        Assert.True((await list.GetAsync()).Channels[1].IsEmpty);
        Assert.Equal(3_573_000, (await list.GetAsync(fresh: true)).Channels[1].FrequencyHz);
        Assert.Equal(198, r.Asked.Count);
    }

    [Fact]
    public async Task A_written_channel_alone_is_read_again()
    {
        var r = new FakeRadio();
        var list = List(r);
        await list.GetAsync();
        r.Asked.Clear();
        r.Hz[2] = 3_573_000;
        list.Forget(2);
        Assert.Equal(3_573_000, (await list.GetAsync()).Channels[1].FrequencyHz);
        Assert.Equal(new[] { 2 }, r.Asked);
    }

    [Fact]
    public async Task A_channel_written_while_it_is_being_read_does_not_keep_the_old_answer()
    {
        var r = new FakeRadio();
        var list = List(r);
        var written = false;
        r.BeforeAnswer = ch =>
        {
            if (ch == 2 && !written) { written = true; r.Hz[2] = 3_573_000; list.Forget(2); }
            return Task.CompletedTask;
        };
        Assert.Equal(3_573_000, (await list.GetAsync()).Channels[1].FrequencyHz);
    }

    [Fact]
    public async Task Reading_one_channel_updates_the_list()
    {
        var r = new FakeRadio();
        var list = List(r);
        await list.GetAsync();
        r.Hz[2] = 3_573_000;
        Assert.Equal(3_573_000, (await list.ReadAsync(2))!.FrequencyHz);
        Assert.Equal(3_573_000, (await list.GetAsync()).Channels[1].FrequencyHz);
        Assert.Equal(100, r.Asked.Count);
    }

    [Fact]
    public async Task Dropped_on_disconnect_and_read_again_on_connecting()
    {
        var r = new FakeRadio();
        var list = List(r);
        await list.StartAsync(default);
        try
        {
            Assert.True(await Until(() => r.Asked.Count == 99));
            r.Connected = false;
            Assert.Empty((await list.GetAsync()).Channels);
            r.Hz[2] = 3_573_000;
            r.Connected = true;
            Assert.True(await Until(() => r.Asked.Count == 198));
            Assert.Equal(3_573_000, (await list.GetAsync()).Channels[1].FrequencyHz);
        }
        finally { await list.StopAsync(default); }
    }

    [Fact]
    public async Task Disconnecting_part_way_ends_the_wait()
    {
        var r = new FakeRadio();
        r.BeforeAnswer = ch => { if (ch == 20) r.Connected = false; return Task.CompletedTask; };
        Assert.Empty((await List(r).GetAsync().WaitAsync(TimeSpan.FromSeconds(10))).Channels);
        Assert.Equal(20, r.Asked.Count);
    }

    [Fact]
    public async Task A_different_model_gets_its_own_list()
    {
        var r = new FakeRadio();
        var list = List(r);
        Assert.Equal(99, (await list.GetAsync()).Channels.Count);
        r.Model = "IC-7100";
        Assert.Equal(495, (await list.GetAsync()).Channels.Count);
    }

    [Fact]
    public async Task A_radio_that_never_answers_is_given_up_on_until_asked()
    {
        var r = new FakeRadio { Silent = true };
        var list = List(r);
        await list.StartAsync(default);
        try
        {
            Assert.True(await Until(() => r.Asked.Count == 5));
            await Task.Delay(150);
            Assert.Equal(5, r.Asked.Count);
            r.Silent = false;
            Assert.Equal(99, (await list.GetAsync()).Channels.Count);
        }
        finally { await list.StopAsync(default); }
    }

    [Fact]
    public async Task A_channel_that_does_not_answer_is_tried_twice_and_left_out()
    {
        var r = new FakeRadio { Deaf = { 50 } };
        var (channels, misses) = await List(r).GetAsync();
        Assert.Equal(98, channels.Count);
        Assert.DoesNotContain(channels, c => c.Channel == 50);
        Assert.Equal(1, misses);
        Assert.Equal(100, r.Asked.Count);
    }

    [Fact]
    public async Task Stopping_part_way_ends_the_wait()
    {
        var r = new FakeRadio();
        var list = List(r, settleMs: 60_000);
        r.BeforeAnswer = _ => Task.Delay(20);
        await list.StartAsync(default);
        var get = list.GetAsync();
        Assert.True(await Until(() => r.Asked.Count > 2));
        await list.StopAsync(default);
        await get.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(r.Asked.Count < 99);
    }
}
