using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Civ.Lan;

namespace IcomWebControl.Tests;

/// <summary>
/// Just enough of a networked Icom, on this PC's own loopback address, to sign in to
/// and ask CI-V questions of. The packets are laid out as a real IC-7300MK2 sent them.
/// Every CI-V frame is echoed back before it is answered, as the real one does.
/// </summary>
internal sealed class FakeLanRadio : IDisposable
{
    public const string User = "tester", Password = "right-one";
    public const byte Address = 0xB6;

    private readonly UdpClient _control, _civ, _audio;
    private readonly CancellationTokenSource _stop = new();
    private readonly object _lock = new();
    private readonly List<byte[]> _received = new();
    private ushort _controlSeq = 1, _civSeq = 1;
    private volatile IPEndPoint? _civClient, _controlClient, _audioClient;

    public int Port { get; }
    public int Logins, Logouts;
    /// <summary>Off the network: nothing is answered, not even a hello.</summary>
    public volatile bool Gone;
    /// <summary>Signs in, but never answers CI-V.</summary>
    public volatile bool Mute;
    /// <summary>Offers its audio port, but never sends any sound.</summary>
    public volatile bool Silent;
    /// <summary>What was last asked for: receive audio, and transmit audio (asked for only with transmitting over the network on).</summary>
    public volatile byte AskedReceiveAudio, AskedTransmitAudio;
    /// <summary>Packets with something in them sent to the audio port.</summary>
    public int AudioSentToRadio;
    /// <summary>Those packets, and the whole of the last request for the streams.</summary>
    public readonly System.Collections.Concurrent.ConcurrentQueue<byte[]> SoundPackets = new();
    public volatile byte[] StreamRequest = [];
    /// <summary>
    /// Still holds a CI-V stream from a program that stopped suddenly: its packet
    /// numbers carry on, and commands are ignored until that stream gets a goodbye.
    /// </summary>
    public void LeaveStreamOpen() { _civSeq = 2547; _leftover = true; }
    private volatile bool _leftover;
    /// <summary>The CI-V Time-Out Timer's value (0 off, 1 is 3 minutes), or -1 to refuse to say.</summary>
    public volatile int Timer = 1;
    /// <summary>VOX, or -1 to refuse to say.</summary>
    public volatile int Vox;
    /// <summary>Hears commands that key it, but the answer is lost.</summary>
    public volatile bool LosesKeyingAnswers;
    /// <summary>What the radio is doing: keyed by 1C 00 01, let go by 1C 00 00.</summary>
    public volatile bool Keyed;
    /// <summary>Runs before the timer is answered.</summary>
    public Action? OnTimerAsked;
    /// <summary>CI-V packets by number, as first received, and those sent again.</summary>
    public readonly System.Collections.Concurrent.ConcurrentQueue<(ushort Seq, byte[] Civ)> Numbered = new();
    /// <summary>What came back when a packet was asked for again: its length.</summary>
    public readonly System.Collections.Concurrent.ConcurrentQueue<(ushort Seq, int Length)> SentAgain = new();
    private readonly System.Collections.Concurrent.ConcurrentDictionary<ushort, bool> _askedAgain = new();
    public void AskAgainFor(ushort seq) { _askedAgain[seq] = true; Send(_civ, _civClient!, Packet(16, 0x2222, 0x01, seq)); }
    public List<byte[]> CivReceived { get { lock (_lock) return _received.ToList(); } }

    public FakeLanRadio()
    {
        for (int tries = 0; ; tries++)
        {
            var first = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
            int port = ((IPEndPoint)first.Client.LocalEndPoint!).Port;
            UdpClient? second = null;
            try
            {
                second = new UdpClient(new IPEndPoint(IPAddress.Loopback, port + 1));
                _audio = new UdpClient(new IPEndPoint(IPAddress.Loopback, port + 2));
                _civ = second;
                _control = first;
                Port = port;
                break;
            }
            catch (Exception ex) when (tries < 20 && ex is SocketException or ArgumentOutOfRangeException) { first.Dispose(); second?.Dispose(); }
        }
        _ = Task.Run(() => Serve(_control, 0x1111, OnControl));
        _ = Task.Run(() => Serve(_civ, 0x2222, OnCiv));
        _ = Task.Run(() => Serve(_audio, 0x3333, (_, p) => { SoundPackets.Enqueue(p); Interlocked.Increment(ref AudioSentToRadio); }));
        _ = Task.Run(SendSound);
    }

