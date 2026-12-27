using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class FlotsamPile : Item
{
    public FlotsamPile()
        : base("Flotsam", "A great pile of flotsam sorted into bundles: bottles by their colour, rope by its thickness, driftwood by its length.",
            alternateNames: ["flotsam pile", "jetsam", "bundles"],
            cantPickupMessage: "The pile is Bartholomew's livelihood. Carrying off an old man's property is beneath you.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        if (IsChapterThreeStarted)
            AwardChapterPoints("examine-morning-flotsam", 3);
        else
            AwardChapterPoints("examine-flotsam", 1);

        return "Sorted with a care that would not shame a museum. Among the bottles and rope you notice a child's shoe, a ship's lantern with the glass cracked, and a wooden crate stamped with a foreign port name and a date from before the war.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Cave
            ? "A neatly sorted pile of flotsam fills the back of the cave"
            : "A pile of flotsam";
    }
}
