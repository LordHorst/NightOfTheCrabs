using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class NightSea : Item
{
    public NightSea()
        : base("Sea", "The sea at nightfall: flat, dark, and breathing against the sand.",
            alternateNames: ["the sea", "water", "ocean", "waves"],
            cantPickupMessage: "You would need a very large bucket.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return IsChapterTwoComplete
            ? "Chapter Two has ended."
            : "The sea is darkening beneath the evening sky. The waves are quiet, but the shore does not feel empty.";
    }

    public override string Use()
    {
        WalkAlongBeach();
        return string.Empty;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Waterline
            ? "The dark sea breathes against the sand"
            : "The sea";
    }
}
