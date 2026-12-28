using NightOfTheCrabs;
using Xunit;

namespace NightOfTheCrabs.Tests;

public class GrisedaleCallTravelTests
{
    private const string RingingNotice = "The telephone is ringing in the living room.";

    [Fact]
    public async Task ActiveCallIsNotReportedAfterTravelToLlanbedr()
    {
        var output = await GameProcess.RunAsync("""
            take pipe
            up
            pack suitcase
            down
            north
            take tobacco
            south
            west
            yes
            quit
            """);

        var hotelArrival = output.IndexOf("Llanbedr Hotel", StringComparison.Ordinal);

        Assert.True(hotelArrival >= 0, output);
        Assert.DoesNotContain(RingingNotice, output[hotelArrival..]);
    }

    [Fact]
    public async Task CallDoesNotStartAudiblyWhenTravelTimePassesNineAm()
    {
        var output = await GameProcess.RunAsync("""
            time turn 1
            take pipe
            north
            take tobacco
            south
            up
            pack suitcase
            down
            time advance 50
            travel llanbedr
            quit
            """);

        Assert.Contains("Llanbedr Hotel", output);
        Assert.DoesNotContain(RingingNotice, output);
    }

    [Fact]
    public async Task IncomingCallCanStillBeAnsweredWhileInLondon()
    {
        var output = await GameProcess.RunAsync("""
            time advance 60
            answer phone
            score
            quit
            """);

        Assert.Contains(RingingNotice, output);
        Assert.Contains("Commander Grisedale", output);
        Assert.Contains("Total score: 3/100", output);
    }

    [Fact]
    public async Task TravelConfirmationLeavesAVisualGapBeforeTheNextPrompt()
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
            quit
            """);

        Assert.Contains("- south (Sand Dunes)" + Environment.NewLine + Environment.NewLine + "? ", output);
    }

}
