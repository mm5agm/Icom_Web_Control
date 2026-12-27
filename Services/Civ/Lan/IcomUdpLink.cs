// Icom's network protocol, worked out from wfview (GPLv3, https://wfview.org),
// commit e235b2729d7712afbf1dd25b975658073b8359f:
//   src/radio/icomudpbase.cpp, src/radio/icomudphandler.cpp,
//   src/radio/icomudpcivdata.cpp, src/radio/icomudpaudio.cpp, include/packettypes.h,
//   include/icomudpbase.h (the audio packet from master, 2026-12-26)
// wfview is Copyright 2017-2026 Elliott H. Liggett W6EL and Phil E. Taylor M0VSE,
// and credits Kappanhang by HA2NON, ES1AKOS and W6EL. Scramble()'s table is copied from it.
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Icom_Web_Control.Services.Civ.Lan;

/// <summary>One UDP stream: hello, keep-alives, sequence numbers and resends in both directions.</summary>
internal abstract class IcomUdpLink : IDisposable
{
    protected const int Header = 16;
    private readonly UdpClient _udp;
    private readonly object _lock = new();
    private readonly Dictionary<ushort, byte[]> _sent = new();
    private readonly SortedDictionary<ushort, int> _missing = new();
    private readonly CancellationTokenSource _stop = new();
    private readonly List<Task> _tasks = new();
    private ushort _sendSeq = 1, _pingSeq;
    private int _lastRx = -1, _firstRx = -1;
    private long _lastSentAt, _lastPingAt, _lastHeardAt;
    private bool _haveRemote;

    protected uint MyId, RemoteId;
    public int LocalPort { get; }
    public int Lost, Recovered, ResendsAsked;
    public long SilentMs => Environment.TickCount64 - Volatile.Read(ref _lastHeardAt);
    public long LastPingMs, LongestPingMs;
    /// <summary>The number on the radio's first numbered packet, or -1 before one comes. A new stream starts at 1.</summary>
    public int FirstNumber => Volatile.Read(ref _firstRx);
    /// <summary>The radio said goodbye or stopped serving us, so this session is over.</summary>
    public bool Ended { get; protected set; }
    public Action<string> Log = _ => { };

    protected IcomUdpLink(IPEndPoint radio)
    {
        _udp = new UdpClient(AddressFamily.InterNetwork);
        _udp.Client.ReceiveBufferSize = 1 << 20;
        _udp.Connect(radio);
        var local = (IPEndPoint)_udp.Client.LocalEndPoint!;
        LocalPort = local.Port;
        var ip = local.Address.GetAddressBytes();
        MyId = (uint)(ip[2] << 24 | ip[3] << 16 | LocalPort & 0xFFFF);
        _lastHeardAt = Environment.TickCount64;
    }

    protected void Start()
    {
        _tasks.Add(Task.Run(ReceiveLoop));
        _tasks.Add(Task.Run(TimerLoop));
    }

    private void SendRaw(byte[] p) { lock (_lock) { try { _udp.Send(p, p.Length); } catch (Exception ex) when (ex is SocketException or ObjectDisposedException) { } } }

