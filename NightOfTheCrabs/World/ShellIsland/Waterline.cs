using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Waterline() : Location("Waterline",
    @"
The tide has turned, and the beach in front of you is emptying of light. The sea lies flat and dark, breathing against the sand with long, slow strokes.
Far out, the surface of the water is moving, though there is no wind to move it. Behind you the dunes have gone black, and the lights of the campsite are small and foolish against the dark.",
    WorldLocationType.ShellIsland,
    LocationType.Waterline)
{
    protected override void InitializeItems()
    {
        AddItem(new NightSea());
    }
}
