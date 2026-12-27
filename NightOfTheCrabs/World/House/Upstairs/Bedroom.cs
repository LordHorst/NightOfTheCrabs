using NightOfTheCrabs.Inventory.Items.House.Bedroom;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.House.Upstairs;

public class Bedroom() : Location("Bedroom",
    @"
The upstairs bedroom is neat but plainly lived in. A bed stands beneath the window, and a battered suitcase lies open beside it. You have been told to wait for news about Ian and Julie; before you can leave for the coast, you still need to pack.",
    WorldLocationType.London,
    LocationType.HouseBedroom)
{
    protected override void InitializeItems()
    {
        AddItem(new Suitcase());
    }
}
