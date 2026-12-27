using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.Llanbedr;

public class Quay() : Location("Village Quay",
    "A low stone quay borders the dark water. Fishing boats knock softly against their ropes, and there is room enough here for a small aircraft to be prepared for a run along the coast.",
    WorldLocationType.Llanbedr,
    LocationType.Quay)
{
    protected override void InitializeItems()
    {
    }
}
