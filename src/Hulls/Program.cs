using MoonWorks;

namespace Hulls;

static class Program
{
    static void Main(string[] args)
    {
        Files.StartLog();
        Logger.LogInfo = line => Files.Log("engine: " + line);
        Logger.LogWarn = line => Files.Log("engine warning: " + line);
        Logger.LogError = line => Files.Log("engine error: " + line);
        try
        {
            new App(app => args.Contains("--selftest") ? new SelfTest(app) : new HardwareCheck(app)).Run();
        }
        catch (Exception e)
        {
            Files.Log(e.ToString());
            Environment.ExitCode = 1;
            if (!args.Contains("--selftest"))
                Game.ShowRuntimeError("Seventy-Three Hulls", $"The game had to stop.\n\n{e.Message}\n\nDetails are in {Path.Combine(Files.Home, "log.txt")}");
        }
    }
}
