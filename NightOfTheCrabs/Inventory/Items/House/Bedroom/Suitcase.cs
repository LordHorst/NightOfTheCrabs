using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Bedroom;

public class Suitcase : Item
{
    public Suitcase()
        : base("Suitcase", "Your battered suitcase, open and waiting to be packed.",
            alternateNames: ["case"])
    {
        CanBePickedUp = false;
        CanBeUsed = true;
    }

    public override string GetCantPickUpReason()
    {
        if (GetCharacterKnowledge().HasDiscovered(KnowledgeType.PackedSuitcase))
            return "The packed suitcase is ready by the door.";

        return "You take the suitcase and begin packing. " + Pack();
    }

    public override string Use() => Pack();

    public string Pack()
    {
        if (GetCharacterKnowledge().HasDiscovered(KnowledgeType.PackedSuitcase))
            return "The suitcase is already packed and ready by the door.";

        MovePackedSuitcaseToLivingRoom(this);
        GetCharacterKnowledge().Discover(KnowledgeType.PackedSuitcase);
        AwardChapterPoints("pack-suitcase", 2);
        Description = "Your suitcase is packed and ready by the door.";
        return "You pack the suitcase with clothes, notebooks, and the things you will need for the journey. It is ready by the door.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        if (locationType == LocationType.HouseBedroom)
            return "Your open suitcase lies beside the bed";

        return locationType == LocationType.House
            ? "Your packed suitcase is ready by the door"
            : "A suitcase";
    }
}