    protected byte[] NewPacket(int size, ushort type = 0, ushort seq = 0)
    {
        var p = new byte[size];
        BinaryPrimitives.WriteUInt32LittleEndian(p, (uint)size);
        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(4), type);
        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(6), seq);
        BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(8), MyId);
        BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(12), RemoteId);
        return p;
    }

    protected void SendControl(ushort type, ushort seq = 0) => SendRaw(NewPacket(Header, type, seq));

    /// <summary>Numbered, and kept so the radio can ask for it again.</summary>
    /// <param name="keys">It makes the radio transmit, so a late copy must never be sent: see <see cref="ForgetKeying"/>.</param>
    protected void SendTracked(byte[] p, bool keys = false)
    {
        lock (_lock)
        {
            if (keys) _keying.Add((_sendSeq, Environment.TickCount64));
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(6), _sendSeq);
            _sent[_sendSeq] = p;
            _sent.Remove((ushort)(_sendSeq - 500));
            _sendSeq++;
            _lastSentAt = Environment.TickCount64;
            SendRaw(p);
        }
    }

    /// <summary>How long the radio may ask again for a lost packet that keys it. After that the operator has moved on.</summary>
    internal const int KeyingResendMs = 400;
    private readonly List<(ushort Seq, long At)> _keying = new();

    /// <summary>
    /// Drops the kept copies of packets that key the radio: all of them when it is let go,
    /// else the ones too old to send. Asked for one of those, IWC answers with an empty packet.
    /// </summary>
    protected void ForgetKeying(bool all)
    {
        lock (_lock)
        {
            long now = Environment.TickCount64;
            _keying.RemoveAll(k =>
            {
                if (!all && now - k.At <= KeyingResendMs) return false;
                _sent.Remove(k.Seq);
                return true;
            });
        }
    }

    private async Task TimerLoop()
    {
        long hello = 0;
        while (!_stop.IsCancellationRequested)
        {
            try { await Task.Delay(20, _stop.Token); } catch (OperationCanceledException) { return; }
            long now = Environment.TickCount64;
            if (!_haveRemote)
            {
                if (now - hello >= 500) { hello = now; SendControl(0x03); }
                continue;
            }
            if (now - _lastPingAt >= 500)
            {
                _lastPingAt = now;
                var p = NewPacket(21, 0x07, _pingSeq);
                BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(17), (uint)Environment.TickCount);
                SendRaw(p);
            }
            if (now - _lastSentAt >= 100) { SendTracked(NewPacket(Header)); AskForMissing(); }
        }
    }

    private void AskForMissing()
    {
        List<ushort> want = new();
        lock (_missing)
        {
            foreach (var seq in _missing.Keys.ToList())
                if (_missing[seq]++ < 4) want.Add(seq); else { _missing.Remove(seq); Lost++; }
        }
        if (want.Count == 0) return;
        ResendsAsked += want.Count;
        if (want.Count == 1) { SendControl(0x01, want[0]); return; }
        var p = NewPacket(Header + want.Count * 4, 0x01);
        for (int i = 0; i < want.Count; i++)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(Header + i * 4), want[i]);
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(Header + i * 4 + 2), want[i]);
        }
        SendRaw(p);
    }

    private async Task ReceiveLoop()
    {
        while (!_stop.IsCancellationRequested)
        {
            byte[] r;
            try { r = (await _udp.ReceiveAsync(_stop.Token)).Buffer; }
            catch (OperationCanceledException) { return; }
            catch (ObjectDisposedException) { return; }
            catch (SocketException)
            {
                // Radio off or network down. The pause stops this spinning; SilentMs tells the owner.
                try { await Task.Delay(50, _stop.Token); } catch (OperationCanceledException) { return; }
                continue;
            }
            if (r.Length < Header) continue;
            Volatile.Write(ref _lastHeardAt, Environment.TickCount64);
            // A bad packet, or a fault in whoever is listening, must not end the reader.
            try { Handle(r); } catch (Exception ex) { Log($"error handling a network packet: {ex.Message}"); }
        }
    }

    private void Handle(byte[] r)
    {
        ushort type = BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(4));
        ushort seq = BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(6));

        if (type == 0x01) { Resend(r, seq); return; }
        if (type == 0x07 && r.Length == 21) { Ping(r, seq); return; }
        if (r.Length == Header && type == 0x04)
        {
            RemoteId = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(8));
            _haveRemote = true;
            SendControl(0x06, 1);
            return;
        }
        if (r.Length == Header && type == 0x06) { OnReady(); return; }
        if (type == 0x05) { Ended = true; OnDisconnected(); return; }
        if (type != 0) return;
        if (seq != 0 && !Track(seq)) return;
        if (r.Length > Header) OnPacket(r); else if (seq != 0) OnEmpty(seq);
    }

    private void Resend(byte[] r, ushort seq)
    {
        var wanted = new List<ushort>();
        if (r.Length == Header) wanted.Add(seq);
        else for (int i = Header; i + 1 < r.Length; i += 2) wanted.Add(BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(i)));
        ForgetKeying(all: false);
        foreach (var s in wanted.Distinct())
        {
            byte[]? p; lock (_lock) _sent.TryGetValue(s, out p);
            if (p is not null) SendRaw(p); else SendControl(0, s);
        }
    }

    private void Ping(byte[] r, ushort seq)
    {
        if (r[16] == 0)
        {
            var p = NewPacket(21, 0x07, seq);
            p[16] = 1;
            r.AsSpan(17, 4).CopyTo(p.AsSpan(17));
            SendRaw(p);
        }
        else if (seq == _pingSeq)
        {
            LastPingMs = unchecked((uint)Environment.TickCount - BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(17)));
            LongestPingMs = Math.Max(LongestPingMs, LastPingMs);
            _pingSeq++;
        }
    }

    /// <summary>Notes gaps to ask for. False for a packet already seen.</summary>
    private bool Track(ushort seq)
    {
        lock (_missing)
        {
            if (_lastRx < 0) { _lastRx = seq; Volatile.Write(ref _firstRx, seq); return true; }
            short ahead = (short)(seq - (ushort)_lastRx);
            if (ahead <= 0) { bool was = _missing.Remove(seq); if (was) Recovered++; return was; }
            if (ahead <= 50)
                for (int i = 1; i < ahead; i++) { var m = (ushort)(_lastRx + i); if (m != 0) _missing[m] = 0; }
            else { _missing.Clear(); Lost += ahead - 1; }
            _lastRx = seq;
            return true;
        }
    }

    protected abstract void OnReady();
    protected abstract void OnPacket(byte[] r);
    /// <summary>A numbered packet with nothing in it: its number is used up, not missing.</summary>
    protected virtual void OnEmpty(ushort seq) { }
    protected virtual void OnDisconnected() { }

    /// <summary>Sends the goodbye. Subclasses close their own session first.</summary>
    public virtual void Dispose()
    {
        if (_stop.IsCancellationRequested) return;
        SendControl(0x05);
        _stop.Cancel();
        try { Task.WaitAll(_tasks.ToArray(), 1000); } catch (AggregateException) { }
        _udp.Dispose();
    }
}

