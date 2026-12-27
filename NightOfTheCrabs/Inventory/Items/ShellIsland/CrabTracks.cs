using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class CrabTracks : Item
{
    public CrabTracks()
        : base("Crab Tracks", "The tracks of last night's landing, pressed deep into the sand: paired lines of claw-points, some as wide as dinner plates.",
            alternateNames: ["tracks", "prints", "footprints"],
            cantPickupMessage: "The tracks are hollows pressed into damp sand, already softening at the edges.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        AwardChapterPoints("examine-crab-tracks", 4);
        GetCharacterKnowledge().Discover(KnowledgeType.ExaminedCrabTracks);
        return "You walk the line of the tracks with your notebook open. They come ashore in their hundreds, scatter across the sand — and every single trail that leaves the surf goes back into it. Whatever these things are, the sea is their address. By day, at least, they are down there, under the grey water, in whatever hollow holds them until dark.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Waterline
            ? "Deep claw-tracks cross the sand, every one of them leading back into the sea"
            : "Tracks in the sand";
    }
}
