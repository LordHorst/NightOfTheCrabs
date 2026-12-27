using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class Suitcase : Item
{
    public Suitcase()
        : base("Suitcase", "Your battered suitcase, packed in haste: shirts, notebooks, and everything you thought you would need.",
            cantPickupMessage: "It would be pointless to haul an empty suitcase around the coast.")
    {
        CanBePickedUp = false;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.HotelAttic
            ? "Your suitcase lies open at the foot of the bed"
            : "A suitcase";
    }
}
