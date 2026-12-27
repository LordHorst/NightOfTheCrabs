using NightOfTheCrabs.World;
using NightOfTheCrabs.Inventory.Items.WdCompound;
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
