using Xunit;

namespace NightOfTheCrabs.Tests;

public class ProgressionRegressionTests
{
    [Fact]
    public async Task ChapterOneCanReachItsPointCapWithoutDoubleAwardingPickupPoints()
    {
        var output = await GameProcess.RunAsync("""
            take pipe
            drop pipe
            take pipe
            up
            pack suitcase
            down
            north
            take tobacco
            take knife
            take cookie
            eat cookie
            south
            answer phone
            take coffee
            drink coffee
            east
            use microscope
            examine specimen tank
            take camera
            west
            west
            yes
            north
            west
            up
            take binoculars
            down
            east
            south
            south
            south
            east
            examine claw marks
            west
            north
            east
            examine pilotless aircraft
            score
            quit
            """);

        Assert.Contains("Chapter One score: 25/25.", output);
#if DEBUG
        Assert.Contains("Chapter One: 25/25 (complete)", output);
#endif
        Assert.Equal(1, CountOccurrences(output, "You pick up the Pipe. (you gain 3 points)"));
    }
    
    [Fact]
    public async Task PatCannotFollowFromDifferentLocation()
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
                                                west
                                                up
                                                take binoculars
                                                down
                                                east
                                                south
                                                south
                                                east
                                                use binoculars
                                                west
                                                south
                                                east
                                                examine claw marks
                                                west
                                                north
                                                east
                                                examine pilotless aircraft
                                                use cell door
                                                use telephone
                                                use Pat
                                                pat stay
                                                east
                                                pat follow
                                                quit
                                                """);

        Assert.Contains("Pat will wait here.", output);
        Assert.Contains("Pat isn't here.", output);
    }

    [Fact]
    public async Task PatCanWaitBehindThenFollowAcrossLocationChanges()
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
            west
            up
            take binoculars
            down
            east
            south
            south
            east
            use binoculars
            west
            south
            east
            examine claw marks
            west
            north
            east
            examine pilotless aircraft
            use cell door
            use telephone
            use Pat
            pat stay
            east
            west
            pat follow
            east
            south
            score
            quit
            """);

        Assert.Contains("Pat will wait here.", output);
        Assert.Contains("Pat will follow you.", output);
        Assert.Equal(2, CountOccurrences(output, "Pat follows you."));
        Assert.Contains("Pat is here", output);
    }

    [Fact]
    public async Task DeadlineDoesNotExpireOneMinuteEarlyButDoesAtTheBoundary()
    {
        var output = await GameProcess.RunAsync(
            CampaignFlowTests.ChapterTwoWithPat + Environment.NewLine +
            """
            wait 4309
            time
            wait 1
            score
            quit
            """);

        var finalMinuteWait = output.IndexOf("You wait for 1 minute.", StringComparison.Ordinal);
        var ending = output.IndexOf("THE SOURCE WAS NEVER FOUND", StringComparison.Ordinal);

        Assert.True(finalMinuteWait >= 0, output);
        Assert.True(ending > finalMinuteWait, output);
        Assert.Contains("You wait for 4309 minutes.", output);
    }

    [Fact]
    public async Task ClockDisplaysDayRolloverAfterLongWait()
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
            wait 620
            time
            quit
            """);

        Assert.Contains("Current game time: 06 Aug, 00:00 (Day 2).", output);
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
