using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Icom_Web_Control.Services.Civ.Lan;

/// <summary>
/// Finds networked Icoms by saying hello, the first packet of their network protocol
/// (see IcomUdpLink.cs for where that comes from). No user ID or password is sent,
/// and a radio that answers is told goodbye at once.
/// </summary>
internal static class IcomFinder
{
    private const int SioUdpConnReset = unchecked((int)0x9800000C);

    /// <summary>The addresses that answered as an Icom, in the order given.</summary>
    /// <param name="stopAtFirst">For asking one address: don't wait once it has answered.</param>
    public static async Task<List<IPAddress>> AskAsync(IReadOnlyList<IPAddress> addresses, int port,
        int rounds, TimeSpan wait, bool stopAtFirst = false, CancellationToken ct = default)
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        // Otherwise Windows fails the next read for every address that refuses the packet.
        if (OperatingSystem.IsWindows()) socket.IOControl(SioUdpConnReset, [0, 0, 0, 0], null);
        socket.ReceiveBufferSize = 1 << 18;
        socket.Bind(new IPEndPoint(IPAddress.Any, 0));
        uint myId = (uint)Random.Shared.Next(1, int.MaxValue);
        var asked = addresses.ToHashSet();
        var found = new HashSet<IPAddress>();

        using var stop = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var listening = Task.Run(async () =>
        {
            var buffer = new byte[2048];
            while (!stop.IsCancellationRequested)
            {
                SocketReceiveFromResult got;
                try { got = await socket.ReceiveFromAsync(buffer, SocketFlags.None, new IPEndPoint(IPAddress.Any, 0), stop.Token); }
                catch (OperationCanceledException) { return; }
                catch (ObjectDisposedException) { return; }
                catch (SocketException) { continue; }
                var from = (IPEndPoint)got.RemoteEndPoint;
                if (got.ReceivedBytes != 16 || from.Port != port || !asked.Contains(from.Address)) continue;
                // "I am here", addressed to us.
                if (BinaryPrimitives.ReadUInt32LittleEndian(buffer) != 16
                    || BinaryPrimitives.ReadUInt16LittleEndian(buffer.AsSpan(4)) != 0x04) continue;
                uint radio = BinaryPrimitives.ReadUInt32LittleEndian(buffer.AsSpan(8));
                Send(socket, from, Packet(0x05, myId, radio));
                lock (found) found.Add(from.Address);
                if (stopAtFirst) stop.Cancel();
            }
        }, CancellationToken.None);

        try
        {
            for (int round = 0; round < rounds; round++)
            {
                int sent = 0;
                foreach (var address in addresses)
                {
                    lock (found) if (found.Contains(address)) continue;
                    Send(socket, new IPEndPoint(address, port), Packet(0x03, myId, 0));
                    // In small groups: a home router can drop a thousand packets sent at once.
                    if (++sent % 16 == 0) await Task.Delay(10, stop.Token);
                }
                await Task.Delay(wait, stop.Token);
            }
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { }
        finally
        {
            stop.Cancel();
            await listening;
        }
        return addresses.Where(found.Contains).ToList();
    }

    private static void Send(Socket socket, IPEndPoint to, byte[] p)
    {
        try { socket.SendTo(p, to); } catch (SocketException) { /* no route: that address isn't there */ }
    }

    private static byte[] Packet(ushort type, uint myId, uint radioId)
    {
        var p = new byte[16];
        p[0] = 16;
        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(4), type);
        BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(8), myId);
        BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(12), radioId);
        return p;
    }
}
