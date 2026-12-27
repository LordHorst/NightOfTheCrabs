using NightOfTheCrabs.Inventory.Items.WdCompound;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class DetentionCell() : Location("Detention Cell",
    @"
Four grey concrete walls, a flat concrete ceiling, a concrete floor. There is no window, and the only light seeps under the heavy steel door.
An iron bunk is bolted to one wall, and the air is cool, stale, and utterly silent. The lock clicked shut behind you with the finality of a full stop.",
    WorldLocationType.ShellIsland,
    LocationType.DetentionCell)
{
    protected override void InitializeItems()
    {
        AddItem(new CellDoor());
        AddItem(new IronBunk());
    }
}
