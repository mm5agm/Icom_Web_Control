using Microsoft.Extensions.Logging;
using Icom_Web_Control.Services.Civ;

namespace IcomWebControl.Tests;

/// <summary>
/// YWC #460 port: a COM port held by another program is "in use", not "radio off";
/// IWC keeps trying every few seconds and logs the same failure once, not every try.
/// </summary>
public class PortBusyRetryTests
{
    [Fact]
    public void Access_denied_is_port_in_use()
    {
        Assert.Equal(ConnectFailure.PortInUse, ConnectFailureText.Classify(new UnauthorizedAccessException("Access to the path 'COM4' is denied.")));
        Assert.Equal(ConnectFailure.PortInUse, ConnectFailureText.Classify(new IOException("The port is in use by another application.")));
        Assert.Equal(ConnectFailure.Other, ConnectFailureText.Classify(new IOException("The semaphore timeout period has expired.")));
    }

    [Fact]
    public void Port_in_use_message_names_the_port_and_the_way_out()
    {
        var text = ConnectFailureText.Describe(ConnectFailure.PortInUse, "COM4");
        Assert.Contains("COM4 is in use by another program", text);
        Assert.Contains("rigctld", text);
        Assert.Contains("IWC keeps trying", text);
        Assert.DoesNotContain("YWC", text);
    }

    [Fact]
    public void Missing_and_not_answering_messages_say_what_to_check()
    {
        Assert.Contains("isn't there", ConnectFailureText.Describe(ConnectFailure.PortMissing, "COM9"));
        Assert.Contains("switched on", ConnectFailureText.Describe(ConnectFailure.PortMissing, "COM9"));
        Assert.Contains("isn't answering on COM4", ConnectFailureText.RadioNotAnswering("COM4"));
    }

    [Fact]
    public async Task A_port_that_is_not_there_is_missing_and_warned_about_once()
    {
        var log = new ListLogger();
        using var bus = new CivBusService(log);
        for (int i = 0; i < 3; i++)
        {
            Assert.False(await bus.OpenAsync("COM987", 19200));
            Assert.Equal(ConnectFailure.PortMissing, bus.LastOpenFailure);
        }
        Assert.Equal(1, log.Entries.Count(e => e.Level == LogLevel.Warning && e.Text.Contains("COM987")));
        Assert.Equal(2, log.Entries.Count(e => e.Level == LogLevel.Debug && e.Text.Contains("COM987")));

        // A different port is a new failure, so it gets its own warning.
        Assert.False(await bus.OpenAsync("COM986", 19200));
        Assert.Equal(1, log.Entries.Count(e => e.Level == LogLevel.Warning && e.Text.Contains("COM986")));
    }

    [Fact]
    public void The_frame_guard_passes_the_reason_through()
    {
        var src = Read("Services", "Civ", "CivFrameGuard.cs");
        Assert.Contains("LastOpenFailure => _inner.LastOpenFailure", src);
    }

    [Fact]
    public void The_Radio_page_shows_why_the_radio_is_not_connected()
    {
        var js = Read("wwwroot", "js", "ui", "radio-panel-icom.js");
        Assert.Contains("/api/status/init", js);
        Assert.Contains("d.detail", js);
    }

    private sealed class ListLogger : ILogger<CivBusService>
    {
        public List<(LogLevel Level, string Text)> Entries { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            lock (Entries) Entries.Add((logLevel, formatter(state, exception)));
        }
    }

    private static string Read(params string[] parts) =>
        File.ReadAllText(Path.Combine([RepoRoot(), .. parts]));

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Icom_Web_Control.csproj"))) dir = dir.Parent;
        return dir!.FullName;
    }
}
