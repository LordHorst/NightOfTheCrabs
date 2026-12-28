using Xunit;

namespace NightOfTheCrabs.Tests;

public class HotelInteractionTests
{
    [Fact]
    public async Task CanBrowseCommonRoomReadingAndPickUpCrabBookBeforeSeeingCrabs()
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
            north
            take practical sea fishing
            take reader's digest
            take popular mechanics
            take book
            inventory
            quit
            """);

        Assert.Contains("A well-used bookshelf crowded with paperbacks, Reader's Digest volumes, and dog-eared magazines", output);
        Assert.Contains("You skim a chapter on beach casting.", output);
        Assert.Contains("You flip through Reader's Digest:", output);
        Assert.Contains("You browse a 1968 issue of Popular Mechanics.", output);
        Assert.Contains("Interesting. You might want to study it properly later.", output);
        Assert.DoesNotContain("You pick up the Practical Sea Fishing.", output);
        Assert.DoesNotContain("You pick up the Reader's Digest.", output);
        Assert.DoesNotContain("You pick up the Popular Mechanics.", output);
        Assert.DoesNotContain("You pick up the Crustacea:", output);
        Assert.Contains("In your inventory you have:", output);
    }

    [Fact]
    public async Task HotelAtticUsesUpAndDownAndExteriorIsNamedClearly()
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
            north
            south
            north
            west
            up
            take binoculars
            down
            east
            south
            quit
            """);

        Assert.Contains("Llanbedr Hotel, Outside", output);
        Assert.Contains("- up (Attic Room)", output);
        Assert.Contains("- down (Hallway)", output);
        Assert.Contains("- south (Llanbedr Hotel, Outside)", output);
    }
}
