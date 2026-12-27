using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class CaveMorning() : Location("Beach Cave",
    @"
The little cave in the low cliff is as it was, and entirely different. The blankets in the corner are thrown back, the kettle sits cold on its spirit stove, and the great sorted piles of flotsam stand waiting for a hand that will not come back to them.
By the entrance, half buried in sand blown in from the beach, lies Bartholomew's sack, split from end to end. A wide drag-trail of dark marks runs from the cave mouth straight down to the tideline.",
    WorldLocationType.ShellIsland,
    LocationType.Cave)
{
    protected override void InitializeItems()
    {
        AddItem(new TornSack());
        AddItem(new FlotsamPile());
    }
}
