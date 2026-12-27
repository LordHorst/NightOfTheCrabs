using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Dunes() : Location("Sand Dunes",
    @"
Low hills of marram grass roll between the campsite and the sea, humming with bees in the sunshine. Tents dot the hollows, and the distant sound of the surf carries over the ridge.
To the north, across the flat ground, you can make out the military compound: grey huts, a low control tower, and runways hemmed in by wire. A signpost stands where the path forks.",
    WorldLocationType.ShellIsland,
    LocationType.Dunes)
{
    protected override void InitializeItems()
    {
        AddItem(new Signpost());
    }
}
