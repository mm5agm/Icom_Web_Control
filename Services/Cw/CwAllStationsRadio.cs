using RadioWebControl.Core.Services.Cw;

namespace Icom_Web_Control.Services.Cw
{
    /// <summary>
    /// This app's side of <see cref="CwAllStations"/>: the dial over CI-V, and
    /// the filter through Reader Mode, so that Stop puts the operator's back.
    /// </summary>
    public sealed class CwAllStationsRadio(
        CwReaderService reader,
        CwReaderModeService readerMode,
        IRadioController radio,
        RadioStateService state,
        ISettingsService settings,
        ILogger<CwAllStationsRadio> logger) : ICwAllStationsRadio
    {
        /// <summary>For a station whose speed is not known yet: ordinary hand speed.</summary>
        private const int UsualWpm = 20;

        public string? NotReady => !radio.IsConnected ? "The radio is not connected." : null;

        public string? Mode => state.ModeA;
        public bool LowerSideband => CwReaderService.IsLowerSideband(state.ModeA);
        public bool Transmitting => state.IsTransmitting;
        public bool ReaderRunning => reader.IsRunning;
        public double PitchHz => reader.PitchHz;
        public long DialHz => state.FrequencyA;

        public string? Warning => state.SplitMode != 0 ? "Split is on, so you would not transmit on this station's frequency." : null;

        public Task StartReaderAsync(CancellationToken ct) => reader.StartAsync(ct);

        public Task<long> ReadDialAsync(CancellationToken ct) => radio.GetFrequencyHzAsync(RadioVfo.A, ct);

        public async Task SetDialAsync(long hz, CancellationToken ct)
        {
            await radio.SetFrequencyHzAsync(RadioVfo.A, hz, ct);
            state.FrequencyA = hz;
            logger.LogInformation("CW station list: VFO A to {Hz}", hz);
        }

        public Task OpenFilterAsync(int widthHz, CancellationToken ct) => readerMode.OpenForAllStationsAsync(widthHz, ct);

        public async Task<int?> NarrowFilterAsync(int? wpm, CancellationToken ct)
        {
            int floor = (await settings.GetSettingsAsync()).CwReaderFilterHz;
            return (await readerMode.ApplyForAutoAsync(CwAutoTune.WidthForSpeedHz(wpm ?? UsualWpm, floor), ct)).IfWidthHz;
        }

        public Task RestoreFilterAsync(CancellationToken ct) => readerMode.RestoreAsync(ct);
    }
}
