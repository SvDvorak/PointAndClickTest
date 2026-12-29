using Hulls.Story;
using MoonWorks;

namespace Hulls;

static class Program
{
    static void Main(string[] args)
    {
        if (args.Length >= 2 && args[0] is "--headless" or "--play") Files.Home = Path.GetFullPath(args[1]);
        Files.StartLog();
        Logger.LogInfo = line => Files.Log("engine: " + line);
        Logger.LogWarn = line => Files.Log("engine warning: " + line);
        Logger.LogError = line => Files.Log("engine error: " + line);
        try
        {
            if (args.Contains("--headless"))
            {
                Environment.ExitCode = args.Length > 3 && args[2] == "soak" ? new Headless().Soak(double.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture)) : new Headless().Run();
                return;
            }
            if (args.Contains("--play")) { Environment.ExitCode = new PlaySession(Files.Home).Run(args[2..]); return; }
            new App(app =>
                args.Contains("check") ? new HardwareCheck(app) :
                new TitleScreen(app, Book.Load(Files.Asset("story")))).Run();
        }
        catch (Exception e)
        {
            Files.Log(e.ToString());
            Environment.ExitCode = 1;
            if (args.Contains("--play")) Console.WriteLine("THE GAME CRASHED: " + e);
            else if (!args.Contains("--headless"))
                Game.ShowRuntimeError("Seventy-Three Hulls", $"The game had to stop.\n\n{e.Message}\n\nDetails are in {Path.Combine(Files.Home, "log.txt")}");
        }
    }
}
