using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class BarbedWireFence : Item
{
    public BarbedWireFence()
        : base("Barbed Wire", "Coil after coil of barbed wire strung between tall posts, sealing off the military compound.",
            alternateNames: ["barbed wire fence", "fence", "wire"],
            cantPickupMessage: "It is a fence. It belongs to the War Department. You would be wise to leave it exactly where it is.")
    {
        CanBePickedUp = false;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.WdFence
            ? "The compound's barbed-wire fence cuts across the grass"
            : "A fence";
    }
}
