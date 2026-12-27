using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Tideline() : Location("Tideline",
    @"
You stand where the sea has only just withdrawn. The sand here is dark, damp, and ribbed with shallow ridges, and each fresh wave slides up to lick at your boots. Oystercatchers pick anxiously along the edge of the water, and every so often the gulls above you wheel and set up a fresh chorus of complaint.
And then you see them: impressions pressed into the wet sand, pointed like pincers, some longer than your forearm. They trail along the water's edge in a loose line, as if something enormous walked out of the sea, considered the matter, and walked back in.
No bird made these. No machine you know of made these.",
    WorldLocationType.ShellIsland,
    LocationType.Tideline)
{
    protected override void InitializeItems()
    {
        AddItem(new ClawMarks());
    }
}
