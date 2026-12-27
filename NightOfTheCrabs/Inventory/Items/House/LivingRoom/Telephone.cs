using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.LivingRoom;

public class Telephone : Item
{
    public Telephone()
        : base("Telephone", "The black bakelite telephone on the table by the window.",
            alternateNames: ["phone"],
            cantPickupMessage: "The telephone is tied to the wall, and to an era in which that was simply how telephones worked.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        return Answer();
    }

    public string Answer() => AnswerGrisedaleIncomingCall();

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType == LocationType.House
            ? "A black telephone stands on the table by the window"
            : "A telephone";
    }
}
