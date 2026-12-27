using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Laboratory;

public class Microscope : Item
{
    public Microscope()
        : base("Microscope", "Your brass microscope, old but meticulously maintained.",
            cantPickupMessage: "You are not going to carry a brass microscope across Wales.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        if (GetCurrentLocation()?.LocationType == LocationType.Laboratory)
            AwardChapterPoints("use-microscope", 2);

        return "You peer into the eyepiece out of habit, find the slide tray empty, and step back with a faint sense of guilt.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Laboratory
            ? "A brass microscope stands at the end of the workbench"
            : "A microscope";
    }
}
