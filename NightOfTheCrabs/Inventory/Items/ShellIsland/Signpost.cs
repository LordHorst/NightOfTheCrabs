using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class Signpost : Item
{
    public Signpost()
        : base("Signpost", "A weathered wooden signpost at the fork of the path.",
            alternateNames: ["sign", "post"],
            cantPickupMessage: "The signpost is set firmly in the ground, as signposts tend to be.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        AwardChapterPoints("examine-signpost", 1);
        return "The post leans at a practised angle. 'Shell Island - South End' points left, 'North End' points right, and a smaller board below reads 'Bathing Beach'. Someone has scratched a crude crab into the wood, probably years ago, probably as a joke.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Dunes
            ? "A weathered signpost stands at the fork of the path"
            : "A signpost";
    }
}
