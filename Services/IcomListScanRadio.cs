using Icom_Web_Control.Services.Civ;
using RadioWebControl.Core.Models;
using RadioWebControl.Core.Services;

namespace Icom_Web_Control.Services;

/// <summary>
/// The list scan's view of an Icom radio. It scans on the VFO a memory recall
/// would use (the active one) and tunes with the same mode-then-frequency the
/// recall sends, through the CI-V seam. Nothing else changes on each step.
/// The S-meter poll reads the receiver being heard into SMeterA.
/// </summary>
public sealed class IcomListScanRadio : IListScanRadio
{
    private readonly IRadioController _radio;
    private readonly RadioStateService _state;

    public IcomListScanRadio(IRadioController radio, RadioStateService state)
    {
        _radio = radio;
        _state = state;
    }

    private bool OnB => _state.ActiveVfo == 1;

    public bool IsConnected => _radio.IsConnected;
    public bool IsTransmitting => _state.IsTransmitting;
    public long FrequencyHz => OnB ? _state.FrequencyB : _state.FrequencyA;
    public int SMeterRaw => _state.SMeterA ?? 0;
    public bool HasSquelchStatus => true;
    public Task<bool?> ReadSquelchOpenAsync(CancellationToken ct) => _radio.ReadSquelchOpenAsync(ct);

    public Task TuneAsync(AppMemory memory, CancellationToken ct) => SetAsync(memory, false, ct);

    public async Task<string?> GoToAsync(AppMemory memory, CancellationToken ct) =>
        await SetAsync(memory, true, ct) ? null
        : "The radio didn't take the frequency." + (RadioProfile.OrDefault(_radio.ModelId).HasMemoryMode
            ? " If it is on a memory channel, press VFO first." : "");

    // checkTaken: leave the shown frequency alone if the radio refuses. A scan
    // doesn't: one missed answer would look like someone tuning away.
    private async Task<bool> SetAsync(AppMemory memory, bool checkTaken, CancellationToken ct)
    {
        bool b = OnB;
        var vfo = b ? RadioVfo.B : RadioVfo.A;
        string? current = b ? _state.ModeB : _state.ModeA;
        if (!string.IsNullOrEmpty(memory.Mode)
            && !string.Equals(current, memory.Mode, StringComparison.OrdinalIgnoreCase))
        {
            // Mode before frequency, as the recall does, so a CW pitch offset
            // is applied before the VFO is tuned.
            await _radio.SetModeAsync(vfo, memory.Mode, ct);
            if (b) _state.ModeB = memory.Mode; else _state.ModeA = memory.Mode;
            await Task.Delay(50, ct);
        }
        bool taken = await _radio.SetFrequencyHzAsync(vfo, memory.FrequencyHz, ct);
        if (checkTaken && !taken) return false;
        if (b) _state.FrequencyB = memory.FrequencyHz; else _state.FrequencyA = memory.FrequencyHz;
        return taken;
    }
}
