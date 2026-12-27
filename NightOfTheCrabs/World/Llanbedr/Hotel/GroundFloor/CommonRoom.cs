using NightOfTheCrabs.Inventory.Items.Llanbedr.Hotel.CommonRoom.Bookshelf;

namespace NightOfTheCrabs.World.Llanbedr.Hotel.GroundFloor;

public class CommonRoom() : Location("Common Room",
    @"The common room glows with the kind of warmth you don’t find in chain hotels. A coal fire snaps in the grate, casting amber light across the worn tartan sofa
and two armchairs that have moulded to the shape of countless guests over the years. A side table holds a neat stack of newspapers, some weeks old but folded as crisply
as the day they were printed.

Above the mantel, a stuffed pike glowers down like a relic of some long-forgotten angler’s triumph, but there’s humour in its presence rather than menace — a reminder
that life here is stubbornly, defiantly simple. The faint smell of polish and pipe tobacco lingers in the air, comforting as an old cardigan.

A small bar occupies one corner, stocked not with sophistication, but with sincerity. The beer may be cold, but the welcome never is.

On anothre wall is a large bookshelf. Filled with various books and magazines to keep the guests occupied during stints of bad weather.",
    worldLocationType: World.WorldLocationType.Llanbedr, World.LocationType.HotelDiningRoom)
{
    protected override void InitializeItems()
    {
        AddItem(new Bookshelf());
        AddItem(new CrabBook());
    }
}