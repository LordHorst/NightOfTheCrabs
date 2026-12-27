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
        if (IsChapterTwoComplete)
            return "Chapter Two has ended.";

        var ending = Story.CrabLanding();
        CompleteChapterTwo();
        return ending;
    }

    public override string Use()
    {
        return Examine();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Waterline
            ? "The dark sea breathes against the sand"
            : "The sea";
    }
}
