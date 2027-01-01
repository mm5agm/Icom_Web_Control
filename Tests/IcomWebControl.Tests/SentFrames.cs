using System.Collections;

namespace IcomWebControl.Tests;

/// <summary>
/// The frames a test radio was sent. The app's poll thread adds to it while the
/// test reads it, which a plain List does not allow: now and then a test found a
/// null in it and failed for no fault of the app. Reading it gives a copy.
/// </summary>
internal sealed class SentFrames : IReadOnlyList<byte[]>
{
    private readonly List<byte[]> _frames = new();

    public void Add(byte[] frame) { lock (_frames) _frames.Add(frame); }
    public void Clear() { lock (_frames) _frames.Clear(); }
    public int Count { get { lock (_frames) return _frames.Count; } }
    public byte[] this[int index] { get { lock (_frames) return _frames[index]; } }
    public IEnumerator<byte[]> GetEnumerator()
    {
        byte[][] copy;
        lock (_frames) copy = _frames.ToArray();
        return ((IEnumerable<byte[]>)copy).GetEnumerator();
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
