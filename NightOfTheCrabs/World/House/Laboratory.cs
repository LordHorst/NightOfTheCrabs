using NightOfTheCrabs.Inventory.Items.House.Laboratory;
using NightOfTheCrabs.Inventory.Items.House.Garden;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.House;

public class Laboratory() : Location("Laboratory",
    @"
Your laboratory opens off the back of the house, and it smells of salt, seaweed, and old brass. Glass tanks line one wall, some half-drained so that the specimens of sea plants inside can dry before the next round of experiments. Drying racks and labelled jars crowd the workbench, next to a brass microscope and your field camera.
Notebooks lie open, their margins full of sketches and figures. This room is your kingdom: orderly, methodical, and entirely explicable.
At least, it used to be.",
    WorldLocationType.London,
    LocationType.Laboratory)
{
    protected override void InitializeItems()
    {
        AddItem(new Camera());
        AddItem(new Microscope());
        AddItem(new SpecimenTank());
        AddItem(new WeedkillerCan());
    }
}
