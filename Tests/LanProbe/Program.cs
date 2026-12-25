// Stage 0 of the LAN plan: log in, read the frequency, count scope sweeps, log out.
//   dotnet run -- <radio address> <user ID> [seconds] [--rx-audio] [--speeds]
//   dotnet run -- --usb <COM port> [seconds] [--speeds]     the same counts over USB
// The password is asked for, or taken from IWC_LAN_PASSWORD. It is never printed or saved.
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using Icom_Web_Control.Services.Civ.Lan;

if (args.Length < 2) { Console.WriteLine("LanProbe <radio address> <user ID> [seconds] [--rx-audio] [--speeds]\nLanProbe --usb <COM port> [seconds] [--speeds]"); return 2; }
bool usb = args[0] == "--usb";
int seconds = args.Length > 2 && int.TryParse(args[2], out var n) ? n : 10;
var clock = Stopwatch.StartNew();
void Log(string s) => Console.WriteLine($"{clock.Elapsed.TotalSeconds,7:0.000}  {s}");
var quit = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; quit.Cancel(); };

IcomControlLink? control = null;
IcomCivLink? civ = null;
System.IO.Ports.SerialPort? serial = null;
if (!usb)
{
    var ip = IPAddress.Parse(args[0]);
    var password = Environment.GetEnvironmentVariable("IWC_LAN_PASSWORD") ?? AskPassword();
    control = new IcomControlLink(new IPEndPoint(ip, 50001), args[1], password, args.Contains("--rx-audio")) { Log = Log };
    // The CI-V socket is made first, because the radio is told its port when the stream is asked for.
    civ = new IcomCivLink(new IPEndPoint(ip, 50002));
    control.CivLocalPort = civ.LocalPort;
    control.AudioLocalPort = civ.LocalPort + 1;
}
using var controlGuard = control;   // disposed last: CI-V closes before the login does
using var civGuard = civ;
if (control is not null)
{
    var failed = await control.ConnectAsync(TimeSpan.FromSeconds(10));
    if (failed is not null) { Log("FAILED: " + failed); return 1; }
    if (control.CivPort != 50002) { Log($"FAILED: CI-V is on port {control.CivPort}, not 50002"); return 1; }
}

byte radio = control?.CivAddress ?? 0xB6;
var replies = new BlockingCollection<byte[]>();
var sweeps = new List<double>();
var shapes = new Dictionary<string, int>();
int echoes = 0, others = 0;
var buffer = new List<byte>();
void Receive(byte[] bytes)
{
    buffer.AddRange(bytes);
    int end;
    while ((end = buffer.IndexOf(0xFD)) >= 0)
    {
        var f = buffer.GetRange(0, end + 1).ToArray();
        buffer.RemoveRange(0, end + 1);
        if (f.Length < 6 || f[0] != 0xFE || f[1] != 0xFE) continue;
        if (f[3] == 0xE0) { echoes++; continue; }
        if (f[4] == 0x27 && f[5] == 0x00)
        {
            // f[6] = scope, f[7] = segment, f[8] = segments in the sweep
            lock (sweeps)
            {
                var shape = $"segment {f[7]:X2} of {f[8]:X2}, {f.Length} bytes";
                shapes[shape] = shapes.GetValueOrDefault(shape) + 1;
                if (f[7] == f[8]) sweeps.Add(clock.Elapsed.TotalMilliseconds);
            }
        }
        else if (f[2] == 0xE0) replies.Add(f);
        else others++;
    }
}
if (civ is not null)
{
    civ.Data += Receive;
    var opened = civ.OpenAsync();
    if (await Task.WhenAny(opened, Task.Delay(3000)) != opened) { Log("FAILED: the CI-V port didn't answer"); return 1; }
}
else
{
    // DTR and RTS stay low: they can key the radio.
    serial = new System.IO.Ports.SerialPort(args[1], 115200) { DtrEnable = false, RtsEnable = false, Handshake = System.IO.Ports.Handshake.None, ReadTimeout = 200 };
    serial.Open();
    var port = serial;
    _ = Task.Run(() =>
    {
        var chunk = new byte[4096];
        while (port.IsOpen)
            try { int got = port.Read(chunk, 0, chunk.Length); Receive(chunk[..got]); }
            catch (TimeoutException) { }
            catch (Exception) { return; }
    });
}
using var serialGuard = serial;
Log("CI-V open");

