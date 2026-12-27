using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Military;

public class DivingKit : Item
{
    public DivingKit()
        : base("Diving Kit", "Aqualung, demand valve, weighted belt, and a diving suit that smells of other men's courage. Army stores issue, hardly used.",
            alternateNames: ["aqualung", "diving suit", "kit", "scuba"])
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        if (IsChapterFourStarted)
            AwardChapterPoints("check-diving-kit", 1);

        if (GetCurrentLocation()?.LocationType is LocationType.Underwater or LocationType.UnderwaterCave)
            return "The kit is already doing its work: air on demand, one cold breath at a time.";

        return "You strap on the aqualung and weights, then check the straps, the valve, and the reserve lever twice. The sea forgives nothing and forgets less.";
    }

    public override string GetLocationDescription(LocationType locationType) =>
        locationType == LocationType.HotelAttic
            ? "The diving kit hangs from the wardrobe door like a second skin"
            : "A diving kit";
}
