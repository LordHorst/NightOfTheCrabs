using NightOfTheCrabs.Inventory.Items;

namespace NightOfTheCrabs;

public static class Output
{
    private static int _pendingPoints;
    private static int _linesOnCurrentPage;
    private static bool _suppressOutput;
    private const string ContinuePrompt = "Press any key to continue";

    public static event Action<string>? TextWritten;
    public static event Action? ExitRequested;

    internal static bool SuppressOutput
    {
        get => _suppressOutput;
        set => _suppressOutput = value;
    }

    internal static void ResetTransientState()
    {
        _pendingPoints = 0;
        _linesOnCurrentPage = 0;
    }

    internal static void QueuePointsAwarded(int points)
    {
        if (points > 0)
            _pendingPoints += points;
    }

    internal static void TypeWrite(string? text = null)
    {
        if (_suppressOutput)
            return;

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

        if (Console.IsOutputRedirected)
        {
            Console.Write(text);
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

    internal static string TypeWriteLine(string? text = null, int characterDelay = 30, int lineDelay = 3000,
        bool paginate = true)
    {
        text = AppendPendingPoints(text);
        if (_suppressOutput)
            return "";

        if (string.IsNullOrEmpty(text))
        {
            if (TextWritten is not null)
                Write(Environment.NewLine);
            else
                WriteConsolePaged(Environment.NewLine, 0, paginate);
            return "";
        }

        if (TextWritten != null)
        {
            Write(text + Environment.NewLine);
            return "";
        }

        if (Console.IsOutputRedirected)
        {
            Console.WriteLine(text);
            return "";
        }

#if DEBUG
        characterDelay = 0;
        lineDelay = 1;
#endif

        WriteConsolePaged(text + Environment.NewLine, characterDelay, paginate);
        if (lineDelay > 0)
            Thread.Sleep(lineDelay);
        return "";
    }

    private static void WriteConsolePaged(string text, int characterDelay, bool paginate)
    {
        var canPause = paginate && !Console.IsInputRedirected && !Console.IsOutputRedirected;
        if (!paginate)
            _linesOnCurrentPage = 0;

        var pageHeight = canPause ? Math.Max(1, Console.WindowHeight - 1) : int.MaxValue;
        var lineWidth = canPause ? Math.Max(1, Console.WindowWidth - 1) : int.MaxValue;
        var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        for (var index = 0; index < lines.Length - 1; index++)
        {
            var line = lines[index];
            if (line.Length == 0)
            {
                WriteConsoleLine(string.Empty, characterDelay);
                CountLine(canPause);
                continue;
            }

            for (var start = 0; start < line.Length; start += lineWidth)
            {
                var length = Math.Min(lineWidth, line.Length - start);
                WriteConsoleLine(line.Substring(start, length), characterDelay);
                CountLine(canPause);
            }
        }

        void CountLine(bool shouldPause)
        {
            if (!shouldPause)
                return;

            _linesOnCurrentPage++;
            if (_linesOnCurrentPage < pageHeight)
                return;

            Console.Write(ContinuePrompt);
            Console.ReadKey(intercept: true);
            Console.Write($"\r{new string(' ', ContinuePrompt.Length)}\r");
            _linesOnCurrentPage = 0;
        }
    }

    private static void WriteConsoleLine(string line, int characterDelay)
    {
        foreach (var character in line)
        {
            Console.Write(character);
            if (characterDelay > 0)
                Thread.Sleep(characterDelay);
        }

        Console.WriteLine();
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
        if (_suppressOutput)
            return;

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