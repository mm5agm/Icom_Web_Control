using RadioWebControl.Core.Services.Recording;

namespace Icom_Web_Control.Services.Audio
{
    /// <summary>
    /// The QSO recorder: the radio's USB receive audio (the same device the CW
    /// reader and the RTTY tuner listen to) to .wav files, named from the time,
    /// frequency and mode. Takes a ReceiveAudioHold only while recording, and
    /// drops it when the recording stops, by hand or by itself.
    ///
    /// Receive only. Nothing here can key the radio.
    /// </summary>
    public sealed class QsoRecorderService : IDisposable
    {
        private readonly ReceiveAudioHold _audio;
        private readonly RadioStateService _state;
        private readonly ILogger<QsoRecorderService> _logger;
        private readonly SemaphoreSlim _gate = new(1, 1);
        private bool _holding;

        public RecordingLibrary Library { get; }
        public QsoRecorder Recorder { get; }

        public QsoRecorderService(ReceiveAudioHold audio, RadioStateService state, ILogger<QsoRecorderService> logger)
            : this(audio, state, logger, DefaultFolder) { }

        public QsoRecorderService(ReceiveAudioHold audio, RadioStateService state, ILogger<QsoRecorderService> logger, string folder)
        {
            _audio = audio;
            _state = state;
            _logger = logger;
            Library = new RecordingLibrary(folder, audio.Source.SampleRate);
            Recorder = new QsoRecorder(Library, audio.Source.SampleRate);
            Recorder.StoppedByItself += reason =>
            {
                _logger.LogInformation("QSO recording stopped by itself ({Reason})", reason);
                _ = LetGoAsync();
            };
        }

        /// <summary>Music\Icom Web Control Recordings, easy to find in Explorer.</summary>
        public static string DefaultFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "Icom Web Control Recordings");

        /// <summary>Starts recording. Returns the file name, or an error in words.</summary>
        public async Task<(string? Name, string? Error)> StartAsync(string? call)
        {
            await _gate.WaitAsync();
            try
            {
                if (Recorder.IsRecording)
                    return (Recorder.Status().Name, null);

                // The hold is taken even when the device won't open, so it is
                // always given back.
                var error = await _audio.AcquireAsync();
                if (error != null)
                {
                    await _audio.ReleaseAsync();
                    return (null, error);
                }

                try
                {
                    var hz = _state.ActiveVfo == 1 ? _state.FrequencyB : _state.FrequencyA;
                    var mode = _state.ActiveVfo == 1 ? _state.ModeB : _state.ModeA;
                    var name = Recorder.Start(hz, mode, call);
                    _audio.Source.FrameAvailable += OnFrame;
                    _holding = true;
                    _logger.LogInformation("QSO recording started: {Name}", name);
                    return (name, null);
                }
                catch (Exception ex)
                {
                    await _audio.ReleaseAsync();
                    _logger.LogWarning(ex, "QSO recording could not start");
                    return (null, $"Couldn't start recording: {ex.Message}");
                }
            }
            finally { _gate.Release(); }
        }

        /// <summary>Stops recording and returns the finished file, or null if it wasn't recording.</summary>
        public async Task<RecordingFile?> StopAsync()
        {
            var file = Recorder.Stop();
            await LetGoAsync();
            if (file != null)
                _logger.LogInformation("QSO recording saved: {Name} ({Seconds} s)", file.Name, file.Seconds);
            return file;
        }

        // Runs on the audio thread: Push only copies into a queue.
        private void OnFrame(ReadOnlyMemory<float> frame) => Recorder.Push(frame.Span);

        private async Task LetGoAsync()
        {
            await _gate.WaitAsync();
            try
            {
                if (!_holding) return;
                _holding = false;
                _audio.Source.FrameAvailable -= OnFrame;
                await _audio.ReleaseAsync();
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Releasing receive audio after recording");
            }
            finally { _gate.Release(); }
        }

        public void Dispose()
        {
            Recorder.Stop();
            _audio.Source.FrameAvailable -= OnFrame;
            Recorder.Dispose();
            _gate.Dispose();
        }
    }
}
