using NightOfTheCrabs.Inventory.Items.WdCompound;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class WdFence() : Location("Compound Fence",
    @"
The ground here rises slightly, and the grass grows thick and waist-high: excellent cover, right up to the wire.
Beyond the perimeter fence two small aircraft sit motionless on the runway, small enough to be gliders, shaped like jets. A sentry in RAF uniform patrols the fence with a rifle slung across his back, his boots grinding slowly on the gravel path.
From the beach behind you, faintly, comes the sound of a holiday in progress.",
    WorldLocationType.ShellIsland,
    LocationType.WdFence)
{
    protected override void InitializeItems()
    {
        AddItem(new BarbedWireFence());
        AddItem(new PilotlessAircraft());
    }
}
