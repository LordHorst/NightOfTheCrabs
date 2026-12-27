using NightOfTheCrabs.Inventory.Items;

namespace NightOfTheCrabs;

public static class Output
{
    private static int _pendingPoints;

    public static event Action<string>? TextWritten;
    public static event Action? ExitRequested;

    internal static void QueuePointsAwarded(int points)
    {
        if (points > 0)
            _pendingPoints += points;
    }

    internal static void TypeWrite(string? text = null)
    {
        if (string.IsNullOrEmpty(text))
        {
            Write("");
            return;
        }

        if (TextWritten != null)
        {
            Write(text);
            return;
        }

#if DEBUG
        Console.Write(text);
#else
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(30); // 30ms delay between each character
        }
#endif

        Thread.Sleep(10); // 1 second delay after each line
    }

    internal static string TypeWriteLine(string? text = null, int characterDelay = 30, int lineDelay = 3000)
    {
        text = AppendPendingPoints(text);
        if (string.IsNullOrEmpty(text))
        {
            Write(Environment.NewLine);
            return "";
        }

        if (TextWritten != null)
        {
            Write(text + Environment.NewLine);
            return "";
        }

#if DEBUG
        Console.Write(text);
        lineDelay = 1;
#else
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(characterDelay); // 30ms delay between each character
        }
#endif

        Console.WriteLine();
        Thread.Sleep(lineDelay);
        return "";
    }

    private static string? AppendPendingPoints(string? text)
    {
        if (_pendingPoints == 0)
            return text;

        var points = _pendingPoints;
        _pendingPoints = 0;
        var unit = points == 1 ? "point" : "points";
        var suffix = $"(you gain {points} {unit})";

        return string.IsNullOrEmpty(text) ? suffix : $"{text} {suffix}";
    }

    internal static void Write(string text)
    {
        if (TextWritten is { } handler)
            handler(text);
        else
            Console.Write(text);
    }

    internal static void RequestExit()
    {
        TypeWriteLine("Goodbye!");
        if (ExitRequested is { } handler)
            handler();
        else
            Environment.Exit(0);
    }

    internal static void InventoryItems(List<Item?> items)
    {
        Write(Environment.NewLine);
        if (!items.Any())
        {
            TypeWriteLine("Your inventory is empty.");
            return;
        }

        TypeWriteLine("In your inventory you have:");
        foreach (var item in items)
        {
            TypeWriteLine($"- {item?.Name}");
        }

        Write(Environment.NewLine);
    }
}