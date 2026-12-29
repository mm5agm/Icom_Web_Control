using System.Net;
using System.Net.Sockets;
using Icom_Web_Control.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

// A program that keyed the radio over the network and then vanished must not
// leave it transmitting. The retry until the radio confirms is CivRadioController's.
public sealed class RigctldLostLinkTests
{
    [Fact]
    public async Task A_client_connection_is_watched_for_a_lost_network()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync((IPEndPoint)listener.LocalEndpoint);
            var accepted = await listener.AcceptTcpClientAsync();
            var socket = accepted.Client;
            var server = new RigctldServer(null!, null!, NullLogger<RigctldServer>.Instance);

            var handling = server.HandleClientAsync(accepted, default);

            Assert.NotEqual(0, (int)socket.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive)!);
            client.Close();
            await handling.WaitAsync(TimeSpan.FromSeconds(20));
        }
        finally { listener.Stop(); }
    }
}
