using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class WalkingStick : Item
{
    public WalkingStick()
        : base("Walking Stick", "A long stick of ash, worn smooth by many miles of walking.",
            alternateNames: ["stick", "ash stick"])
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        AwardChapterPoints("use-walking-stick", 1);
        return "You lean on the ash stick and look out over the water. It has been a good companion on a long walk, and it makes a reassuringly solid point when you jab the air for emphasis.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.HotelAttic
            ? "Your walking stick leans in the corner"
            : "A walking stick";
    }
}
