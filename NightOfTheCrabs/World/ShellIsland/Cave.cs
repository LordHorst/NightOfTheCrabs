using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Cave() : Location("Beach Cave",
    @"
A shallow cave in the low cliff at the far end of the beach, dry and smelling of woodsmoke, salt, and old rope. Someone keeps a home here: a heap of blankets in a corner, a blackened kettle on a spirit stove, and a great pile of flotsam sorted into neat bundles. Bottles by their colour, rope by its thickness, driftwood by its length.
An old man sits by the entrance, a lantern at his feet and a broken sack across his knees, watching the sea with the patience of a man who has watched it all his life.",
    WorldLocationType.ShellIsland,
    LocationType.Cave)
{
    protected override void InitializeItems()
    {
        AddItem(new Bartholomew());
        AddItem(new FlotsamPile());
    }
}
