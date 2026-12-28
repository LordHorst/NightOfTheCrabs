using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class ClawMarks : Item
{
    public ClawMarks()
        : base("Claw Marks", "Strange impressions in the damp sand, pointed like pincers and far larger than any print you have ever seen.",
            alternateNames: ["claw mark", "prints", "marks", "claw prints"],
            cantPickupMessage: "The prints are hollows pressed into wet sand. There is nothing here to pick up and carry.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        GetCharacterKnowledge().Discover(KnowledgeType.HasSeenCrabs);
        GetCharacterKnowledge().Discover(KnowledgeType.SuspectedAircraftConnection);
        AwardChapterPoints("examine-claw-marks", 3);
        return "The nearest print is unmistakably a claw, of the kind you have sketched a hundred times in your notebooks, scaled up past all reason. You pace it out: the largest marks are the better part of three feet across. A crab the size of these prints would be a monster out of a bad dream, and yet the shape is not distorted, not deformed. Just big. The tide is already creeping back to erase them. The whining unmanned aircraft you saw over the beach comes back to mind. Could the military aircraft have anything to do with these impossible marks?";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Tideline
            ? "Huge claw-like prints trail along the wet sand"
            : "Marks in the sand";
    }
}
