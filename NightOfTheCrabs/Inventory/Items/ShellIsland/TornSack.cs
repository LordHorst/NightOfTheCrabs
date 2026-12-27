using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class TornSack : Item
{
    public TornSack()
        : base("Torn Sack", "Bartholomew's sack, split from end to end and half buried in the sand.",
            alternateNames: ["sack", "bag"],
            cantPickupMessage: "The torn canvas is heavy with wet sand, and carrying it off feels like grave-robbing.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        AwardChapterPoints("examine-torn-sack", 4);
        GetCharacterKnowledge().Discover(KnowledgeType.ExaminedCaveAftermath);
        return "The canvas is torn in long parallel cuts, the work of something with far too many blades. A wide drag-trail of dark marks runs from the cave mouth straight down to the tideline, and nothing comes back up it. The embers in the little stove are cold. Bartholomew is not coming back to warm them.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Cave
            ? "Bartholomew's split sack lies half buried by the cave mouth"
            : "A torn sack";
    }
}
