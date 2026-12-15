using System;
using System.IO;

namespace Icom_Web_Control.Services.Civ
{
    /// <summary>Why the radio's COM port did not open (ported from YWC #460).</summary>
    public enum ConnectFailure
    {
        None,
        /// <summary>The port isn't in the system's list: radio off, or its USB cable out.</summary>
        PortMissing,
        /// <summary>Access denied: another program has the port open.</summary>
        PortInUse,
        Other,
    }

    public static class ConnectFailureText
    {
        /// <summary>Access denied means another program holds the port, not that the radio is off.</summary>
        public static ConnectFailure Classify(Exception ex) => ex switch
        {
            UnauthorizedAccessException => ConnectFailure.PortInUse,
            IOException io when io.Message.Contains("in use", StringComparison.OrdinalIgnoreCase)
                             || io.Message.Contains("denied", StringComparison.OrdinalIgnoreCase) => ConnectFailure.PortInUse,
            _ => ConnectFailure.Other,
        };

        /// <summary>The plain message the pages show while IWC keeps trying.</summary>
        public static string Describe(ConnectFailure failure, string port) => failure switch
        {
            ConnectFailure.PortInUse =>
                $"{port} is in use by another program (WSJT-X, a logger, HRD…). Close it, or connect that program through IWC's rigctld or CAT port instead. IWC keeps trying and connects as soon as {port} is free.",
            ConnectFailure.PortMissing =>
                $"{port} isn't there. Check the radio is switched on and its USB cable is plugged in, or choose the right port in Settings → Radio & CAT (or press Find my radio there). IWC keeps trying and connects as soon as {port} appears.",
            _ =>
                $"{port} would not open. IWC keeps trying every few seconds.",
        };

        /// <summary>Shown while the port is open but the radio doesn't answer.</summary>
        public static string RadioNotAnswering(string port) =>
            $"The radio isn't answering on {port}. It may be switched off: press the power button, or switch it on at the radio. IWC keeps checking and connects when it answers.";
    }
}
