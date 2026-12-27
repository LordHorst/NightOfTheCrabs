using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class UnderwaterCave() : Location("Underwater Cave",
    @"
The cave mouth opens at the base of the low cliff: a black doorway in the rock, wide enough for a bus and breathing cold water out at you like a held sigh. Your lamp beam slides over pale stone and ribbon weed, and the sound of the sea falls away behind you into a vast, echoing stillness.
This is where they sleep. Every instinct you own is telling you so, and every instinct you own is begging you to leave.",
    WorldLocationType.ShellIsland,
    LocationType.UnderwaterCave)
{
    protected override void InitializeItems()
    {
    }
}
