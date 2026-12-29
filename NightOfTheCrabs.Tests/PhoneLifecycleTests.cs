using Xunit;

namespace NightOfTheCrabs.Tests;

public class PhoneLifecycleTests
{
    [Theory]
    [InlineData("use phone")]
    [InlineData("take telephone")]
    [InlineData("take phone")]
    public async Task IncomingCallCanBeAnsweredWithUseOrTakeAliases(string command)
    {
        var output = await GameProcess.RunAsync($"""
            time advance 60
            {command}
            score
            quit
            """);

        Assert.Contains("Commander Grisedale", output);
        Assert.Contains("Total score: 3/100", output);
        Assert.DoesNotContain("The telephone stops ringing.", output);
    }

    [Fact]
    public async Task UnansweredCallStopsAfterTenRingingTurnsExactlyOnce()
    {
        var commands = "time advance 60\n" +
                       string.Join('\n', Enumerable.Repeat("look", 10)) +
                       "\nuse phone\nquit\n";
        var output = await GameProcess.RunAsync(commands);

        Assert.Equal(10, CountOccurrences(output, "The telephone is ringing in the living room."));
        Assert.Equal(1, CountOccurrences(output, "The telephone stops ringing."));
        Assert.Contains("\n\nThe telephone is ringing in the living room.", output.Replace("\r\n", "\n"));
        Assert.Contains("The telephone is silent.", output);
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
