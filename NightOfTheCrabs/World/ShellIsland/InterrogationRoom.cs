using NightOfTheCrabs.Inventory.Items.WdCompound;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class InterrogationRoom() : Location("Interrogation Room",
    @"
A bare room lit by a single bulb in a wire cage. A metal table stands in the middle, and behind it a chair that is plainly not meant for comfort. A high slit of a window, half filled with wire-reinforced glass, lets in a grey suggestion of the evening.
Your wrists are locked in a pair of handcuffs, and somewhere down the corridor a telephone is silent, for now.",
    WorldLocationType.ShellIsland,
    LocationType.InterrogationRoom)
{
    protected override void InitializeItems()
    {
        AddItem(new UncomfortableChair());
        AddItem(new Telephone());
    }
}
