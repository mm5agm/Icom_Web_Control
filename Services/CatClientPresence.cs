namespace Icom_Web_Control.Services
{
    /// <summary>
    /// Programs connected to IWC's rigctld port: WSJT-X, JS8Call, loggers and
    /// other Hamlib programs. While any is connected, closing the last browser
    /// tab doesn't close IWC, because those programs would lose the radio
    /// (Paul VK2AHB, WSPR overnight, 2026-12-07; YWC has had this since
    /// W2JAZ, 2026-11-27).
    /// </summary>
    public sealed class CatClientPresence
    {
        private int _rigctld;

        public void RigctldConnected() => Interlocked.Increment(ref _rigctld);
        public void RigctldDisconnected() => DecrementToZero(ref _rigctld);

        public int Rigctld => Volatile.Read(ref _rigctld);
        public bool Any => Rigctld > 0;

        /// <summary>For the log: "1 rigctld program (WSJT-X or a logger)".</summary>
        public string Describe()
        {
            int r = Rigctld;
            return r <= 0 ? "none"
                : r == 1 ? "1 rigctld program (WSJT-X or a logger)"
                : $"{r} rigctld programs (WSJT-X or loggers)";
        }

        private static void DecrementToZero(ref int count)
        {
            while (true)
            {
                int now = Volatile.Read(ref count);
                if (now <= 0) return;
                if (Interlocked.CompareExchange(ref count, now - 1, now) == now) return;
            }
        }
    }
}
