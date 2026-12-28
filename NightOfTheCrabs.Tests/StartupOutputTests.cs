using Xunit;

namespace NightOfTheCrabs.Tests;

public class StartupOutputTests
{
    [Fact]
    public async Task ConsoleIntroWaitsForContinueBeforeShowingStartingLocation()
    {
        var output = await GameProcess.RunAsync("quit\n");
        var intro = output.IndexOf("You are Cliff Davenport", StringComparison.Ordinal);
        var continuePrompt = output.IndexOf("Press any key to continue", StringComparison.Ordinal);
        var startingLocation = output.IndexOf("Living Room", StringComparison.Ordinal);

        Assert.True(intro >= 0, output);
        Assert.True(continuePrompt > intro, output);
        Assert.True(startingLocation > continuePrompt, output);
    }
}
