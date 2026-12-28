using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class Bartholomew : Item
{
    public Bartholomew()
        : base("Bartholomew", "An old man with a white beard and a sack over one shoulder, sorting the sea's leftovers by lamplight.",
            alternateNames: ["old man", "bartholomew"],
            cantPickupMessage: "Bartholomew has opinions about being picked up too, and his are delivered with a boathook.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "Bartholomew lives in the little cave above the tideline and makes his living from what the sea throws back: bottles, rope, brass, driftwood. He has been at it longer than anyone can remember, and he speaks to the sea the way other men speak to a stubborn employer.";
    }

    public override string Use()
    {
        AwardChapterPoints("talk-to-bartholomew", 2);
        return "'Sea's been wrong this week,' Bartholomew says, not looking up from his sack. 'Things washing up I never seen before. And the gulls won't go near the water of an evening. Birds know things, Professor.' He taps the side of his nose. 'Whatever your business is down here, don't be on the sand after dark.'";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Cave => "Bartholomew sits by the entrance with his lantern",
            LocationType.Beach => "Bartholomew is walking west along the beach, picking through the flotsam",
            LocationType.Tideline => "Bartholomew is searching the tideline for anything the sea has left behind",
            _ => "An old man"
        };
    }
}
