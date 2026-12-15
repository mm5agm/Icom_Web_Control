using System.Runtime.InteropServices;
using Icom_Web_Control.Services.Audio;

namespace Icom_Web_Control.Services.Voice
{
    /// <summary>
    /// Reads Windows' volume and mute for a playback device through Core Audio.
    /// WinMM can say which Core Audio endpoint a wave device number is, so no
    /// matching by name. It never sets either.
    /// </summary>
    internal static class EndpointVolume
    {
        private const uint QueryIdSize = 0x0800 + 18;   // DRV_QUERYFUNCTIONINSTANCEIDSIZE
        private const uint QueryId = 0x0800 + 17;       // DRV_QUERYFUNCTIONINSTANCEID
        private const uint ClsctxAll = 23;

        public static PlaybackVolume? Read(int waveOutIndex)
        {
            if (waveOutIndex < 0) return null;
            if (EndpointId(waveOutIndex) is not { } id) return null;

            object? enumerator = null, device = null, volume = null;
            try
            {
                enumerator = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E"))!);
                if (((IMMDeviceEnumerator)enumerator!).GetDevice(id, out var d) != 0) return null;
                device = d;
                var iid = typeof(IAudioEndpointVolume).GUID;
                if (d.Activate(ref iid, ClsctxAll, IntPtr.Zero, out volume) != 0) return null;
                var v = (IAudioEndpointVolume)volume;
                if (v.GetMasterVolumeLevelScalar(out float level) != 0 || v.GetMute(out bool muted) != 0) return null;
                return new PlaybackVolume((int)Math.Round(level * 100), muted);
            }
            finally
            {
                foreach (var o in new[] { volume, device, enumerator })
                    if (o is not null) Marshal.ReleaseComObject(o);
            }
        }

        private static string? EndpointId(int index)
        {
            if (waveOutMessage((IntPtr)index, QueryIdSize, out int bytes, IntPtr.Zero) != 0 || bytes is <= 2 or > 4096) return null;
            var buffer = Marshal.AllocHGlobal(bytes);
            try
            {
                return waveOutMessage((IntPtr)index, QueryId, buffer, (IntPtr)bytes) == 0 ? Marshal.PtrToStringUni(buffer) : null;
            }
            finally { Marshal.FreeHGlobal(buffer); }
        }

        [DllImport("winmm.dll")]
        private static extern int waveOutMessage(IntPtr device, uint message, out int size, IntPtr unused);

        [DllImport("winmm.dll")]
        private static extern int waveOutMessage(IntPtr device, uint message, IntPtr buffer, IntPtr bytes);

        // The unused methods keep the ones that are used in their places in each vtable.
        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            void EnumAudioEndpoints();
            void GetDefaultAudioEndpoint();
            [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice device);
        }

        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig] int Activate(ref Guid iid, uint context, IntPtr parameters, [MarshalAs(UnmanagedType.IUnknown)] out object result);
        }

        [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioEndpointVolume
        {
            void RegisterControlChangeNotify();
            void UnregisterControlChangeNotify();
            void GetChannelCount();
            void SetMasterVolumeLevel();
            void SetMasterVolumeLevelScalar();
            void GetMasterVolumeLevel();
            [PreserveSig] int GetMasterVolumeLevelScalar(out float level);
            void SetChannelVolumeLevel();
            void SetChannelVolumeLevelScalar();
            void GetChannelVolumeLevel();
            void GetChannelVolumeLevelScalar();
            void SetMute();
            [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool muted);
        }
    }
}
