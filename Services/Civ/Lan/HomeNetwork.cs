using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Icom_Web_Control.Services.Civ.Lan;

/// <summary>
/// Which addresses count as the operator's own network. IWC sends the radio's user ID
/// and password only to these, so a mistyped address can't send them to the internet.
/// A VPN's addresses are private ones too, so a VPN home still works.
/// </summary>
public static class HomeNetwork
{
    /// <summary>One of this PC's own IPv4 addresses, and how many bits of it name the network.</summary>
    public readonly record struct Own(IPAddress Address, int PrefixLength);

    public static bool Contains(IPAddress address, IEnumerable<Own>? own = null)
    {
        if (address.AddressFamily != AddressFamily.InterNetwork) return false;
        var b = address.GetAddressBytes();
        if (b[0] is 10 or 127
            || b[0] == 172 && b[1] is >= 16 and < 32
            || b[0] == 192 && b[1] == 168
            || b[0] == 169 && b[1] == 254
            || b[0] == 100 && b[1] is >= 64 and < 128)   // carrier and VPN addresses (Tailscale)
            return true;
        // A few places give every device a public address. Those on this PC's own network are still local.
        return (own ?? OwnAddresses()).Any(o => o.PrefixLength is >= 16 and < 32
            && (Number(o.Address) ^ Number(address)) >> (32 - o.PrefixLength) == 0);
    }

    /// <summary>What is wrong with a radio's address as typed, or null.</summary>
    public static string? HostProblem(string host)
    {
        if (host.Length > 253 || System.Uri.CheckHostName(host) is not (System.UriHostNameType.IPv4 or System.UriHostNameType.Dns))
            return "That isn't a network address. It looks like 192.168.1.50: the radio shows it in its SET menu, under Network.";
        return IPAddress.TryParse(host, out var a) && !Contains(a)
            ? "That is an internet address. Use the radio's address on your own network. From away from home, use a VPN." : null;
    }

    public static List<Own> OwnAddresses()
    {
        var found = new List<Own>();
        try
        {
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up || nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                foreach (var a in nic.GetIPProperties().UnicastAddresses)
                    if (a.Address.AddressFamily == AddressFamily.InterNetwork) found.Add(new Own(a.Address, a.PrefixLength));
            }
        }
        catch (NetworkInformationException) { }
        return found;
    }

    /// <summary>
    /// Every other address on this PC's networks. A network bigger than 1022 addresses
    /// is searched only around the PC's own, or the search would take minutes.
    /// </summary>
    public static List<IPAddress> Neighbours(IEnumerable<Own> own)
    {
        var seen = new HashSet<uint>();
        var list = new List<IPAddress>();
        foreach (var o in own)
        {
            if (o.PrefixLength > 30 || !Contains(o.Address, [])) continue;
            int prefix = o.PrefixLength < 22 ? 24 : o.PrefixLength;
            uint me = Number(o.Address), mask = uint.MaxValue << (32 - prefix), first = me & mask, last = first | ~mask;
            for (uint n = first + 1; n < last; n++)
                if (n != me && seen.Add(n)) list.Add(new IPAddress([(byte)(n >> 24), (byte)(n >> 16), (byte)(n >> 8), (byte)n]));
        }
        return list;
    }

    private static uint Number(IPAddress a)
    {
        var b = a.GetAddressBytes();
        return (uint)(b[0] << 24 | b[1] << 16 | b[2] << 8 | b[3]);
    }
}
