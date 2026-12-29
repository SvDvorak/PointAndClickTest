using System.Text.Json;
using Hulls.Story;

namespace Hulls;

/// <summary>The one save. The previous one is kept as a spare, and is used if the newest is damaged.</summary>
static class Saves
{
    static string Current => Path.Combine(Files.Home, "save.json");
    static string Spare => Path.Combine(Files.Home, "save.previous.json");

    public static void Write(Situation now)
    {
        try
        {
            var fresh = Path.Combine(Files.Home, "save.new.json");
            File.WriteAllText(fresh, now.ToJson());
            if (File.Exists(Current)) File.Replace(fresh, Current, Spare);
            else File.Move(fresh, Current);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Files.Log("Could not save: " + e.Message); }
    }

    public static Situation? Read(Book book)
    {
        foreach (var path in new[] { Current, Spare })
        {
            try
            {
                if (File.Exists(path) && Situation.FromJson(File.ReadAllText(path)) is { } now && book.Rooms.ContainsKey(now.Room)) return now;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Files.Log("Could not read a save: " + e.Message); }
        }
        return null;
    }
}

/// <summary>Volume and fullscreen, kept apart from the save.</summary>
sealed class Settings
{
    public int Volume { get; set; } = 70;
    public bool Fullscreen { get; set; }
    static string Place => Path.Combine(Files.Home, "settings.json");

    public static Settings Read()
    {
        try { if (File.Exists(Place) && JsonSerializer.Deserialize<Settings>(File.ReadAllText(Place)) is { Volume: >= 0 and <= 100 } s) return s; }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException) { Files.Log("Could not read the settings: " + e.Message); }
        return new Settings();
    }

    public void Write()
    {
        try { File.WriteAllText(Place, JsonSerializer.Serialize(this)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Files.Log("Could not save the settings: " + e.Message); }
    }
}
