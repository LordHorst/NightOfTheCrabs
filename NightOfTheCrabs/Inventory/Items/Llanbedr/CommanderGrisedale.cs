using NightOfTheCrabs.World;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class CommanderGrisedale : Item
{
    public CommanderGrisedale()
        : base("Commander Grisedale", "A spare, grey man with the look of someone who has not slept in the same bed twice this month.",
            alternateNames: ["grisedale", "commander", "grizzly"],
            cantPickupMessage: "Grisedale is a Commander of the Royal Navy, not a piece of luggage.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine() =>
        "He arrived a few days ago full of committee doubts, and has since spent one long afternoon watching the Royal Navy fail to dent a crab. Whatever doubts are left, he is keeping them to himself.";

    public override string Use()
    {
        if (GetCharacterKnowledge().HasDiscovered(KnowledgeType.LiedToMilitary) &&
            !GetCharacterKnowledge().HasDiscovered(KnowledgeType.GrisedaleHeardAboutLie))
        {
            TypeWriteLine("'I heard you changed your story under questioning,' Grisedale says. 'Next time, Davenport, try the truth first.'");
            GetCharacterKnowledge().Discover(KnowledgeType.GrisedaleHeardAboutLie);
        }

        if (!IsBombPlanted)
            return "Grisedale is coordinating the evacuation. He has no plan for the crabs yet.";

        if (HasParaquatPlan)
        {
            var plan = Story.GrisingdaleParaquatPlan();
            PrepareSprayRun();
            return plan;
        }

        MarkCoastOverrunPending();
        return Story.GrisingdaleDespair();
    }

    public override string GetLocationDescription(LocationType locationType) =>
        locationType == LocationType.HotelLounge
            ? "Commander Grisedale sits by the window with a cold cup of coffee"
            : "Commander Grisedale";
}