    public LanLink Link(string password = Password, bool audio = false, bool transmit = false) =>
        new() { Host = "127.0.0.1", User = User, Password = password, ControlPort = Port, ReceiveAudio = audio, Transmit = transmit };

    /// <summary>A steady level of 1000, in the real one's long and short packets, once the stream is open.</summary>
    private async Task SendSound()
    {
        ushort seq = 1;
        while (!_stop.IsCancellationRequested)
        {
            await Task.Delay(10);
            if (_audioClient is not { } to || Silent || Gone) continue;
            var p = Packet((seq & 1) == 1 ? 1388 : 580, 0x3333, 0, seq++);
            for (int i = 0x18; i < p.Length; i += 2) BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(i), 1000);
            Send(_audio, to, p);
        }
    }

    private async Task Serve(UdpClient udp, uint id, Action<IPEndPoint, byte[]> onPacket)
    {
        while (!_stop.IsCancellationRequested)
        {
            UdpReceiveResult got;
            try { got = await udp.ReceiveAsync(_stop.Token); }
            catch (SocketException) { continue; }   // the client's port has closed
            catch (Exception) { return; }
            if (Gone) continue;
            var r = got.Buffer;
            if (udp == _civ && BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(4)) == 0
                && _askedAgain.TryRemove(BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(6)), out _))
            {
                SentAgain.Enqueue((BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(6)), r.Length));
                continue;
            }
            switch (BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(4)))
            {
                case 0x05 when udp == _civ: _leftover = false; _civSeq = 1; break;
                case 0x03: Send(udp, got.RemoteEndPoint, Packet(16, id, 0x04)); break;
                case 0x06:
                    if (udp == _audio) _audioClient = got.RemoteEndPoint;
                    Send(udp, got.RemoteEndPoint, Packet(16, id, 0x06)); break;
                case 0x07 when r[16] == 0:
                    var pong = (byte[])r.Clone();
                    pong[16] = 1;
                    Send(udp, got.RemoteEndPoint, pong);
                    break;
                case 0x00 when r.Length > 16: onPacket(got.RemoteEndPoint, r); break;
            }
        }
    }

    private static byte[] Packet(int size, uint id, ushort type = 0, ushort seq = 0)
    {
        var p = new byte[size];
        BinaryPrimitives.WriteUInt32LittleEndian(p, (uint)size);
        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(4), type);
        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(6), seq);
        BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(8), id);
        return p;
    }

    private static void Send(UdpClient udp, IPEndPoint to, byte[] p)
    {
        try { udp.Send(p, p.Length, to); } catch (Exception ex) when (ex is SocketException or ObjectDisposedException) { }
    }

    private void OnControl(IPEndPoint from, byte[] r)
    {
        _controlClient = from;
        byte[] Next(int size) => Packet(size, 0x1111, 0, _controlSeq++);
        if (r.Length == 0x80)
        {
            Logins++;
            var p = Next(0x60);
            r.AsSpan(0x1A, 2).CopyTo(p.AsSpan(0x1A));
            bool right = r.AsSpan(0x40, User.Length).SequenceEqual(IcomControlLink.Scramble(User))
                && r.AsSpan(0x50, 16).TrimEnd((byte)0).SequenceEqual(IcomControlLink.Scramble(Password));
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(0x30), right ? 0 : 0xFEFFFFFF);
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(0x1C), 0xABCD);
            Send(_control, from, p);
        }
        else if (r.Length == 0x40 && r[0x15] == 0x02)
        {
            var cap = Next(0x42 + 0x66);
            "IC-7300MK2"u8.CopyTo(cap.AsSpan(0x42 + 0x10));
            cap[0x42 + 0x52] = Address;
            Send(_control, from, cap);
            Send(_control, from, Next(0x90));   // not in use by anyone
        }
        else if (r.Length == 0x40 && r[0x15] == 0x01) Logouts++;
        else if (r.Length == 0x90)
        {
            StreamRequest = r;
            AskedReceiveAudio = r[0x70];
            AskedTransmitAudio = r[0x71];
            var p = Next(0x50);
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x42), (ushort)(Port + 1));
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x46), (ushort)(Port + 2));
            Send(_control, from, p);
        }
    }

    private void OnCiv(IPEndPoint from, byte[] r)
    {
        _civClient = from;
        if (r[0x10] != 0xC1)
        {
            // The stream is opened: the idle packet the radio sends ten times a second.
            Send(_civ, from, Packet(16, 0x2222, 0, _civSeq++));
            return;
        }
        if (_leftover) return;
        var frame = r[0x15..];
        lock (_lock) _received.Add(frame);
        Numbered.Enqueue((BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(6)), frame));
        if (frame[4] == 0x1C && frame[5] == 0 && frame.Length == 8) Keyed = frame[6] == 1;
        SendCiv(frame);
        if (Mute) return;
        if (frame[4] == 0x03) SendCiv([0xFE, 0xFE, 0xE0, Address, 0x03, 0x00, 0x00, 0x10, 0x14, 0x00, 0xFD]);
        else if (frame[4] == 0x19) SendCiv([0xFE, 0xFE, 0xE0, Address, 0x19, 0x00, Address, 0xFD]);
        else if (frame.Length == 7 && frame[4] == 0x1C) SendCiv([0xFE, 0xFE, 0xE0, Address, 0x1C, frame[5], (byte)(frame[5] == 0 && Keyed ? 1 : 0), 0xFD]);
        else if (frame.Length == 9 && frame.AsSpan(4, 4).SequenceEqual<byte>([0x1A, 0x05, 0x00, 0x32]))
        {
            OnTimerAsked?.Invoke();
            if (Timer < 0) SendCiv([0xFE, 0xFE, 0xE0, Address, 0xFA, 0xFD]);
            else SendCiv([0xFE, 0xFE, 0xE0, Address, 0x1A, 0x05, frame[6], frame[7], (byte)Timer, 0xFD]);
        }
        else if (frame.Length == 7 && frame[4] == 0x16 && frame[5] == 0x46)
        {
            if (Vox < 0) SendCiv([0xFE, 0xFE, 0xE0, Address, 0xFA, 0xFD]);
            else SendCiv([0xFE, 0xFE, 0xE0, Address, 0x16, 0x46, (byte)Vox, 0xFD]);
        }
        // The other things the poll loop reads: "can't", so that it doesn't wait for each.
        else if (frame.Length <= 9 && frame[4] is 0x04 or 0x0F or 0x11 or 0x14 or 0x15 or 0x16 or 0x1A or 0x21 or 0x25 or 0x26 or 0x27 && !(frame[4] == 0x16 && frame[5] == 0x46))
            SendCiv([0xFE, 0xFE, 0xE0, Address, 0xFA, 0xFD]);
        else
        {
            if (frame[4] == 0x16 && frame[5] == 0x46) Vox = frame[6];
            if (frame.Length == 10 && frame.AsSpan(4, 4).SequenceEqual<byte>([0x1A, 0x05, 0x00, 0x32])) Timer = frame[8];
            if (LosesKeyingAnswers && Keyed && frame[4] == 0x1C) return;
            SendCiv([0xFE, 0xFE, 0xE0, Address, 0xFB, 0xFD]);
        }
    }

    public void SendCiv(byte[] civ)
    {
        var p = Packet(0x15 + civ.Length, 0x2222, 0, _civSeq++);
        p[0x10] = 0xC1;
        civ.CopyTo(p, 0x15);
        Send(_civ, _civClient!, p);
    }

    /// <summary>The radio ends the session itself, as when Network Control is switched off.</summary>
    public void SayGoodbye() => Send(_control, _controlClient!, Packet(16, 0x1111, 0x05));

    public void Dispose()
    {
        _stop.Cancel();
        _control.Dispose();
        _civ.Dispose();
        _audio.Dispose();
    }
}