byte[]? scopeOut = null, scopeOn = null, speed = null;
try
{
    var id = Ask(0x19, 0x00);
    Log(id is null ? "no reply to the ID read" : $"radio ID {id[6]:X2}h");
    var freq = Ask(0x03);
    if (freq is null) { Log("FAILED: no reply to the frequency read (is the radio on, not in standby?)"); return 1; }
    Log($"frequency {Bcd(freq.AsSpan(5, 5)):N0} Hz");
    Timing("frequency read, scope data off");

    scopeOn = Ask(0x27, 0x10); scopeOut = Ask(0x27, 0x11);
    Log($"scope is {OnOff(scopeOn)}, scope data to the PC is {OnOff(scopeOut)}");
    if (scopeOn is null || scopeOut is null) return 1;
    if (scopeOn[6] == 0) Ask(0x27, 0x10, 0x01);
    if (scopeOut[6] == 0) Ask(0x27, 0x11, 0x01);
    var span = Ask(0x27, 0x15, 0x00);
    if (span is not null) Log($"span +/- {Bcd(span.AsSpan(7, 5)):N0} Hz");
    speed = Ask(0x27, 0x1A, 0x00);
    Log($"sweep speed is {SpeedName(speed)}");
    Timing("frequency read, scope data on");
    if (args.Contains("--speeds") && speed is not null)
    {
        for (byte v = 0; v <= 2 && !quit.IsCancellationRequested; v++)
        {
            if (Ask(0x27, 0x1A, 0x00, v) is null) { Log($"speed {v} not accepted"); continue; }
            await Task.Delay(500);
            Log("at " + SpeedName(Ask(0x27, 0x1A, 0x00)) + ":");
            await Count();
        }
    }
    else await Count();
    return 0;
}
finally
{
    if (speed is not null && args.Contains("--speeds")) { Ask(0x27, 0x1A, 0x00, speed[7]); Log($"put back: sweep speed is {SpeedName(Ask(0x27, 0x1A, 0x00))}"); }
    if (scopeOut is not null && scopeOut[6] == 0) { Ask(0x27, 0x11, 0x00); }
    if (scopeOn is not null && scopeOn[6] == 0) { Ask(0x27, 0x10, 0x00); }
    if (scopeOut is not null) Log($"put back: scope is {OnOff(Ask(0x27, 0x10))}, scope data to the PC is {OnOff(Ask(0x27, 0x11))}");
    if (civ is not null && control is not null)
    {
        Log($"ping: last {civ.LastPingMs} ms, longest {civ.LongestPingMs} ms");
        Log($"CI-V packets asked for again {civ.ResendsAsked}, recovered {civ.Recovered}, lost {civ.Lost}; renewals {control.Renewals}");
    }
    Log($"echoes of our own commands {echoes}; other frames {others}");
    Log("closing");
}

async Task Count()
{
    lock (sweeps) { sweeps.Clear(); shapes.Clear(); }
    double from = clock.Elapsed.TotalMilliseconds;
    while (clock.Elapsed.TotalMilliseconds - from < seconds * 1000 && !quit.IsCancellationRequested)
    {
        await Task.Delay(100);
        if (civ?.SilentMs > 3000) { Log("the CI-V stream has gone quiet"); break; }
    }
    double span = (clock.Elapsed.TotalMilliseconds - from) / 1000;
    lock (sweeps)
    {
        Log($"{sweeps.Count} sweeps in {span:0.0} s = {sweeps.Count / span:0.0} a second");
        foreach (var s in shapes) Log($"  {s.Key}: {s.Value}");
        if (sweeps.Count <= 2) return;
        var gaps = sweeps.Zip(sweeps.Skip(1), (a, b) => b - a).Order().ToList();
        Log($"  time between sweeps: middle {gaps[gaps.Count / 2]:0.0} ms, 99% under {gaps[(int)(gaps.Count * 0.99)]:0.0} ms, longest {gaps[^1]:0.0} ms");
    }
}

// Only reads, the two scope switches and the sweep speed can be sent. Nothing here can key the radio.
byte[]? Ask(params byte[] body)
{
    bool allowed = body is [0x03] or [0x19, 0x00] or [0x27, 0x10] or [0x27, 0x11] or [0x27, 0x10, <= 1] or [0x27, 0x11, <= 1]
        or [0x27, 0x15, 0x00] or [0x27, 0x1A, 0x00] or [0x27, 0x1A, 0x00, <= 2];
    if (!allowed) throw new InvalidOperationException("This program may not send that command.");
    while (replies.TryTake(out _)) { }
    byte[] frame = [0xFE, 0xFE, radio, 0xE0, .. body, 0xFD];
    if (civ is not null) civ.Send(frame); else serial!.Write(frame, 0, frame.Length);
    var sw = Stopwatch.StartNew();
    bool set = body.Length == 4 || body is [0x27, 0x10 or 0x11, _];
    while (sw.ElapsedMilliseconds < 1000)
    {
        if (!replies.TryTake(out var f, 100)) continue;
        if (f[4] == 0xFA) { Log("the radio refused a command"); return null; }
        if (set ? f[4] == 0xFB : f[4] == body[0] && (body.Length == 1 || f[5] == body[1])) return f;
    }
    return null;
}

void Timing(string what)
{
    var ms = new List<double>(); int none = 0;
    for (int i = 0; i < 50 && !quit.IsCancellationRequested; i++)
    {
        var sw = Stopwatch.StartNew();
        if (Ask(0x03) is null) none++; else ms.Add(sw.Elapsed.TotalMilliseconds);
    }
    ms.Sort();
    if (ms.Count > 0) Log($"{what}: {ms.Count} of {ms.Count + none} answered, middle {ms[ms.Count / 2]:0.0} ms, longest {ms[^1]:0.0} ms");
}

static string OnOff(byte[]? f) => f is null ? "unknown" : f[6] == 0 ? "off" : "on";
static string SpeedName(byte[]? f) => f is null ? "unknown" : f[7] switch { 0 => "FAST", 1 => "MID", 2 => "SLOW", _ => $"{f[7]:X2}" };
static long Bcd(ReadOnlySpan<byte> b) { long v = 0; for (int i = b.Length - 1; i >= 0; i--) v = v * 100 + (b[i] >> 4) * 10 + (b[i] & 15); return v; }
static string AskPassword()
{
    Console.Write("Network password: ");
    var s = "";
    while (Console.ReadKey(true) is var k && k.Key != ConsoleKey.Enter)
        if (k.Key == ConsoleKey.Backspace) s = s.Length > 0 ? s[..^1] : s; else s += k.KeyChar;
    Console.WriteLine();
    return s;
}