/// <summary>Port 50001: login, token and the request for the CI-V stream, and for sound each way when wanted.</summary>
internal sealed class IcomControlLink(IPEndPoint radio, string user, string password, bool rxAudio, bool txAudio = false) : IcomUdpLink(radio)
{
    private readonly ushort _tokRequest = (ushort)Random.Shared.Next(1, 0xFFFF);
    private readonly TaskCompletionSource<string?> _done = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private ushort _authSeq = 0x30;
    private uint _token;
    private bool _loginSent, _authed, _requested;
    private byte[]? _radioCap;
    private System.Threading.Timer? _renew;
    public int CivLocalPort, AudioLocalPort, CivPort, AudioPort, Renewals;
    public string RadioName = "", Connection = "", InUseBy = "";
    public byte CivAddress;
    public bool WrongLogin;

    /// <summary>Null when the radio has opened the stream, else why not.</summary>
    public async Task<string?> ConnectAsync(TimeSpan limit)
    {
        Start();
        return await Task.WhenAny(_done.Task, Task.Delay(limit)) == _done.Task ? await _done.Task
            : !_loginSent ? "no answer from the radio" : !_authed ? "no answer to the login"
            : InUseBy != "" ? $"the radio is in use by {InUseBy}" : "logged in, but the radio didn't open a stream";
    }

