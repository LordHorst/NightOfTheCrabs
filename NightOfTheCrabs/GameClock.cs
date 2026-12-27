using System.Globalization;
using static NightOfTheCrabs.Output;

namespace NightOfTheCrabs;

public static class GameClock
{
    private static readonly DateTime StartTime = new(1972, 6, 21, 17, 0, 0);

    public static DateTime CurrentTime { get; private set; } = StartTime;
    public static TimeSpan TurnDuration { get; private set; } = TimeSpan.FromMinutes(10);
    public static event Action<DateTime>? TimeChanged;

    public static string DisplayTime =>
        $"Day {(CurrentTime.Date - StartTime.Date).Days + 1}, {CurrentTime:HH:mm}";

    public static void SetTurnDuration(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), "A turn must take a positive amount of time.");

        TurnDuration = duration;
    }

    public static void AdvanceTurn() => Advance(TurnDuration);

    public static void Advance(TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), "Game time cannot move backwards.");

        CurrentTime += duration;
        TimeChanged?.Invoke(CurrentTime);
    }

    public static bool HandleCommand(string input)
    {
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
            return false;

        if (parts[0].Equals("wait", StringComparison.OrdinalIgnoreCase))
        {
            if (parts.Length == 3 && parts[1].Equals("until", StringComparison.OrdinalIgnoreCase) &&
                parts[2].Equals("morning", StringComparison.OrdinalIgnoreCase))
                return false;

            if (parts.Length == 1)
            {
                Advance(TurnDuration);
                TypeWriteLine($"You wait for {FormatMinutes(TurnDuration.TotalMinutes)}. It is now {DisplayTime}.");
                return true;
            }

            if (parts.Length == 2 && TryGetMinutes(parts[1], out var waitMinutes) && waitMinutes > 0)
            {
                Advance(TimeSpan.FromMinutes(waitMinutes));
                TypeWriteLine($"You wait for {FormatMinutes(waitMinutes)}. It is now {DisplayTime}.");
                return true;
            }

            TypeWriteLine("Use 'wait' or 'wait <minutes>' with a positive number of minutes.");
            return true;
        }

        if (!parts[0].Equals("time", StringComparison.OrdinalIgnoreCase))
            return false;

        if (parts.Length == 1)
        {
            TypeWriteLine($"Current game time: {DisplayTime}. One turn takes {TurnDuration.TotalMinutes.ToString(CultureInfo.InvariantCulture)} minutes.");
            return true;
        }

        if (parts.Length == 3 && parts[1].Equals("turn", StringComparison.OrdinalIgnoreCase) &&
            TryGetMinutes(parts[2], out var turnMinutes) && turnMinutes > 0)
        {
            SetTurnDuration(TimeSpan.FromMinutes(turnMinutes));
            TypeWriteLine($"A turn now takes {turnMinutes.ToString(CultureInfo.InvariantCulture)} minutes.");
            return true;
        }

        if (parts.Length == 3 && parts[1].Equals("advance", StringComparison.OrdinalIgnoreCase) &&
            TryGetMinutes(parts[2], out var advanceMinutes) && advanceMinutes >= 0)
        {
            Advance(TimeSpan.FromMinutes(advanceMinutes));
            TypeWriteLine($"Time advances by {advanceMinutes.ToString(CultureInfo.InvariantCulture)} minutes. It is now {DisplayTime}.");
            return true;
        }

        TypeWriteLine("Use 'time', 'time turn <minutes>', or 'time advance <minutes>'.");
        return true;
    }

    private static bool TryGetMinutes(string value, out double minutes) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out minutes) &&
        double.IsFinite(minutes);

    private static string FormatMinutes(double minutes) =>
        $"{minutes.ToString(CultureInfo.InvariantCulture)} {(minutes == 1 ? "minute" : "minutes")}";
}
