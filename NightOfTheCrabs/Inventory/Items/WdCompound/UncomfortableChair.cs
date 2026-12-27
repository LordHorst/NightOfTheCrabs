using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class UncomfortableChair : Item
{
    public UncomfortableChair()
        : base("Interrogation Chair", "A plain wooden chair with a straight back, designed by someone who hates spines.",
            alternateNames: ["chair"],
            cantPickupMessage: "The chair belongs to the War Department, along with everything else in this building.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        return "You shift from one side to the other. The chair disapproves of both.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.InterrogationRoom
            ? "A straight-backed wooden chair waits behind the table"
            : "A chair";
    }
}
