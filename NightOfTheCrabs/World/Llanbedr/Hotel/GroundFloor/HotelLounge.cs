using NightOfTheCrabs.Inventory.Items.Llanbedr;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.Llanbedr.Hotel.GroundFloor;

public class HotelLounge() : Location("Hotel Lounge",
    @"
The lounge is a small parlour that smells of tea, coal, and furniture polish. A table by the window is laid for one, and the kettle has only just gone quiet in the kitchen.
Mrs Jones keeps this room for her regulars, and every armchair in it has moulded itself to a familiar shape over the years. The window looks onto the village street, quiet in the evening light.",
    WorldLocationType.Llanbedr,
    LocationType.HotelLounge)
{
    protected override void InitializeItems()
    {
        AddItem(new Tea());
        AddItem(new Teapot());
    }
}
