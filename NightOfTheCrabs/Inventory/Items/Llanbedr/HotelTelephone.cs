using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class HotelTelephone : Item
{
    public HotelTelephone()
        : base("Telephone", "Mrs Jones's telephone on the hall table, a candlestick model with a Bakelite earpiece.",
            alternateNames: ["phone", "hall telephone"],
            cantPickupMessage: "The telephone belongs to Mrs Jones, and so does the bill.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        if (GetCharacterKnowledge().HasDiscovered(KnowledgeType.CalledGrisedale))
            return "You have already made your call. Now the waiting does its slow work, and the sea does whatever it is doing out there.";

        if (!GetCharacterKnowledge().HasDiscovered(KnowledgeType.HasGrisedaleContact))
            return "You do not have Commander Grisedale's number. You need to have spoken with him first.";

        return Story.GrisedalePhoneCall();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.HotelLounge
            ? "A candlestick telephone stands on the hall table"
            : "A telephone";
    }
}
