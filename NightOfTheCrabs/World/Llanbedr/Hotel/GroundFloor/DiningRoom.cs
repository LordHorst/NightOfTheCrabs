namespace NightOfTheCrabs.World.Llanbedr.Hotel.GroundFloor;

public class DiningRoom() : Location("Dining Room",
    @"The dining room is plain, but honest. Tables are set with care, white cloths washed to within an inch of their lives, and the cutlery gleams in the lamplight. The scent of lamb stew drifts from the kitchen—humble fare, perhaps, but comforting after a long, cold day on the coast. A chalkboard near the door reads:

    ""Lamb Hotpot – Served with Vegetables""
In smaller writing beneath:
    ""And yes, there’s pudding.""

The wallpaper, patterned with little sprigs of flowers, has faded in places, but there’s a vase of fresh daffodils in the centre of the room—a small effort that says
everything about the care taken here.

This isn’t luxury. It’s better. It’s genuine.",
    worldLocationType: World.WorldLocationType.Llanbedr, World.LocationType.HotelDiningRoom)
{
    protected override void InitializeItems()
    {
        
    }
}