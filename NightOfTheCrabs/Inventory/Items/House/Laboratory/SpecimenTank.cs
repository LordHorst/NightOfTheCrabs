using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Laboratory;

public class SpecimenTank : Item
{
    public SpecimenTank()
        : base("Specimen Tank", "A glass tank of seawater holding your specimens of sea plants, half-drained for drying.",
            cantPickupMessage: "The tank holds several gallons of seawater. You would need stronger arms, and a very good reason.",
            alternateNames: ["tank", "tanks", "glass tank"])
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        if (GetCurrentLocation()?.LocationType == LocationType.Laboratory)
            AwardChapterPoints("examine-specimen-tank", 1);

        return Description;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Laboratory
            ? "Glass tanks of specimens line the wall"
            : "A specimen tank";
    }
}
