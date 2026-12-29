using Xunit;

namespace NightOfTheCrabs.Tests;

public class InventoryAndClockTests
{
    [Fact]
    public void GuiClockShowsCalendarDateAndGameDay()
    {
        Assert.Equal("05 Aug, 08:00 (Day 1)", GameClock.GuiDisplayTime);
    }

    [Fact]
    public async Task DroppedItemMovesToNewRoomAndStaysThereOnRevisit()
    {
        var output = await GameProcess.RunAsync("""
            time turn 1
            take pipe
            north
            drop pipe
            south
            look
            inventory
            north
            inventory
            quit
            """);

        Assert.Contains("You put the Pipe on the kitchen counter", output);
        Assert.Equal(1, CountOccurrences(output, "Your pipe on a wooden table"));
        Assert.Equal(1, CountOccurrences(output, "Your pipe on the kitchen counter"));
        Assert.Contains("Your inventory is empty.", output);
    }

    [Fact]
    public async Task GameClockSupportsArbitraryAdvancesAndAdjustableTurnDurations()
    {
        var output = await GameProcess.RunAsync("""
            time
            time advance 25
            time
            time turn 5
            wait
            time
            wait 7
            time
            quit
            """);

        Assert.Contains("Current game time: 05 Aug, 08:00 (Day 1). One turn takes 10 minutes.", output);
        Assert.Contains("Time advances by 25 minutes. It is now Day 1, 08:25.", output);
        Assert.Contains("A turn now takes 5 minutes.", output);
        Assert.Contains("You wait for 5 minutes. It is now Day 1, 08:30.", output);
        Assert.Contains("You wait for 7 minutes. It is now Day 1, 08:37.", output);
        Assert.Contains("Current game time: 05 Aug, 08:37 (Day 1). One turn takes 5 minutes.", output);
    }

    [Fact]
    public async Task TimeAndClockShowSameDateAndDoNotAdvanceGameTime()
    {
        var output = await GameProcess.RunAsync("""
            time
            clock
            clock
            quit
            """);

        Assert.Equal(3, CountOccurrences(output, "Current game time: 05 Aug, 08:00 (Day 1)."));
    }

    [Fact]
    public async Task InventoryAndScoreDoNotAdvanceGameTime()
    {
        var output = await GameProcess.RunAsync("""
            time turn 10
            inventory
            score
            inv
            list
            i
            time
            quit
            """);

        Assert.Contains("Current game time: 05 Aug, 08:00 (Day 1). One turn takes 10 minutes.", output);
        Assert.Equal(1, CountOccurrences(output, "Current game time: 05 Aug, 08:00 (Day 1)."));
    }

    [Fact]
    public async Task OutdoorMovementStopsAtAnHourAfterSunsetAndSleepResumesAtSunrise()
    {
        var output = await GameProcess.RunAsync("""
            time turn 0.0001
            take pipe
            up
            pack suitcase
            down
            north
            take tobacco
            south
            west
            yes
            south
            time advance 600.999
            time
            east
            time advance 0.9999
            west
            sleep
            time
            west
            quit
            """);

        Assert.Contains("Current game time: 05 Aug, 22:01 (Day 1).", output);
        Assert.Contains("It is too dark to see your way outside. Wait until morning.", output);
        Assert.Contains("You sleep until morning. It is now Day 2, 05:42.", output);
        Assert.Contains("Current game time: 06 Aug, 05:42 (Day 2).", output);
        var afterSunrise = output[output.IndexOf("You sleep until morning", StringComparison.Ordinal)..];
        Assert.Contains("south (South End Beach)", afterSunrise);
        Assert.DoesNotContain("It is too dark to see your way outside.", afterSunrise);
    }

    [Fact]
    public async Task SleepEndsExactlyAtSunriseWithoutAnExtraTurn()
    {
        var output = await GameProcess.RunAsync("""
            time advance 842
            sleep
            time
            quit
            """);

        Assert.Contains("You sleep until morning. It is now Day 2, 05:42.", output);
        Assert.Contains("Current game time: 06 Aug, 05:42 (Day 2).", output);
    }

    [Fact]
    public async Task CannotDropAnItemThatIsNotInInventory()
    {
        var output = await GameProcess.RunAsync("""
            drop coffee
            drop nonexistent
            look
            quit
            """);

        Assert.Contains("You don't have Coffee Cup to drop.", output);
        Assert.Contains("That item doesn't exist.", output);
        Assert.Contains("A cup of freshly brewed coffee", output);
    }

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += value.Length;
        }

        return count;
    }
}