    private byte[] NewAuth(int size, byte requestType)
    {
        var p = NewPacket(size);
        BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x10), (uint)(size - Header));
        p[0x14] = 0x01;
        p[0x15] = requestType;
        BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x16), _authSeq++);
        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x1A), _tokRequest);
        BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(0x1C), _token);
        return p;
    }

    protected override void OnReady()
    {
        if (_loginSent) return;
        _loginSent = true;
        var p = NewAuth(0x80, 0x00);
        Scramble(user).CopyTo(p, 0x40);
        Scramble(password).CopyTo(p, 0x50);
        "IWC"u8.CopyTo(p.AsSpan(0x60));
        SendTracked(p);
    }

    private void SendToken(byte kind)
    {
        var p = NewAuth(0x40, kind);
        BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x24), 0x0798);
        SendTracked(p);
    }

    protected override void OnPacket(byte[] r)
    {
        switch (r.Length)
        {
            case 0x60:
                Connection = Text(r, 0x40, 16);
                uint error = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x30));
                if (error == 0xFEFFFFFF) { WrongLogin = true; _done.TrySetResult("wrong user ID or password"); return; }
                if (error != 0) { _done.TrySetResult($"login refused, code {error:X8}"); return; }
                if (_authed || BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(0x1A)) != _tokRequest) return;
                _token = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x1C));
                _authed = true;
                Log("logged in");
                SendToken(0x02);
                _renew = new System.Threading.Timer(_ => SendToken(0x05), null, 60_000, 60_000);
                return;
            case 0x40:
                if (r[0x15] == 0x05 && r[0x14] == 0x02)
                {
                    uint answer = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x30));
                    if (answer == 0) Renewals++; else Ended = true;
                    Log(answer == 0 ? "login renewed" : $"login renewal refused, code {answer:X8}");
                }
                return;
            case 0x90:
                bool busy = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x60)) != 0;
                InUseBy = busy ? Text(r, 0x64, 16) : "";
                if (busy && !_requested) Log($"the radio says it is in use by \"{InUseBy}\"");
                if (!busy && !_requested && _radioCap is not null) RequestStream();
                return;
            case 0x50:
                uint status = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x30));
                if (status == 0xFFFFFFFF) { _done.TrySetResult("the radio refused the stream"); return; }
                if (r[0x40] == 1) { Log("the radio closed the stream"); if (_done.Task.IsCompleted) Ended = true; return; }
                CivPort = BinaryPrimitives.ReadUInt16BigEndian(r.AsSpan(0x42));
                AudioPort = BinaryPrimitives.ReadUInt16BigEndian(r.AsSpan(0x46));
                Log($"stream answer: status {status:X8}, CI-V port {CivPort}, audio port {AudioPort}");
                if (CivPort != 0) _done.TrySetResult(null);
                return;
        }
        if (r.Length > 0x42 && (r.Length - 0x42) % 0x66 == 0)
        {
            _radioCap = r[0x42..(0x42 + 0x66)];
            RadioName = Text(_radioCap, 0x10, 32);
            CivAddress = _radioCap[0x52];
            Log($"radio \"{RadioName}\", CI-V address {CivAddress:X2}h");
        }
    }

    /// <summary>How much transmit sound the radio keeps waiting, so a late packet leaves no gap.</summary>
    internal const uint TransmitBufferMs = 150;

    private void RequestStream()
    {
        _requested = true;
        var cap = _radioCap!;
        var p = NewAuth(0x90, 0x03);
        if (BinaryPrimitives.ReadUInt16LittleEndian(cap.AsSpan(7)) == 0x8010)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x27), 0x8010);
            cap.AsSpan(0x0A, 6).CopyTo(p.AsSpan(0x2A));
        }
        else cap.AsSpan(0, 16).CopyTo(p.AsSpan(0x20));
        cap.AsSpan(0x10, 32).CopyTo(p.AsSpan(0x40));
        Scramble(user).CopyTo(p, 0x60);
        p[0x70] = (byte)(rxAudio ? 1 : 0);   // receive audio
        p[0x71] = (byte)(txAudio ? 1 : 0);   // transmit audio, only when the operator has switched it on
        p[0x72] = 0x04;                      // 16-bit PCM
        p[0x73] = (byte)(txAudio ? 0x04 : 0);
        BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x74), 48000);
        BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x78), txAudio ? 48000u : 0);
        BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x7C), (uint)CivLocalPort);
        BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x80), (uint)AudioLocalPort);
        BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x84), txAudio ? TransmitBufferMs : 0u);
        p[0x88] = 1;
        SendTracked(p);
    }

    protected override void OnDisconnected() { Log("the radio ended the session"); _done.TrySetResult("the radio ended the session"); }

    public override void Dispose()
    {
        _renew?.Dispose();
        if (_authed) { SendToken(0x01); Thread.Sleep(200); }
        base.Dispose();
    }

    private static string Text(byte[] b, int at, int max)
    {
        int n = 0; while (n < max && b[at + n] != 0) n++;
        return System.Text.Encoding.ASCII.GetString(b, at, n);
    }

    internal static byte[] Scramble(string s)
    {
        ReadOnlySpan<byte> table =
        [
            0x47,0x5d,0x4c,0x42,0x66,0x20,0x23,0x46,0x4e,0x57,0x45,0x3d,0x67,0x76,0x60,0x41,0x62,0x39,0x59,0x2d,0x68,0x7e,
            0x7c,0x65,0x7d,0x49,0x29,0x72,0x73,0x78,0x21,0x6e,0x5a,0x5e,0x4a,0x3e,0x71,0x2c,0x2a,0x54,0x3c,0x3a,0x63,0x4f,
            0x43,0x75,0x27,0x79,0x5b,0x35,0x70,0x48,0x6b,0x56,0x6f,0x34,0x32,0x6c,0x30,0x61,0x6d,0x7b,0x2f,0x4b,0x64,0x38,
            0x2b,0x2e,0x50,0x40,0x3f,0x55,0x33,0x37,0x25,0x77,0x24,0x26,0x74,0x6a,0x28,0x53,0x4d,0x69,0x22,0x5c,0x44,0x31,
            0x36,0x58,0x3b,0x7a,0x51,0x5f,0x52,
        ];
        var o = new byte[Math.Min(s.Length, 16)];
        for (int i = 0; i < o.Length; i++)
        {
            int p = s[i] + i;
            if (p > 126) p = 32 + p % 127;
            o[i] = p >= 32 && p - 32 < table.Length ? table[p - 32] : (byte)0;
        }
        return o;
    }
}

