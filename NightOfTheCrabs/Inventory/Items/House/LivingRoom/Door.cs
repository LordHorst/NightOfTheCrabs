namespace NightOfTheCrabs.Inventory.Items.House.LivingRoom;

public class Door() : Item(
    "Door",
    "The front door leading west toward Llanbedr.",
    canBePickedUp: false,
    cantPickupMessage: "The door is firmly attached to its frame.")
{
    public override string Use()
    {
        return World.World.PromptForLlanbedrTravel();
    }

    public override string GetLocationDescription(World.World.LocationType locationType)
    {
        return "A door leading west";
    }
}
