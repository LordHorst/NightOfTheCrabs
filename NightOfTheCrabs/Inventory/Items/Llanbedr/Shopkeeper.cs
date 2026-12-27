using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class Shopkeeper : Item
{
    public Shopkeeper()
        : base("Shopkeeper", "A broad, cheerful woman with flour on her apron and opinions on everything.",
            alternateNames: ["shop keeper", "clerk"],
            cantPickupMessage: "The shopkeeper has a rolling pin, and the will to use it.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        GetCharacterKnowledge().Discover(KnowledgeType.KnowsParaquat);
        AwardChapterPoints("discover-paraquat", 2);
        return "She has run this shop since before the war and missed nothing that has happened on this coast since. Ask her the right questions and she will talk all afternoon; the trick is finding the right ones.";
    }

    public override string Use()
    {
        GetCharacterKnowledge().Discover(KnowledgeType.KnowsParaquat);
        AwardChapterPoints("discover-paraquat", 2);
        return "'Weedkiller?' She pulls a yellow tin off the agricultural shelf without looking. 'Unkraut-Ex. Kills everything it touches, that stuff. My sister's husband got it on his hands once and was poorly for a week - it goes straight through you, see, no need to drink it at all. There's folk that say the Ministry's been buying up every can in Merioneth this week. Now. What else can I get you?'";
    }

    public override string GetLocationDescription(LocationType locationType) =>
        locationType == LocationType.VillageShop
            ? "The shopkeeper watches you from behind the counter"
            : "A shopkeeper";
}
