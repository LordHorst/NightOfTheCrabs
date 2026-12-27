using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class Telephone : Item
{
    public Telephone()
        : base("Telephone", "A black telephone on the interrogation-room table.",
            alternateNames: ["phone"],
            cantPickupMessage: "The telephone is bolted to the table.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        if (GetCurrentLocation()?.LocationType != LocationType.InterrogationRoom)
            return "There is no line here.";

        AwardChapterPoints("call-grisedale-from-interrogation", 3);
        return Story.InterrogationAndRelease();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.InterrogationRoom
            ? "A black telephone sits on the metal table"
            : "A telephone";
    }
}
