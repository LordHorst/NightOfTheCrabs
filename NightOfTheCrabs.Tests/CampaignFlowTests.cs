using Xunit;

namespace NightOfTheCrabs.Tests;

public class CampaignFlowTests
{
    internal const string ChapterTwoWithPat = """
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
        south
        south
        east
        east
        walk along the beach
        sleep
        talk pat
        use telephone
        """;

    internal const string ChapterThreeEvidenceAndParaquat = """
        east
        north
        examine bookshelf
        read book
        south
        south
        south
        east
        east
        examine crab tracks
        north
        examine torn sack
        examine flotsam
        south
        west
        west
        north
        north
        east
        east
        use shopkeeper
        west
        west
        west
        """;

    internal const string ChapterFourBombRoute = """
        east
        south
        south
        east
        east
        use diving kit
        down
        use explosive charge
        """;

    [Fact]
    public async Task CampaignReachesSuccessfulChapterFourEnding()
    {
        var output = await GameProcess.RunAsync(
            ChapterTwoWithPat + Environment.NewLine +
            ChapterThreeEvidenceAndParaquat + Environment.NewLine +
            """
            wait 4320
            """ + Environment.NewLine +
            ChapterFourBombRoute + Environment.NewLine +
            """
            use commander
            east
            east
            east
            south
            use crop-sprayer
            score
            quit
            """);

#if DEBUG
        Assert.Contains("Chapter One: ", output);
        Assert.Contains("Chapter Two: ", output);
        Assert.Contains("Chapter Three: 25/25 (complete)", output);
#endif
#if DEBUG
        Assert.Contains("Chapter Four: 25/25 (complete)", output);
#endif
        Assert.Contains("T H E   E N D", output);
        Assert.Contains("Total score: ", output);
    }

    [Fact]
    public async Task MissingEvidenceAtDeadlineEndsGameWithoutStartingChapterFour()
    {
        var output = await GameProcess.RunAsync(
            ChapterTwoWithPat + Environment.NewLine +
            """
            wait 4320
            score
            inventory
            quit
            """);

        Assert.Contains("THE SOURCE WAS NEVER FOUND", output);
        Assert.DoesNotContain("Chapter Four begins", output);
        Assert.Contains("The story has ended.", output);
#if DEBUG
        Assert.Contains("Chapter Four: 0/25 (not started)", output);
#endif
    }

    [Fact]
    public async Task NoParaquatLeadsToCoastOverrunEnding()
    {
        var evidenceWithoutParaquat = ChapterThreeEvidenceAndParaquat
            .Replace("use shopkeeper" + Environment.NewLine, string.Empty, StringComparison.Ordinal);
        var output = await GameProcess.RunAsync(
            ChapterTwoWithPat + Environment.NewLine +
            evidenceWithoutParaquat + Environment.NewLine +
            """
            wait 4320
            """ + Environment.NewLine +
            ChapterFourBombRoute + Environment.NewLine +
            """
            use commander
            wait until morning
            score
            quit
            """);

        Assert.Contains("THE COAST WAS LOST", output);
#if DEBUG
        Assert.Contains("Chapter Four: 25/25 (complete)", output);
#endif
    }

    [Fact]
    public async Task ChapterTwoCanEndWithoutPatAndUsesSoloNarrative()
    {
        var withoutPat = ChapterTwoWithPat
            .Replace("use Pat" + Environment.NewLine, string.Empty, StringComparison.Ordinal)
            .Replace("pat follow" + Environment.NewLine, string.Empty, StringComparison.Ordinal);
        var output = await GameProcess.RunAsync(withoutPat + Environment.NewLine + "score\nquit\n");
        var sceneStart = output.IndexOf("Alone at the water's edge", StringComparison.Ordinal);
        var sceneEnd = output.IndexOf("End of Chapter Two.", sceneStart, StringComparison.Ordinal);

        Assert.True(sceneStart >= 0, output);
        Assert.True(sceneEnd > sceneStart, output);
        Assert.DoesNotContain("Pat", output[sceneStart..sceneEnd]);
#if DEBUG
        Assert.Contains("Chapter Two: ", output);
#endif
    }

    [Fact]
    public async Task TravelRequiresPackedSuitcasePipeAndTobacco()
    {
        var output = await GameProcess.RunAsync("""
            west
            yes
            up
            take suitcase
            down
            west
            yes
            take pipe
            north
            take tobacco
            south
            west
            yes
            quit
            """);

        Assert.Contains("Better pack the suitcase first.", output);
        Assert.Contains("without both your pipe and tobacco", output);
        Assert.Contains("You load the packed suitcase into the car", output);
        Assert.Contains("Llanbedr Hotel", output);
    }

    [Theory]
    [InlineData(0, "hot coffee")]
    [InlineData(20, "lukewarm")]
    [InlineData(40, "coffee is cold")]
    public async Task CoffeeMessageMatchesElapsedGameTime(int minutes, string expectedMessage)
    {
        var commands = (minutes == 0 ? string.Empty : $"wait {minutes}\n") +
                       "drink coffee\nquit\n";
        var output = await GameProcess.RunAsync(commands);

        Assert.Contains(expectedMessage, output);
        Assert.Contains("(you gain 1 point)", output);
    }
}
