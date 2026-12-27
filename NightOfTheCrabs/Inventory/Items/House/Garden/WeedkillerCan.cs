using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Garden;

public class WeedkillerCan : Item
{
    public WeedkillerCan()
        : base("Weedkiller", "A tin of 'Paraquat' weedkiller, its yellow paint chipped and its label half peeled.",
            alternateNames: ["weedkiller can", "paraquat", "tin", "paraquat"],
            cantPickupMessage: "The tin is going nowhere, and neither, at the moment, are you.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        GetCharacterKnowledge().Discover(KnowledgeType.KnowsParaquat);
        AwardChapterPoints("discover-paraquat", 2);
        return "The warnings are still legible: PARAQUAT. EXTREMELY POISONOUS. ABSORBED THROUGH THE SKIN. NO KNOWN ANTIDOTE. You turn the tin over in your hands. It kills everything green down to the root, and is highly poisonous to every living thing. You put the can away, you do not need to kill anything right now, be it weed or other living creatures.";
    }

    public override string Use() =>
        "Spraying the garden is not today's problem. The label, though, is worth reading properly.";

    public override string GetLocationDescription(LocationType locationType) =>
        locationType switch
        {
            LocationType.Garden => "A yellow tin of 'Paraquat' weedkiller stands by the shed",
            LocationType.VillageShop => "Yellow tins of 'Paraquat' line the agricultural shelf",
            _ => "A tin of weedkiller"
        };
}
