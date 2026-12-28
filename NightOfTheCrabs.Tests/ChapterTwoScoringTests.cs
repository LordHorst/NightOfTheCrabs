using Xunit;

namespace NightOfTheCrabs.Tests;

public class ChapterTwoScoringTests
{
    [Fact]
    public async Task OptionalChapterTwoActionsCanReachTheTwentyFivePointCap()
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
            east
            take camera
            west
            west
            yes
            north
            west
            up
            take binoculars
            take walking stick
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
            use binoculars
            use cell door
            use telephone
            use Pat
            pat follow
            east
            north
            examine bookshelf
            read book
            south
            east
            read notice
            west
            south
            examine signpost
            use walking stick
            south
            use driftwood
            west
            use Bartholomew
            examine flotsam
            east
            east
            examine claw marks
            use camera
            east
            use sea
            score
            quit
            """);

        Assert.Contains("Chapter Two score: 25/25.", output);
#if DEBUG
        Assert.Contains("Chapter Two: 25/25 (complete)", output);
#endif
    }

    [Fact]
    public async Task BinocularsDoNotTriggerArrestUntilClawMarksSuggestAircraftConnection()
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
            examine pilotless aircraft
            west
            south
            east
            examine claw marks
            west
            north
            east
            use binoculars
            quit
            """);

        var refusal = output.IndexOf("I'm not a spy.", StringComparison.Ordinal);
        var aircraftSighting = output.IndexOf("A thin mechanical whine", StringComparison.Ordinal);
        var secondAircraftSighting = output.IndexOf("The whine returns", StringComparison.Ordinal);
        var suspicion = output.IndexOf("Could the military aircraft have anything to do with these impossible marks?", StringComparison.Ordinal);
        var aircraftInspection = output.IndexOf("Two wheels, utterly conventional.", StringComparison.Ordinal);
        var arrest = output.IndexOf("End of Chapter One.", StringComparison.Ordinal);

        Assert.True(refusal >= 0 && refusal < suspicion, output);
        Assert.Contains("I'm curious what they're hiding inside that compound", output);
        Assert.True(aircraftSighting >= 0 && aircraftSighting < suspicion, output);
        Assert.True(secondAircraftSighting > suspicion, output);
        Assert.True(suspicion < aircraftInspection && aircraftInspection < arrest, output);
    }
}
