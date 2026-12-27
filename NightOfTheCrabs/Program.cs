using Avalonia;
using NightOfTheCrabs;

if (args.Contains("--console", StringComparer.OrdinalIgnoreCase))
{
    try
    {
        new MainGameClass(gameBeat: false).StartGame(consoleMode: true);
    }
    catch (Exception e)
    {
        Console.WriteLine("An error occurred while running the game.");
        Console.WriteLine(e);
        Console.ReadLine();
    }

    return;
}

try
{
    BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
}
catch (Exception e)
{
    Console.WriteLine("An error occurred while running the game.");
    Console.WriteLine(e);
}

static AppBuilder BuildAvaloniaApp() =>
    AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();