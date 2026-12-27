using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class Handcuffs : Item
{
    public Handcuffs()
        : base("Handcuffs", "A pair of regulation handcuffs, locked around your wrists.",
            alternateNames: ["cuffs", "manacles"],
            cantPickupMessage: "They are already on your wrists; you cannot very well pick them up.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        return "You give the cuffs an experimental tug. The steel bites and does not yield. You will not be slipping these through sleight of hand.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.InterrogationRoom
            ? "Handcuffs lock your wrists together"
            : "A pair of handcuffs";
    }
}
