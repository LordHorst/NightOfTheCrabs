using NightOfTheCrabs.World;
using NightOfTheCrabs.Inventory.Items.WdCompound;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class Binoculars : Item
{
    public Binoculars()
        : base("Binoculars", "Your high-powered field glasses. You have counted more birds, ships, and secrets through these than you can remember.",
            alternateNames: ["field glasses", "glasses"],
            associatedKnowledge: KnowledgeType.HaveBinoculars)
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        var locationType = GetCurrentLocation()?.LocationType;

        switch (locationType)
        {
            case LocationType.Tideline:
                return "You sweep the glasses across the empty sea. Nothing moves, which is somehow worse than if something did.";
            case LocationType.WdFence:
                if (!GetCharacterKnowledge().HasDiscovered(KnowledgeType.SuspectedAircraftConnection))
                    return "I'm not a spy. I'm curious what they're hiding inside that compound, but on second thought, a sentry with a rifle is reason enough to keep walking.";

                if (GetCurrentLocation()?.GetItem("Pilotless Aircraft") is { } aircraft)
                    TypeWriteLine(aircraft.Examine());

                Story.MilitaryArrest();
                AddToInventory(new Handcuffs());
                MovePlayerToDetentionCell();
                return string.Empty;
            default:
                return "You raise the binoculars and scan the horizon. Nothing but sea and sky.";
        }
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.HotelAttic
            ? "Your binoculars lie on top of the suitcase"
            : "A pair of binoculars";
    }
}
