using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class Teapot : Item
{
    public Teapot()
        : base("Teapot", "A large brown teapot, well used and well loved.",
            cantPickupMessage: "Stealing Mrs Jones's teapot would be poor thanks for her hospitality.")
    {
        CanBePickedUp = false;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.HotelLounge
            ? "A brown teapot sits on the hearth"
            : "A teapot";
    }
}
