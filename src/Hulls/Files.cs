namespace Hulls;

/// <summary>Where the game reads its content and keeps its own files.</summary>
static class Files
{
    /// <summary>The player's own folder. Headless runs point it somewhere else.</summary>
    public static string Home { get; set; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SeventyThreeHulls");

    static readonly object Gate = new();

    public static string Asset(string name) => Path.Combine(AppContext.BaseDirectory, "assets", name);

    public static void StartLog()
    {
        Directory.CreateDirectory(Home);
        File.WriteAllText(Path.Combine(Home, "log.txt"), $"Started {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n");
    }

    public static void Log(string line)
    {
        lock (Gate) File.AppendAllText(Path.Combine(Home, "log.txt"), line + "\n");
    }
}
