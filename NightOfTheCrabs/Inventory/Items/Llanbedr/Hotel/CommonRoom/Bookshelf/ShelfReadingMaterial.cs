using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr.Hotel.CommonRoom.Bookshelf;

public class ShelfReadingMaterial(string name, string readingText, string[]? alternateNames = null)
    : Item(name, $"A well-thumbed copy of {name}.", alternateNames, canBePickedUp: false, canBeRead: true)
{
    public override string Read() => readingText;

    public override string GetCantPickUpReason() => Read();

    public override string GetLocationDescription(LocationType locationType) => $"On the bookshelf: {Name}";
}
