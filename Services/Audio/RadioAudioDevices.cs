using System.Runtime.InteropServices;

namespace Icom_Web_Control.Services.Audio
{
    /// <summary>
    /// Which sound devices are inside the Icom.
    ///
    /// An Icom with a USB socket has its COM ports and its sound card as two
    /// USB devices on a small hub inside the radio (the IC-7300MK2: Icom's own
    /// device with the CI-V ports, and a C-Media "USB Audio Device"; the older
    /// IC-7300: a Silicon Labs CP2102 and a TI "USB Audio CODEC"). Some radios
    /// carry the sound card in the same USB device as the ports. Windows can say
    /// which hub a device is on, so a sound device on the same small hub as the
    /// Icom's ports is the radio's own. That tells it apart from a Yaesu's
    /// "USB AUDIO CODEC" or a headset plugged in beside it.
    ///
    /// It only reads what Windows already knows about the devices. No sound
    /// device or port is opened. (YWC's RadioAudioDevices does the same for a Yaesu.)
    /// </summary>
    public static class RadioAudioDevices
    {
        public sealed record Found(IReadOnlySet<string> Inputs, IReadOnlySet<string> Outputs)
        {
            public static readonly Found None = new(
                new HashSet<string>(StringComparer.OrdinalIgnoreCase),
                new HashSet<string>(StringComparer.OrdinalIgnoreCase));

            /// <summary>True when <paramref name="deviceName"/> is one of the radio's inputs or outputs.</summary>
            public bool IsRadio(string? deviceName, bool input) =>
                Matches(input ? Inputs : Outputs, deviceName);
        }

        /// <summary>Icom's USB vendor id: the IC-7300MK2, IC-705, IC-9700, IC-7610 and others.</summary>
        private const string IcomVendor = "VID_0C26";

        /// <summary>The Silicon Labs CP2102 inside the older IC-7300 and IC-7100.</summary>
        private const string Cp2102 = "VID_10C4&PID_EA60";

        /// <summary>
        /// An Icom's own hub has two or three devices on it. On a bigger hub the
        /// other devices are the PC's (a radio plugged into a USB hub), so only the
        /// Icom's own device counts there.
        /// </summary>
        private const int MaxOthersOnRadioHub = 2;

        /// <summary>
        /// The Windows names of the recording and playback devices inside any Icom
        /// that is plugged in. Empty on Linux and macOS, and when no Icom is plugged in.
        /// </summary>
        public static Found Find()
        {
            if (!OperatingSystem.IsWindows()) return Found.None;
            try
            {
                using var root = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum");
                using var usb = root?.OpenSubKey("USB");
                if (root == null || usb == null) return Found.None;

                var containers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var radioHubs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var devices = new List<(string Id, string? Parent, string? Container, bool Radio)>();

                foreach (var device in usb.GetSubKeyNames())
                {
                    if (device.Contains("&MI_", StringComparison.OrdinalIgnoreCase)) continue;
                    bool radio = device.StartsWith(IcomVendor, StringComparison.OrdinalIgnoreCase)
                                 || device.Equals(Cp2102, StringComparison.OrdinalIgnoreCase);
                    using var deviceKey = usb.OpenSubKey(device);
                    foreach (var instance in deviceKey?.GetSubKeyNames() ?? Array.Empty<string>())
                    {
                        var id = $@"USB\{device}\{instance}";
                        var parent = ParentOf(id);
                        if (parent == null) continue; // not plugged in
                        using var key = deviceKey!.OpenSubKey(instance);
                        var container = key?.GetValue("ContainerID") as string;
                        devices.Add((id, parent, container, radio));
                        if (!radio) continue;
                        // 1. The Icom's own device: its sound card may be inside it.
                        if (container != null) containers.Add(container);
                        radioHubs.Add(parent);
                    }
                }

                // 2. The other devices on the Icom's own (small) hub.
                foreach (var hub in radioHubs)
                {
                    var others = devices.Where(d => !d.Radio && string.Equals(d.Parent, hub, StringComparison.OrdinalIgnoreCase)).ToList();
                    if (others.Count > MaxOthersOnRadioHub) continue;
                    foreach (var d in others)
                        if (d.Container != null) containers.Add(d.Container);
                }
                if (containers.Count == 0) return Found.None;

                // 3. The sound endpoints in those containers. Capture endpoints
                //    have ids starting {0.0.1., playback ones {0.0.0.
                var inputs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var outputs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using var endpoints = root.OpenSubKey(@"SWD\MMDEVAPI");
                foreach (var instance in endpoints?.GetSubKeyNames() ?? Array.Empty<string>())
                {
                    using var key = endpoints!.OpenSubKey(instance);
                    if (key?.GetValue("ContainerID") is not string container || !containers.Contains(container)) continue;
                    if (key.GetValue("FriendlyName") is not string name || string.IsNullOrWhiteSpace(name)) continue;
                    if (!IsPresent($@"SWD\MMDEVAPI\{instance}")) continue;
                    if (instance.StartsWith("{0.0.1.", StringComparison.Ordinal)) inputs.Add(name);
                    else if (instance.StartsWith("{0.0.0.", StringComparison.Ordinal)) outputs.Add(name);
                }
                return new Found(inputs, outputs);
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException
                                           or IOException or DllNotFoundException or EntryPointNotFoundException)
            {
                return Found.None;
            }
        }

        /// <summary>
        /// Whether a sound library's device name is one of <paramref name="windowsNames"/>.
        /// Names can come back cut short (the old MME interface stops at 31
        /// characters), so a shortened name matches the start of the full one.
        /// </summary>
        public static bool Matches(IReadOnlySet<string> windowsNames, string? deviceName)
        {
            if (string.IsNullOrWhiteSpace(deviceName)) return false;
            if (windowsNames.Contains(deviceName)) return true;
            return deviceName.Length >= 24 &&
                   windowsNames.Any(n => n.StartsWith(deviceName, StringComparison.OrdinalIgnoreCase));
        }

        // ── Windows Configuration Manager: only devices that are plugged in now ──

        private const int CR_SUCCESS = 0;

        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        private static extern int CM_Locate_DevNodeW(out uint devInst, string deviceId, int flags);

        [DllImport("cfgmgr32.dll")]
        private static extern int CM_Get_Parent(out uint parent, uint devInst, int flags);

        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        private static extern int CM_Get_Device_IDW(uint devInst, char[] buffer, int length, int flags);

        private static bool IsPresent(string deviceId) =>
            CM_Locate_DevNodeW(out _, deviceId, 0) == CR_SUCCESS;

        // The device id of the parent (for a USB device, its hub), or null when
        // the device is not plugged in.
        private static string? ParentOf(string deviceId)
        {
            if (CM_Locate_DevNodeW(out var node, deviceId, 0) != CR_SUCCESS) return null;
            if (CM_Get_Parent(out var parent, node, 0) != CR_SUCCESS) return null;
            var buffer = new char[400];
            if (CM_Get_Device_IDW(parent, buffer, buffer.Length, 0) != CR_SUCCESS) return null;
            var id = new string(buffer).TrimEnd('\0');
            var end = id.IndexOf('\0');
            return end >= 0 ? id[..end] : id;
        }
    }
}
