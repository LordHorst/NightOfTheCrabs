using System.Globalization;
using static NightOfTheCrabs.Output;

namespace NightOfTheCrabs;

public static class GameClock
{
    private static readonly DateTime StartTime = new(1972, 8, 5, 8, 0, 0);
    private static readonly TimeOnly[] AugustSunrises = ParseTimes(
        "05:34 05:36 05:38 05:39 05:41 05:42 05:44 05:46 05:47 05:49 05:51 05:52 05:54 05:56 05:57 05:59 06:01 06:03 06:04 06:06 06:08 06:09 06:11 06:13 06:14 06:16 06:18 06:19 06:21 06:23 06:24");
    private static readonly TimeOnly[] AugustSunsets = ParseTimes(
        "21:09 21:07 21:06 21:04 21:02 21:00 20:58 20:56 20:54 20:52 20:50 20:48 20:46 20:44 20:42 20:40 20:38 20:36 20:34 20:32 20:29 20:27 20:25 20:23 20:20 20:18 20:16 20:14 20:11 20:09 20:07");
    private static readonly TimeOnly[] SeptemberSunrises = ParseTimes(
        "06:26 06:28 06:30 06:31 06:33 06:35 06:36 06:38 06:40 06:41 06:43 06:45 06:46 06:48 06:50 06:52 06:53 06:55 06:57 06:58 07:00 07:02 07:03 07:05 07:07 07:08 07:10 07:12 07:14 07:15");
    private static readonly TimeOnly[] SeptemberSunsets = ParseTimes(
        "20:04 20:02 20:00 19:57 19:55 19:53 19:50 19:48 19:46 19:43 19:41 19:39 19:36 19:34 19:31 19:29 19:27 19:24 19:22 19:19 19:17 19:15 19:12 19:10 19:07 19:05 19:03 19:00 18:58 18:55");

    public static DateTime CurrentTime { get; private set; } = StartTime;
    public static TimeSpan TurnDuration { get; private set; } = TimeSpan.FromMinutes(10);
    public static event Action<DateTime>? TimeChanged;

    public static int DayNumber => (CurrentTime.Date - StartTime.Date).Days + 1;
    public static string DisplayTime =>
        $"Day {DayNumber}, {CurrentTime:HH:mm}";
    public static string GuiDisplayTime =>
        $"{CurrentTime.ToString("dd MMM, HH:mm", CultureInfo.InvariantCulture)} (Day {DayNumber})";
    public static bool IsTooDarkOutside =>
        CurrentTime.TimeOfDay < GetSunrise(CurrentTime).ToTimeSpan() ||
        CurrentTime.TimeOfDay >= GetSunset(CurrentTime).AddHours(1).ToTimeSpan();

    public static void SetTurnDuration(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), "A turn must take a positive amount of time.");

        TurnDuration = duration;
    }

    internal static void Reset()
    {
        CurrentTime = StartTime;
        TurnDuration = TimeSpan.FromMinutes(10);
        TimeChanged?.Invoke(CurrentTime);
    }

    public static void AdvanceTurn() => Advance(TurnDuration);

    public static void Advance(TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), "Game time cannot move backwards.");

        CurrentTime += duration;
        TimeChanged?.Invoke(CurrentTime);
    }

    public static TimeSpan TimeUntilNextSunrise()
    {
        var sunrise = CurrentTime.Date.Add(GetSunrise(CurrentTime).ToTimeSpan());
        if (sunrise <= CurrentTime)
            sunrise = CurrentTime.Date.AddDays(1).Add(GetSunrise(CurrentTime.AddDays(1)).ToTimeSpan());

        return sunrise - CurrentTime;
    }

    public static TimeSpan TimeUntilNightfall()
    {
        var nightfall = CurrentTime.Date.Add(GetSunset(CurrentTime).AddHours(1).ToTimeSpan());
        return nightfall > CurrentTime ? nightfall - CurrentTime : TimeSpan.Zero;
    }

    private static TimeOnly GetSunrise(DateTime date) =>
        GetScheduleTime(date, AugustSunrises, SeptemberSunrises, new TimeOnly(6, 0));

    private static TimeOnly GetSunset(DateTime date) =>
        GetScheduleTime(date, AugustSunsets, SeptemberSunsets, new TimeOnly(20, 0));

    private static TimeOnly GetScheduleTime(DateTime date, TimeOnly[] august, TimeOnly[] september, TimeOnly fallback)
    {
        var schedule = date.Month switch
        {
            8 => august,
            9 => september,
            _ => null
        };

        return schedule != null && date.Day <= schedule.Length ? schedule[date.Day - 1] : fallback;
    }

    private static TimeOnly[] ParseTimes(string times) =>
        times.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(time => TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture))
            .ToArray();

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

        if (!parts[0].Equals("time", StringComparison.OrdinalIgnoreCase) &&
            !parts[0].Equals("clock", StringComparison.OrdinalIgnoreCase))
            return false;

        if (parts.Length == 1)
        {
            TypeWriteLine($"Current game time: {GuiDisplayTime}. One turn takes {TurnDuration.TotalMinutes.ToString(CultureInfo.InvariantCulture)} minutes.");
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