/// <summary>Port 50002: CI-V bytes in and out.</summary>
internal sealed class IcomCivLink : IcomUdpLink
{
    private ushort _civSeq;
    private readonly TaskCompletionSource _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public event Action<byte[]>? Data;
    public IcomCivLink(IPEndPoint radio) : base(radio) { }
    public Task OpenAsync() { Start(); return _ready.Task; }

    protected override void OnReady() { SendOpenClose(0x04); _ready.TrySetResult(); }

    private void SendOpenClose(byte what)
    {
        var p = NewPacket(0x16);
        p[0x10] = 0xC0; p[0x11] = 0x01;
        BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x13), _civSeq++);
        p[0x15] = what;
        SendTracked(p);
    }

    public void Send(byte[] civ)
    {
        var p = NewPacket(0x15 + civ.Length);
        p[0x10] = 0xC1;
        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x11), (ushort)civ.Length);
        BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x13), _civSeq++);
        civ.CopyTo(p, 0x15);
        if (NetworkTransmitGuard.IsRelease(civ)) ForgetKeying(all: true);
        SendTracked(p, keys: RadioProfile.IsTransmitFrame(civ));
    }

    protected override void OnPacket(byte[] r) { if (r.Length > 0x15) Data?.Invoke(r[0x15..]); }

    public override void Dispose() { SendOpenClose(0x00); Thread.Sleep(100); base.Dispose(); }
}

/// <summary>
/// Port 50003: the radio's receive audio, 48 kHz 16-bit mono, and transmit audio the same
/// way when the sign-in asked for it. Whether it may be sent is
/// <see cref="CivNetworkBusService.SendSound"/>'s business.
/// </summary>
internal sealed class IcomAudioLink : IcomUdpLink
{
    private const int AudioHeader = 0x18;
    private readonly TaskCompletionSource _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly PcmReorder _order;
    public IcomAudioLink(IPEndPoint radio) : base(radio) => _order = new PcmReorder(pcm => Audio?.Invoke(pcm));

    /// <summary>PCM in the order it was sent, with silence where a packet never came. Raised on the network reader.</summary>
    public event Action<ReadOnlyMemory<byte>>? Audio;
    public long SilenceSamples => _order.SilenceSamples;
    private long _lastAudioAt;
    /// <summary>How long since any sound came, or null before the first.</summary>
    public long? NoAudioMs => Volatile.Read(ref _lastAudioAt) is var at and not 0 ? Environment.TickCount64 - at : null;

