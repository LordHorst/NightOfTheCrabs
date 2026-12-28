using System.Diagnostics;
using NightOfTheCrabs;
using Xunit;

namespace NightOfTheCrabs.Tests;

internal static class GameProcess
{
    internal static async Task<string> RunAsync(string commands)
    {
        var startInfo = new ProcessStartInfo("dotnet")
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        startInfo.ArgumentList.Add(typeof(MainGameClass).Assembly.Location);
        startInfo.ArgumentList.Add("--console");

        using var process = Process.Start(startInfo) ??
                           throw new InvalidOperationException("Could not start the game process.");
        var standardOutput = process.StandardOutput.ReadToEndAsync();
        var standardError = process.StandardError.ReadToEndAsync();

        await process.StandardInput.WriteLineAsync();
        await process.StandardInput.WriteLineAsync(commands);
        process.StandardInput.Close();

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }

        var output = await standardOutput;
        var error = await standardError;
        Assert.True(process.ExitCode == 0, $"Game exited with code {process.ExitCode}.{Environment.NewLine}{error}{output}");

        return output;
    }
}
