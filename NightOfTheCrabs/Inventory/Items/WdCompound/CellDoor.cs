using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class CellDoor : Item
{
    public CellDoor()
        : base("Cell Door", "A heavy steel door without a handle on this side.",
            alternateNames: ["door", "steel door"],
            cantPickupMessage: "The door is part of the building, and the building is not going anywhere.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        if (GetCurrentLocation()?.LocationType != LocationType.DetentionCell)
            return "The door is shut and locked from the outside, and the hinges are too well oiled to give you any hope. You are not leaving through it.";

        BeginInterrogation();
        return string.Empty;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.DetentionCell
            ? "A heavy steel door seals the cell"
            : "A door";
    }
}
