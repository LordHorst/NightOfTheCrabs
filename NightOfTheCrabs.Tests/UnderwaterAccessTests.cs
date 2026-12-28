using Xunit;

namespace NightOfTheCrabs.Tests;

public class UnderwaterAccessTests
{
    [Fact]
    public async Task CaveRequiresDivingKitAndChargeCannotBePlantedFromShore()
    {
        var output = await GameProcess.RunAsync(
            CampaignFlowTests.ChapterTwoWithPat + Environment.NewLine +
            CampaignFlowTests.ChapterThreeEvidenceAndParaquat + Environment.NewLine +
            """
            wait 4320
            drop diving kit
            use explosive charge
            east
            south
            south
            east
            east
            down
            score
            quit
            """);

        Assert.Contains("Detonating a disc of high explosive in a guesthouse", output);
        Assert.Contains("You need the diving kit before you can enter the underwater cave.", output);
        Assert.DoesNotContain("The water closes over your head", output);
#if DEBUG
        Assert.Contains("Chapter Four: 3/25 (in progress)", output);
#endif
    }
}
