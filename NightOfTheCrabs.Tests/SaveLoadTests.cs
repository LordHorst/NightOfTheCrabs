using Xunit;

namespace NightOfTheCrabs.Tests;

public class SaveLoadTests
{
    [Fact]
    public async Task SaveSlotsCanBeListedOverwrittenAndLoadedAcrossGameRuns()
    {
        var applicationDirectory = Path.GetDirectoryName(typeof(MainGameClass).Assembly.Location) ??
                                   throw new InvalidOperationException("The game assembly has no directory.");
        var savesDirectory = Path.Combine(applicationDirectory, "saves");
        var slotDirectory = Path.Combine(savesDirectory, "0");
        var backupDirectory = Path.Combine(savesDirectory, $"0-test-backup-{Guid.NewGuid():N}");

        if (Directory.Exists(slotDirectory))
            Directory.Move(slotDirectory, backupDirectory);

        try
        {
            var firstRun = await GameProcess.RunAsync("""
                save
                take pipe
                save 0
                save
                drop pipe
                save 0
                no
                load 0
                inventory
                drop pipe
                save 0
                yes
                quit
                """);

            Assert.Contains("Use 'save <0-9>' to save the current game. Existing slots:", firstRun);
            Assert.Contains("Slot 0: <empty>", firstRun);
            Assert.Contains("Slot 0 already contains a save. Overwrite it? (Yes/No)", firstRun);
            Assert.Contains("In your inventory you have:", firstRun);
            Assert.Contains("- Pipe", firstRun);
            Assert.Matches(@"Slot 0: \d{4}-\d{2}-\d{2} \d{2}:\d{2}", firstRun);

            var secondRun = await GameProcess.RunAsync("""
                load 0
                inventory
                quit
                """);

            Assert.Contains("Game loaded from slot 0.", secondRun);
            Assert.Contains("Your inventory is empty.", secondRun);
        }
        finally
        {
            if (Directory.Exists(slotDirectory))
                Directory.Delete(slotDirectory, recursive: true);

            if (Directory.Exists(backupDirectory))
                Directory.Move(backupDirectory, slotDirectory);

            if (Directory.Exists(savesDirectory) && !Directory.EnumerateFileSystemEntries(savesDirectory).Any())
                Directory.Delete(savesDirectory);
        }
    }
}
