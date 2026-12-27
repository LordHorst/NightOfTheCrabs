using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class CropSprayer : Item
{
    public CropSprayer()
        : base("Crop-Sprayer", "A practical agricultural aircraft, its spray rig loaded with paraquat.",
            alternateNames: ["crop sprayer", "sprayer", "aircraft", "plane"])
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        if (!IsSprayPlanReady)
            return "The aircraft is not ready to fly yet.";

        if (GetCurrentLocation()?.LocationType != LocationType.Quay)
            return "The crop-sprayer is waiting at the quay.";

        EndGame();
        return Story.SprayOperation();
    }

    public override string GetLocationDescription(LocationType locationType) =>
        locationType == LocationType.Quay
            ? "The crop-sprayer waits at the edge of the quay"
            : "A crop-sprayer";
}
