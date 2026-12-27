using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class Driftwood : Item
{
    public Driftwood()
        : base("Driftwood", "A piece of bleached driftwood, polished pale by the sea.")
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        AwardChapterPoints("use-driftwood", 1);
        return "You turn the driftwood over in your hands, admire the grain, and put it down again. It is driftwood. It has already had a more interesting life than most.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Beach
            ? "A piece of driftwood lies above the waterline"
            : "A piece of driftwood";
    }
}
