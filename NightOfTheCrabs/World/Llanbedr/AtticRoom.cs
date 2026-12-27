using NightOfTheCrabs.Inventory.Items.Llanbedr;
using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.Llanbedr;

public class AtticRoom() : Location("Attic Room",
    @"
A low room under the hotel roof, all sloping beams and whitewashed plaster. A narrow bed stands against the wall, a washstand in the corner, and your suitcase lies open at the foot of the bed.
The small dormer window looks out over the estuary; on a clear evening you can pick out the dark line of the dunes on Shell Island. The room is humble, but it has a roof, and for now that is enough.",
    WorldLocationType.Llanbedr,
    LocationType.HotelAttic)
{
    protected override void InitializeItems()
    {
        AddItem(new Suitcase());
        AddItem(new Binoculars());
        AddItem(new WalkingStick());
    }
}
