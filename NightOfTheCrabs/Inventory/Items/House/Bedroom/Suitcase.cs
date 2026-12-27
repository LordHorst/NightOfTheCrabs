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
        return "You take the suitcase and begin packing. " + Pack();
    }

    public override string Use() => Pack();

    public string Pack()
    {
        if (GetCharacterKnowledge().HasDiscovered(KnowledgeType.PackedSuitcase))
            return "The suitcase is already packed and ready by the door.";

        GetCharacterKnowledge().Discover(KnowledgeType.PackedSuitcase);
        AwardChapterPoints("pack-suitcase", 2);
        return "You pack the suitcase with clothes, notebooks, and the things you will need for the journey. It is ready by the door.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.HouseBedroom
            ? "Your open suitcase lies beside the bed"
            : "A suitcase";
    }
}
