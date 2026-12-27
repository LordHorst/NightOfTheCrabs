using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class Tea : Item
{
    public Tea()
        : base("Tea", "A cup of tea, strong and hot. Mrs Jones's remedy for everything.")
    {
        CanBeUsed = true;
        CanBeDrunk = true;
        RemoveAfterUse = true;
        SetDisallowedLocations(LocationType.Underwater);
    }

    public override string Use()
    {
        return Drink();
    }

    public override string Drink()
    {
        var locationType = GetCurrentLocation()?.LocationType;

        if (locationType == LocationType.Underwater)
            return "The tea would be ruinously diluted.";

        if (RemoveFromInventory())
            return "You drink the tea. It is scorching, milky, and exactly what you needed. Mrs Jones will refill the cup without being asked.";

        return "The cup is already empty.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.HotelLounge
            ? "A steaming cup of tea waits on the table"
            : "A cup of tea";
    }
}
