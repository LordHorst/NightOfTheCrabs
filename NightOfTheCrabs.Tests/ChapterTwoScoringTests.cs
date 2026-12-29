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
            use Bartholomew
            use driftwood
            west
            examine flotsam
            east
            east
            examine claw marks
            use camera
            east
            walk along the beach
            score
            quit
            """);

        Assert.Contains("Chapter Two score: 25/25.", output);
        Assert.Contains("Bartholomew shoulders his sack and ambles east toward the tideline.", output);
        Assert.Contains("'Sea's been wrong this week,' Bartholomew says", output);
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
            examine pilotless aircraft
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
        Assert.Contains("\n\nA thin mechanical whine", output.Replace("\r\n", "\n"));
        Assert.True(secondAircraftSighting > suspicion, output);
        Assert.True(suspicion < aircraftInspection && aircraftInspection < arrest, output);
        Assert.Equal(1, CountOccurrences(output, "Two wheels, utterly conventional."));
    }

    [Fact]
    public async Task WithoutGrisedalesCallThreeTruthfulInterrogationsEarnRelease()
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
            tell lie
            tell truth
            tell truth
            tell truth
            ask Mrs Jones about Bartholomew
            use Pat
            quit
            """);

        Assert.Contains("A day passes in the cell.", output);
        Assert.Contains("Answer the officer's questions with 'tell truth' or 'tell lie'", output);
        Assert.Contains("You give them a lie.", output);
        Assert.Contains("After three rounds of questions, your account holds together.", output);
        Assert.Contains("Mrs Jones introduces her guest Pat Benson", output);
        Assert.Contains("Pat is here", output);
        Assert.Contains("You ask Mrs Jones about Bartholomew.", output);
        Assert.Contains("Then let's take a walk along the beach", output);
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
