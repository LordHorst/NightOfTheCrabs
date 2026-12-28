using NightOfTheCrabs.World;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class PilotlessAircraft : Item
{
    public PilotlessAircraft()
        : base("Pilotless Aircraft", "A small remote-controlled aircraft standing on the runway inside the compound.",
            alternateNames: ["aircraft", "drone", "plane"],
            cantPickupMessage: "It is a War Department aircraft inside a guarded compound. Even your curiosity has limits. Barely.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        if (!GetCharacterKnowledge().HasDiscovered(KnowledgeType.SuspectedAircraftConnection))
            return "The aircraft are too far away to make out any detail. You have no reason to study a restricted military compound.";

        if (!GetInventory().HasItem("binoculars"))
            return "Two small aircraft stand on the runway beyond the wire, too far away to make out any detail. You would need your glasses for a proper look.";

        AwardChapterPoints("inspect-pilotless-aircraft", 2);
        const string inspection = "Through the glasses the nearest aircraft resolves into detail: a jet in miniature, its skin shimmering in the heat. You study the undercarriage, and your hopes sink. Two wheels, utterly conventional. It could no more land on soft sand than a wardrobe could. Whatever walked out of the sea, it was not one of these.";
        if (GetCurrentLocation()?.LocationType == LocationType.WdFence)
        {
            TypeWriteLine(inspection);
            ArrestAtMilitaryCompound();
            return string.Empty;
        }

        return inspection;
    }

    public override string Use()
    {
        return Examine();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.WdFence
            ? "Two pilotless aircraft stand on the runway inside the wire"
            : "An aircraft";
    }
}
