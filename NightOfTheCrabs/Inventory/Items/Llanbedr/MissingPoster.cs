using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class MissingPoster : Item
{
    public MissingPoster()
        : base("Missing Poster", "A police notice pinned to the board beside the door.",
            alternateNames: ["notice", "poster", "missing notice"],
            canBeRead: true,
            cantPickupMessage: "The notice is pinned to the board for a reason. Leave it where the village can read it.")
    {
        CanBePickedUp = false;
    }

    public override string Read()
    {
        AwardChapterPoints("read-missing-poster", 2);
        return "MISSING - IAN WRIGHT, 22, and JULIE COLES, 21, last seen on the south end of Shell Island. The police ask anyone with information to come forward. Below the text is a blurred photograph of a smiling young couple. You stare at it for a long moment.";
    }

    public override string Examine()
    {
        return Read();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.PoliceStation
            ? "A missing-persons notice is pinned to the board"
            : "A notice";
    }
}
