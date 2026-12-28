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
            read bookshelf
            examine book
            take book
            inventory
            quit
            """);

        Assert.Contains("A well-used bookshelf crowded with paperbacks, Reader's Digest volumes, and dog-eared magazines", output);
        Assert.Contains("You leaf through a Reader's Digest Condensed Book", output);
        Assert.Contains("Interesting. I might want to study this properly later.", output);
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
