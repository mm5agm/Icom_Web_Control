namespace Icom_Web_Control.Services
{
    /// <summary>
    /// Single source of truth for the HTTP port IWC is actually listening on.
    /// Resolved once at startup in <c>Program.cs</c> by probing the user's
    /// configured port and (if necessary) the nine fallbacks above it, then
    /// registered as a singleton so every consumer — Kestrel, the browser
    /// launcher, the system-tray tooltip and right-click menu, and the
    /// Settings page UI — reads the same value.
    ///
    /// Replaces the previous pattern where the port was hardcoded as "8080"
    /// in five different places that had to be kept in sync by hand
    /// (Issue #13).
    /// </summary>
    public sealed class HttpPortInfo
    {
        public int Port { get; }

        /// <summary>Host for local URLs: localhost, or the bound address when
        /// WebAddress is a specific IP (that server does not answer on localhost).</summary>
        public string Host { get; }

        /// <summary>Convenience: e.g. <c>http://localhost:8080</c>.</summary>
        public string RootUrl => $"http://{Host}:{Port}";

        /// <summary>The HTTPS port, when HTTPS is on and listening (Settings, with a certificate).</summary>
        public int? HttpsPort { get; }
        public bool HttpsActive => HttpsPort is not null;

        public HttpPortInfo(int port, int? httpsPort = null, string host = "localhost")
        {
            Port = port;
            HttpsPort = httpsPort;
            Host = string.IsNullOrWhiteSpace(host) ? "localhost" : host;
        }
    }
}
