using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class IronBunk : Item
{
    public IronBunk()
        : base("Iron Bunk", "An iron bunk with a thin grey blanket, bolted to the wall.",
            alternateNames: ["bunk", "bed"],
            cantPickupMessage: "The bunk is bolted to the wall, and whoever bolted it there meant it.")
    {
        CanBePickedUp = false;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.DetentionCell
            ? "An iron bunk is bolted to the wall"
            : "A bunk";
    }
}
