using MoonWorks.Audio;
using MoonWorks.Storage;

namespace Hulls;

/// <summary>
/// Plays sound files: one-off sounds, loops that fade in and out, and one piece of music at a time.
/// A missing file is logged and never stops the game. Without a device everything is silent, but what
/// would be heard can still be followed through Heard and Looping.
/// </summary>
sealed class Sounds(AudioDevice? device, TitleStorage? storage)
{
    readonly Dictionary<string, AudioBuffer?> _loaded = [];
    readonly Dictionary<string, PersistentVoice> _loops = [], _tunes = [];
    readonly Dictionary<string, float> _wanted = [];

    /// <summary>Called with the name of every one-off sound and piece of music as it starts.</summary>
    public Action<string>? Heard;
    /// <summary>Called with everything that changes what can be heard, for tools/mix.py.</summary>
    public Action<string>? Trace;
    public IEnumerable<string> Looping => _wanted.Keys;
    public string? Tune { get; private set; }

    public void Volume(float level) => device?.MasteringVoice.SetVolume(level);

    public AudioBuffer? Load(string name)
    {
        if (_loaded.TryGetValue(name, out var buffer)) return buffer;
        try { buffer = AudioDataWav.CreateBuffer(device, storage, $"assets/sounds/{name}.wav"); }
        catch (Exception e) { Files.Log($"Sound {name}: {e.Message}"); }
        if (buffer == null) Files.Log($"Sound {name} could not be loaded.");
        return _loaded[name] = buffer;
    }

    public bool Play(string name, float level = 1)
    {
        Heard?.Invoke(name);
        Trace?.Invoke(FormattableString.Invariant($"play {name} {level}"));
        if (device == null || Load(name) is not { } buffer) return false;
        var voice = device.Obtain<TransientVoice>(buffer.Format);
        voice.SetVolume(level);
        voice.Submit(buffer);
        voice.Play();
        return true;
    }

    static float Straight(float t) => t;

    /// <summary>Makes exactly these loops audible, at these levels. Others fade out but keep their place.</summary>
    public void Hold(IReadOnlyDictionary<string, float> wanted, float seconds)
    {
        foreach (var name in _wanted.Keys.Where(n => !wanted.ContainsKey(n)).ToList())
        {
            _wanted.Remove(name);
            Trace?.Invoke(FormattableString.Invariant($"loop {name} 0 {seconds}"));
            if (_loops.TryGetValue(name, out var voice)) voice.SetVolume(0, seconds, Straight);
        }
        foreach (var (name, level) in wanted)
        {
            if (_wanted.TryGetValue(name, out var now) && now == level) continue;
            _wanted[name] = level;
            Trace?.Invoke(FormattableString.Invariant($"loop {name} {level} {seconds}"));
            if (device == null) continue;
            if (!_loops.TryGetValue(name, out var voice))
            {
                if (Load(name) is not { } buffer) continue;
                _loops[name] = voice = new PersistentVoice(device, buffer.Format);
                voice.SetVolume(0);
                voice.Submit(buffer, true);
                voice.Play();
            }
            voice.SetVolume(level, seconds, Straight);
        }
    }

    /// <summary>Starts a piece of music, or lets the current one fade if there is no name.</summary>
    public void Music(string? name, float fade = 3)
    {
        if (name == Tune) return;
        Trace?.Invoke(FormattableString.Invariant($"music {name ?? "none"} {fade}"));
        if (Tune != null && _tunes.TryGetValue(Tune, out var old)) old.SetVolume(0, fade, Straight);
        Tune = name;
        if (name == null) return;
        Heard?.Invoke("music: " + name);
        if (device == null || Load(name) is not { } buffer) return;
        if (!_tunes.TryGetValue(name, out var voice)) _tunes[name] = voice = new PersistentVoice(device, buffer.Format);
        voice.Stop();                   // from the beginning, even if it was still fading out
        voice.SetVolume(1);
        voice.Submit(buffer);
        voice.Play();
    }
}
