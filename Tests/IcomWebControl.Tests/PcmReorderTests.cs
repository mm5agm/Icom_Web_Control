using Icom_Web_Control.Services.Civ.Lan;

namespace IcomWebControl.Tests;

/// <summary>The order of the radio's sound packets, and what takes the place of a lost one.</summary>
public class PcmReorderTests
{
    private readonly List<byte[]> _out = new();
    private readonly PcmReorder _order;
    public PcmReorderTests() => _order = new PcmReorder(p => _out.Add(p.ToArray()));

    /// <summary>Odd packets are long and even ones short, as the radio sends them.</summary>
    private void Add(ushort seq, long at = 0) => _order.Add(seq, Enumerable.Repeat((byte)(seq % 251 + 1), Length(seq)).ToArray(), at);
    private static int Length(ushort seq) => (seq & 1) == 1 ? 12 : 4;
    private string Heard => string.Join(" ", _out.Select(p => p[0] == 0 ? $"silence{p.Length}" : $"{p[0] - 1}"));

    [Fact]
    public void ALatePacketGoesBackInItsPlace()
    {
        foreach (ushort s in new ushort[] { 5, 6, 8, 9, 7, 10, 7 }) Add(s);
        Assert.Equal("5 6 7 8 9 10", Heard);
        Assert.Equal(0, _order.SilenceSamples);
    }

    [Fact]
    public void ALostPacketBecomesSilenceOfItsOwnLength()
    {
        Add(1); Add(2);
        Add(5, 10);
        Add(6, 10 + PcmReorder.WaitMs - 1);
        Assert.Equal("1 2", Heard);
        Add(7, 10 + PcmReorder.WaitMs);
        Assert.Equal("1 2 silence16 5 6 7", Heard);
        Assert.Equal(8, _order.SilenceSamples);
        Add(3, 300);                          // far too late
        Add(8, 300);
        Assert.EndsWith("7 8", Heard);
    }

    [Fact]
    public void AnEmptyPacketIsNotAGap()
    {
        Add(1);
        _order.Add(2, default, 0);
        Add(3);
        Assert.Equal("1 3", Heard);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheNumbersWrapWithOrWithoutZero(bool zero)
    {
        Add(65534); Add(65535);
        if (zero) Add(0);
        Add(1); Add(2);
        Assert.Equal(zero ? 5 : 4, _out.Count);
        Assert.DoesNotContain("silence", Heard);
        Assert.Equal(0, _order.SilenceSamples);
    }

    [Fact]
    public void ALongBreakPutsInNoMoreThanASecond()
    {
        for (ushort s = 1; s < 5; s++) _order.Add(s, new byte[1000], 0);
        Add(20000, 1000);
        Add(20001, 1000 + PcmReorder.WaitMs);
        Assert.Equal(PcmReorder.MaxSilenceBytes, _out[4].Length);
    }
}
