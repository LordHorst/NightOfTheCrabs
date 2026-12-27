using NightOfTheCrabs.Inventory.Items.House.Garden;
using NightOfTheCrabs.Inventory.Items.Llanbedr;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.Llanbedr;

public class VillageShop() : Location("Village Shop",
    @"
The village shop smells of paraffin, WD, and bacon. Shelves of tinned goods crowd one wall, a rack of postcards and badly printed guidebooks another, and somewhere behind the counter there is always a kettle not far from boiling.
Among the seed packets and fly-papers, agricultural supplies jostle for space: rat poison, sheep dip, and, in its familiar yellow tin, the coast's answer to every weed that ever dared a garden path.",
    WorldLocationType.Llanbedr,
    LocationType.VillageShop)
{
    protected override void InitializeItems()
    {
        AddItem(new WeedkillerCan());
        AddItem(new Shopkeeper());
    }
}
