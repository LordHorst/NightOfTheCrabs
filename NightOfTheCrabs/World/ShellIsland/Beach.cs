using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Beach() : Location("South End Beach",
    @"
The beach at the South End is a broad crescent of firm golden sand, and with the tide fully out it seems to run on forever. Children build sandcastles near the dunes, and gulls scream over the waterline.
Out beyond the low ridge of a sandbank the sea lies flat and glittering, calm enough to look harmless. It is a beautiful afternoon, and you cannot shake the feeling of being watched by something that is not there.",
    WorldLocationType.ShellIsland,
    LocationType.Beach)
{
    protected override void InitializeItems()
    {
        AddItem(new Driftwood());
    }
}
