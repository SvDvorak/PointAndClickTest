using Hulls.Story;
using MoonWorks;

namespace Hulls;

static class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--headless") Files.Home = Path.GetFullPath(args[1]);
        Files.StartLog();
        Logger.LogInfo = line => Files.Log("engine: " + line);
        Logger.LogWarn = line => Files.Log("engine warning: " + line);
        Logger.LogError = line => Files.Log("engine error: " + line);
        try
        {
            if (args.Contains("--headless")) { Environment.ExitCode = new Headless().Run(); return; }
            new App(app =>
                args.Contains("check") ? new HardwareCheck(app) :
                new RoomScreen(app, Book.Load(Files.Asset("story")), "landing")).Run();
        }
        catch (Exception e)
        {
            Files.Log(e.ToString());
            Environment.ExitCode = 1;
            if (!args.Contains("--headless"))
                Game.ShowRuntimeError("Seventy-Three Hulls", $"The game had to stop.\n\n{e.Message}\n\nDetails are in {Path.Combine(Files.Home, "log.txt")}");
        }
    }
}
