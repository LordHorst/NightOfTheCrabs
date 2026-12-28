using Xunit;

namespace NightOfTheCrabs.Tests;

public class HotelNpcTests
{
    [Fact]
    public async Task MrsJonesCanBeAskedAboutBartholomewAndMovesBetweenHotelRooms()
    {
        var output = await GameProcess.RunAsync("""
            take pipe
            up
            pack suitcase
            down
            north
            take tobacco
            south
            answer phone
            west
            yes
            wait
            north
            ask Mrs Jones about Bartholomew
            south
            west
            north
            look
            south
            south
            west
            north
            time advance 600
            ask Mrs Jones about Bartholomew
            time advance 420
            look
            quit
            """);

        Assert.Contains("You ask Mrs Jones about Bartholomew.", output);
        Assert.Contains("he wanders along the beach", output);
        Assert.Contains("Mrs Jones comes in with a ledger under her arm.", output);
        Assert.Contains("Hotel Office", output);
        Assert.Contains("That item doesn't exist.", output);
        Assert.Contains("Mrs Jones is in her office, checking the hotel ledger", output);
    }
}
