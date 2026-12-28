using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class PatBenson : Item
{
    public PatBenson()
        : base("Pat Benson", "A woman in her early thirties sitting alone in the lounge with a paperback she is not reading.",
            alternateNames: ["pat", "benson", "woman"],
            cantPickupMessage: "Pat has opinions about being picked up, and none of them are quiet.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "Pat Benson arrived at Mrs Jones's this morning: freshly divorced, she says, and hiding from well-meaning relatives until the dust settles. Sharp-eyed, quick to smile, and plainly glad of someone new to talk to. She reminds you that grief is not the only thing that can make a person leave London in a hurry.";
    }

    public override string Use()
    {
        if (GetCurrentLocation()?.LocationType != LocationType.HotelLounge)
            return "Pat isn't here.";

        if (GetCharacterKnowledge().HasDiscovered(KnowledgeType.SawCrabLanding))
            return Story.TalkToPatAfterAttack();

        AwardChapterPoints("talk-to-pat", 2);
        return "You tell her as much of it as you can put into words: the letter, the empty car, the sea that gives nothing back. She listens without once looking at her book. 'Then let's take a walk along the beach, Professor,' she says, marking her page with a receipt. 'Before it gets dark. I've had enough of ceilings this year.'";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return "Pat is here";
    }
}
