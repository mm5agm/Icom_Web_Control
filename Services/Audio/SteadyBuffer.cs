namespace Icom_Web_Control.Services.Audio
{
    /// <summary>
    /// Sound from the radio's clock, played on the computer's clock. The two never run at
    /// quite the same speed, so a plain queue slowly fills or empties and then skips, and
    /// one skip can cost an FT8 decode. This plays very slightly faster or slower instead,
    /// by up to 0.05% (under 1 Hz on a 1500 Hz tone), to keep about the same amount waiting.
    /// </summary>
    public sealed class SteadyBuffer
    {
        public const double MaxTrim = 0.0005;
        private const double AverageSeconds = 5;

        private readonly object _lock = new();
        private readonly int _rate, _target, _most;
        private readonly float[] _ring;
        private long _written;      // samples ever put in
        private double _position;   // where playing has got to, on the same count
        private double _waiting;    // smoothed samples waiting
        private bool _playing;

        /// <summary>Times the sound ran out, or was cut because too much had piled up.</summary>
        public long Gaps { get; private set; }

        /// <summary>How much faster (+) or slower (-) than normal it is playing.</summary>
        public double Trim { get; private set; }

        public SteadyBuffer(int rate = 48_000, int targetMs = 150, int mostMs = 600)
        {
            _rate = rate;
            _target = rate / 1000 * targetMs;
            _most = rate / 1000 * mostMs;
            _ring = new float[_most * 2];
        }

        public int Waiting { get { lock (_lock) return (int)(_written - (long)_position); } }

        public void Write(ReadOnlySpan<float> samples)
        {
            lock (_lock)
            {
                foreach (var s in samples) _ring[_written++ % _ring.Length] = s;
                if (_written - _position <= _most) return;
                // Nobody has played for a while: go on from the newest sound.
                _position = _written - _target;
                _waiting = _target;
                if (_playing) Gaps++;
            }
        }

        /// <summary>Fills all of <paramref name="output"/>, with silence when there is nothing to play.</summary>
        public void Read(Span<float> output)
        {
            lock (_lock)
            {
                if (!_playing)
                {
                    if (_written - _position < _target) { output.Clear(); return; }
                    _playing = true;
                    _position = Math.Max(_written - _target, 1);
                    _waiting = _target;
                }
                double share = Math.Min(1, output.Length / (AverageSeconds * _rate));
                _waiting += (_written - _position - _waiting) * share;
                Trim = Math.Clamp((_waiting - _target) / _target * 0.001, -MaxTrim, MaxTrim);
                double step = 1 + Trim;

                for (int i = 0; i < output.Length; i++)
                {
                    long at = (long)_position;
                    if (at + 2 >= _written)
                    {
                        output[i..].Clear();
                        _playing = false;
                        Gaps++;
                        return;
                    }
                    output[i] = Between(At(at - 1), At(at), At(at + 1), At(at + 2), (float)(_position - at));
                    _position += step;
                }
            }
        }

        private float At(long n) => n < 0 ? 0 : _ring[n % _ring.Length];

        // A cubic curve through the four samples round the point.
        private static float Between(float a, float b, float c, float d, float t) =>
            b + 0.5f * t * (c - a + t * (2 * a - 5 * b + 4 * c - d + t * (3 * (b - c) + d - a)));
    }
}
