using NightOfTheCrabs.Inventory.Items.Llanbedr;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.Llanbedr;

public class PoliceStation() : Location("Police Station",
    @"
The police station is a single stone room smelling of polish and pipe smoke. A wooden counter separates visitors from a cluttered desk stacked with folders and an ageing telephone.
A noticeboard beside the door carries the usual collection of local announcements, and one notice that was not there last summer. Sergeant Hughes is not a man who seems pleased to see you, but then he does not seem pleased to see anyone.",
    WorldLocationType.Llanbedr,
    LocationType.PoliceStation)
{
    protected override void InitializeItems()
    {
        AddItem(new MissingPoster());
    }
}
