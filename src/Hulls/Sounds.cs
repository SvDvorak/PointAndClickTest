using MoonWorks.Audio;
using MoonWorks.Storage;

namespace Hulls;

/// <summary>Plays sound files. A missing file is logged and never stops the game. Without a device everything is silent.</summary>
sealed class Sounds(AudioDevice? device, TitleStorage? storage)
{
    readonly Dictionary<string, AudioBuffer?> _loaded = [];

    public void Volume(float level) => device?.MasteringVoice.SetVolume(level);

    public AudioBuffer? Load(string name)
    {
        if (_loaded.TryGetValue(name, out var buffer)) return buffer;
        try { buffer = AudioDataWav.CreateBuffer(device, storage, $"assets/sounds/{name}.wav"); }
        catch (Exception e) { Files.Log($"Sound {name}: {e.Message}"); }
        if (buffer == null) Files.Log($"Sound {name} could not be loaded.");
        return _loaded[name] = buffer;
    }

    public bool Play(string name)
    {
        if (device == null || Load(name) is not { } buffer) return false;
        var voice = device.Obtain<TransientVoice>(buffer.Format);
        voice.Submit(buffer);
        voice.Play();
        return true;
    }
}
