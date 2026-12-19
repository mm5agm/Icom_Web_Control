using Icom_Web_Control.Services.Civ;
using Microsoft.Extensions.Logging;

namespace IcomWebControl.Tests;

/// <summary>
/// The radio change log (ported from YWC #666): transmit, split and TX VFO
/// changes say whether IWC sent a CI-V command that could have caused them,
/// and frames IWC didn't ask for are counted once a minute.
/// </summary>
public class RadioChangeWatchTests
{
    private sealed class ListLogger : ILogger
    {
        public readonly List<(LogLevel Level, string Text)> Lines = new();
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Lines.Add((logLevel, formatter(state, exception)));
    }

    private long _now = 1_000_000;
    private readonly ListLogger _log = new();

    private RadioChangeWatch Armed()
    {
        var w = new RadioChangeWatch(_log, () => _now);
        w.Arm(0);
        return w;
    }

    private static byte[] Frame(params byte[] body) => CivProtocol.BuildFrame(0x94, CivProtocol.ControllerAddress, body);

    private static CivFrame Unasked(params byte[] body) => new() { To = CivProtocol.ControllerAddress, From = 0x94, Body = body };

    [Fact]
    public void Transmit_with_no_ptt_from_iwc_is_a_warning()
    {
        var w = Armed();
        w.OnTransmitChanged(true);
        var line = Assert.Single(_log.Lines);
        Assert.Equal(LogLevel.Warning, line.Level);
        Assert.Contains("no CI-V command that could do this", line.Text);
    }

    [Fact]
    public void Transmit_after_iwc_ptt_names_the_command()
    {
        var w = Armed();
        w.NoteSent(Frame(0x1C, 0x00, 0x01));
        _now += 200;
        w.OnTransmitChanged(true);
        var line = Assert.Single(_log.Lines);
        Assert.Equal(LogLevel.Information, line.Level);
        Assert.Contains("1C0001", line.Text);
        _now += 5000;
        w.OnTransmitChanged(false);
        Assert.Contains("after 5.0 s of transmit", _log.Lines[1].Text);
    }

    [Fact]
    public void Reads_and_old_commands_are_not_causes()
    {
        var w = Armed();
        w.NoteSent(Frame(0x1C, 0x00)); // TX read
        w.NoteSent(Frame(0x0F));       // split read
        w.NoteSent(Frame(0x0F, 0x01)); // split on, but too long ago
        _now += RadioChangeWatch.CauseWindowMs + 1;
        w.OnTransmitChanged(true);
        w.OnSplitChanged(true);
        Assert.All(_log.Lines, l => Assert.Contains("no CI-V command", l.Text));
    }

    [Fact]
    public void Split_from_iwc_names_the_command()
    {
        var w = Armed();
        w.NoteSent(Frame(0x0F, 0x01));
        w.OnSplitChanged(true);
        Assert.Contains("Split went on. Last CI-V command that could do this", Assert.Single(_log.Lines).Text);
    }

    [Fact]
    public void Nothing_is_logged_until_armed()
    {
        var w = new RadioChangeWatch(_log, () => _now);
        w.OnSplitChanged(true);
        w.Arm(3000);
        _now += 1000;
        w.OnTransmitChanged(true);
        Assert.Empty(_log.Lines);
        _now += 2000;
        w.OnSplitChanged(false);
        Assert.Single(_log.Lines);
        w.Disarm();
        w.OnSplitChanged(true);
        Assert.Single(_log.Lines);
    }

    [Fact]
    public void Unasked_frames_are_counted_once_a_minute_without_scope_data()
    {
        var w = Armed();
        for (int i = 0; i < 5; i++) w.NoteUnasked(Unasked(0x27, 0x00, 0x00, 0x01));
        w.NoteUnasked(Unasked(0x00, 0x00, 0x00, 0x07, 0x14, 0x00));
        w.NoteUnasked(Unasked(0x00, 0x00, 0x10, 0x07, 0x14, 0x00));
        w.NoteUnasked(Unasked(0x1C, 0x00, 0x01));
        Assert.Empty(_log.Lines);
        _now += RadioChangeWatch.SummaryEveryMs;
        w.NoteUnasked(Unasked(0x01, 0x01, 0x01));
        var line = Assert.Single(_log.Lines).Text;
        Assert.Contains("in the last 60 s: 00 x2, 01 x1, 1C00 x1.", line);
        Assert.DoesNotContain("27", line);
    }

    [Fact]
    public void Scope_frames_bring_the_summary_round()
    {
        var w = Armed();
        w.NoteUnasked(Unasked(0x00, 0x00, 0x00, 0x07, 0x14, 0x00));
        _now += RadioChangeWatch.SummaryEveryMs;
        w.NoteUnasked(Unasked(0x27, 0x00, 0x00, 0x01));
        Assert.Contains(": 00 x1.", Assert.Single(_log.Lines).Text);
    }
}