    public Task OpenAsync() { Start(); return _ready.Task; }

    /// <summary>The most sound the radio takes in one packet.</summary>
    internal const int MostData = 1364;
    private ushort _soundSeq;

    /// <summary>Sends 48 kHz 16-bit mono sound, in as many packets as it needs. False before the stream is open. Used by one thread.</summary>
    public bool Send(ReadOnlySpan<byte> pcm)
    {
        if (!_ready.Task.IsCompletedSuccessfully || Ended) return false;
        while (pcm.Length > 0)
        {
            var part = pcm[..Math.Min(pcm.Length, MostData)];
            pcm = pcm[part.Length..];
            var p = NewPacket(AudioHeader + part.Length);
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x10), (ushort)(part.Length == 0xA0 ? 0x9781 : 0x0080));
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x12), _soundSeq++);
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x16), (ushort)part.Length);
            part.CopyTo(p.AsSpan(AudioHeader));
            SendTracked(p);
        }
        return true;
    }

    protected override void OnReady() => _ready.TrySetResult();
    protected override void OnEmpty(ushort seq) => _order.Add(seq, default, Environment.TickCount64);

    protected override void OnPacket(byte[] r)
    {
        if (r.Length <= AudioHeader) { OnEmpty(BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(6))); return; }
        long now = Environment.TickCount64;
        Volatile.Write(ref _lastAudioAt, now);
        _order.Add(BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(6)), r.AsMemory(AudioHeader, (r.Length - AudioHeader) & ~1), now);
    }
}

/// <summary>
/// Puts audio packets back in order. A missing one is asked for again and comes late, so
/// what follows it waits a moment; if it never comes, silence of the same length takes
/// its place, which keeps the decoders' timing right. Used by one thread.
/// </summary>
internal sealed class PcmReorder(Action<ReadOnlyMemory<byte>> output)
{
    /// <summary>Two rounds of asking again: the link asks ten times a second.</summary>
    internal const int WaitMs = 250;
    internal const int MaxSilenceBytes = 48_000 * 2;

    private readonly Dictionary<ushort, ReadOnlyMemory<byte>> _waiting = new();
    // The radio cuts its sound into long and short packets by turns.
    private readonly int[] _length = new int[2];
    private ushort _next;
    private bool _started;
    private long _gapSince;
    public long SilenceSamples;

    public void Add(ushort seq, ReadOnlyMemory<byte> pcm, long nowMs)
    {
        if (!_started) { _started = true; _next = seq; }
        int ahead = (short)(seq - _next);
        if (ahead < 0) return;                              // too late: its silence has gone
        if (_waiting.Count == 0 && ahead > 0) _gapSince = nowMs;
        _waiting[seq] = pcm;
        Drain(nowMs);
        if (_waiting.Count == 0 || nowMs - _gapSince < WaitMs) return;

        // Given up on: go to the oldest one here, with silence for what is missing.
        int missing = _waiting.Keys.Min(s => (ushort)(s - _next));
        long bytes = 0;
        for (int i = 0; i < missing && bytes < MaxSilenceBytes; i++) bytes += _length[(ushort)(_next + i) & 1];
        int silence = (int)Math.Min(bytes, MaxSilenceBytes);
        SilenceSamples += silence / 2;
        if (silence > 0) output(new byte[silence]);
        _next = (ushort)(_next + missing);
        Drain(nowMs);
    }

    private void Drain(long nowMs)
    {
        while (true)
        {
            // The numbers wrap every ten minutes or so, and 0 may be left out.
            if (_next == 0 && !_waiting.ContainsKey(0) && _waiting.ContainsKey(1)) _next = 1;
            if (!_waiting.Remove(_next, out var pcm)) return;
            if (pcm.Length > 0) { _length[_next & 1] = pcm.Length; output(pcm); }
            _next++;
            _gapSince = nowMs;
        }
    }
}
