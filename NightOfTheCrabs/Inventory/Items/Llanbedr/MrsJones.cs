using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class MrsJones : Item
{
    public MrsJones()
        : base("Mrs Jones", "The hotel manager, brisk and capable, with a warm word for every guest.",
            alternateNames: ["mrs. jones", "mum"],
            cantPickupMessage: "Mrs Jones has far too much to do to be carried anywhere.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use() =>
        "You ask Mrs Jones about Bartholomew. 'Old Bart? He lives in the little cave by the tideline. Most days he wanders along the beach, picking up whatever the sea leaves behind. He's been here longer than I have, and that's saying something.'";

    public override string GetLocationDescription(LocationType locationType) =>
        locationType == LocationType.HotelOffice
            ? "Mrs Jones is in her office, checking the hotel ledger"
            : "Mrs Jones is here, seeing to the hotel and its guests";
}
