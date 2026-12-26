using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Win32;
using Icom_Web_Control.Services;

namespace Icom_Web_Control.Pages
{
    public class AboutModel : PageModel
    {
        private readonly ISettingsService _settingsService;
        private readonly RadioStateService _radioStateService;
        private readonly IRadioController _radio;
        private readonly Icom_Web_Control.Services.Civ.ICivClient _link;

        public AboutModel(ISettingsService settingsService, RadioStateService radioStateService,
                          IRadioController radio, Icom_Web_Control.Services.Civ.ICivClient link)
        {
            _settingsService = settingsService;
            _radioStateService = radioStateService;
            _radio = radio;
            _link = link;
        }

        // Surfaced to the view for the Diagnostics block.
        public string Version           { get; private set; } = AppVersion.Display;
        public string ReleaseDate       { get; private set; } = AppVersion.ReleaseDate;
        public string RadioModel        { get; private set; } = "—";
        public string BandPlan          { get; private set; } = "—";
        public string SerialPort        { get; private set; } = "—";
        public int    BaudRate          { get; private set; }
        public bool   IsConnected       { get; private set; }
        public string RadioLink         { get; private set; } = "USB";
        public string LinkSetting       { get; private set; } = "Auto";
        public string BandScope         { get; private set; } = "(unknown)";
        public string DxClusterHost     { get; private set; } = "(off)";
        public string DxClusterCallsign { get; private set; } = "(blank)";
        public string DotNetVersion     { get; private set; } = System.Environment.Version.ToString();
        public string OsDescription     { get; private set; } = System.Runtime.InteropServices.RuntimeInformation.OSDescription;
        public string Cpu               { get; private set; } = ReadCpuInfo();
        public string Memory            { get; private set; } = ReadMemoryInfo();
        public IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> TestedFirmware { get; }
            = AppVersion.TestedFirmware;

        /// <summary>
        /// One-line summary used in the diagnostics text block (which gets
        /// pasted into bug reports). Format: "FTdx101MP: Main=V01-28 Display=V01-51 ...".
        /// Multiple radios joined with " | " on the same line.
        /// </summary>
        public string TestedFirmwareSummary => string.Join(" | ",
            AppVersion.TestedFirmware.Select(r =>
                $"{r.Key}: {string.Join(" ", r.Value.Select(kv => $"{kv.Key.Replace(" ", "")}={kv.Value}"))}"));

        public async Task OnGetAsync()
        {
            var s = await _settingsService.GetSettingsAsync();
            RadioModel  = s.RadioModel;
            BandPlan    = s.BandPlan;
            SerialPort  = s.SerialPort;
            BaudRate    = s.BaudRate;
            IsConnected = _radioStateService.IsConnected;
            // The address stays out: this text goes into public bug reports.
            RadioLink   = _link.NetworkAddress == null ? "USB" : "network";
            LinkSetting = s.FullNetwork ? "Full network operation" : s.ConnectionMode;

            // Band scope. This line used to read "SDR device" and list the
            // SdrDeviceKeyA/B settings inherited from YWC — always "(none
            // configured)" on IWC, where the spectrum comes from the radio's own
            // scope over CI-V. That told a "no spectrum" bug report nothing, and
            // actively misled: the first two reports both read it as the cause.
            // Report the scope's real state instead (GitHub #1).
            var scope = _radio.GetScopeDiagnostics();
            var age = scope.SecondsSinceLastSweep;
            // A refusal sits above the counters, not below them. When the radio
            // has declined to stream, every counter is zero and the generic
            // "no sweep has ever arrived" is true but useless — it was the whole
            // content of #47, whose cause the app already knew and could name.
            // Flat rather than nested: at five branches the staircase indentation
            // this used to carry put the last arm off the right of the screen.
            BandScope =
                !IsConnected                    ? "radio not connected"
              : scope.NoScope                   ? "none on this radio"
              : !scope.Enabled                  ? "switched off by the operator"
              : scope.BlockedReason is { } why  ? $"BLOCKED by the radio — {why}"
              : age is null                     ? $"on, but NO sweep has ever arrived (discarded {scope.SweepsDiscarded})"
              : $"on, {scope.SweepsCompleted} sweeps / {scope.SweepsDiscarded} discarded, " +
                $"last {age:0.0}s ago" +
                // The delivery rate belongs in a pasted bug report as much as
                // the drop count: "the waterfall misses CW" and "the waterfall
                // stutters" look identical in the counts and differ here.
                (scope.SweepsPerSecond is { } rate ? $", {rate:0.0} sweeps/sec" : "");
            if (s.DxClusterEnabled && !string.IsNullOrWhiteSpace(s.DxClusterHost))
                DxClusterHost = $"{s.DxClusterHost}:{s.DxClusterPort}";
            if (!string.IsNullOrWhiteSpace(s.DxClusterLoginCallsign))
                DxClusterCallsign = s.DxClusterLoginCallsign;
        }

        // ── Host hardware probes (Windows-only — fine since IWC is WinExe) ──
        //
        // Added 2026-06-15 so bug reports show whether the user's shack PC
        // can realistically drive two SDRs + radio polling + spectrum render
        // without saturating CPU or running out of RAM. Cheap to compute,
        // no extra dependencies — registry + P/Invoke into kernel32.

        private static string ReadCpuInfo()
        {
            if (!OperatingSystem.IsWindows())
                return $"(unknown), {System.Environment.ProcessorCount} logical cores";
            try
            {
                // Same key Task Manager uses for the CPU name shown in
                // Performance > CPU. Read-only, no admin needed.
                using var key = Registry.LocalMachine.OpenSubKey(
                    @"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
                var name = key?.GetValue("ProcessorNameString") as string;
                var cleaned = string.IsNullOrWhiteSpace(name) ? "(unknown)" : name.Trim();
                return $"{cleaned}, {System.Environment.ProcessorCount} logical cores";
            }
            catch
            {
                return $"(unknown), {System.Environment.ProcessorCount} logical cores";
            }
        }

        private static string ReadMemoryInfo()
        {
            try
            {
                var status = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
                if (GlobalMemoryStatusEx(ref status))
                {
                    var totalGiB = status.ullTotalPhys / (1024.0 * 1024 * 1024);
                    return $"{totalGiB:0.#} GB";
                }
            }
            catch { }
            return "(unknown)";
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct MEMORYSTATUSEX
        {
            public uint  dwLength;
            public uint  dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);
    }
}
