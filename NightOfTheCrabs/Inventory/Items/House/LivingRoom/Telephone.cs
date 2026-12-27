using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.LivingRoom;

public class Telephone : Item
{
    public Telephone()
        : base("Telephone", "The black bakelite telephone on the table by the window.",
            alternateNames: ["phone"],
            cantPickupMessage: "The telephone is tied to the wall, and to an era in which that was simply how telephones worked.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        GetCharacterKnowledge().Discover(KnowledgeType.KnowsBradley);
        if (GetCurrentLocation()?.LocationType == LocationType.House)
            AwardChapterPoints("bradley-phone-call", 3);

        return "You call your old friend Sir Ronald Bradley. He listens as you explain Ian and Julie's disappearance, then warns you that the War Department has a heavy presence on the coast. 'If they take an interest in you, Cliff, use my name. It may open a door or two.'";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.House
            ? "A black telephone stands on the table by the window"
            : "A telephone";
    }
}
