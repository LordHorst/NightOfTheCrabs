using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Laboratory;

public class Camera : Item
{
    public Camera()
        : base("Camera", "Your field camera. Heavy, reliable, and loaded with film.",
            alternateNames: ["field camera"])
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        var locationType = GetCurrentLocation()?.LocationType;

        return locationType switch
        {
            LocationType.Tideline =>
                PhotographTracks(),
            LocationType.WdFence =>
                "Photographing a secret military installation is an excellent way to be arrested. You would know.",
            _ => "Now is not the moment for photography."
        };
    }

    private static string PhotographTracks()
    {
        AwardChapterPoints("photograph-claw-marks", 3);
        return "You kneel and photograph the strange prints from several angles, your ruler alongside for scale. Whatever happens next, the evidence is now on film.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.Laboratory
            ? "Your field camera lies on the workbench"
            : "A camera";
    }
}
