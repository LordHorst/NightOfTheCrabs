using NightOfTheCrabs.World;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Kitchen;

public class Tobacco : Item
{
    public Tobacco() 
        : base("Tobacco", "A pouch of tobacco", associatedKnowledge: KnowledgeType.HaveTobacco)
    {
        CanBeUsed = true;
        SetDisallowedLocations(LocationType.Underwater);
    }
    
    public override string Use()
    {
        var currentLocation = GetCurrentLocation();
        if (GetInventory() != null && (!GetInventory().HasItem("pipe"))!)
            TypeWriteLine("You consider chewing on your tobacco for a second, but decide against it. This is not for chewing, this is for smoking.");
        else if (currentLocation != null && DisallowedLocations.Contains(currentLocation.LocationType))
            TypeWriteLine(
                "Using your tobbacco here would make it quite wet.");
        else
            TypeWriteLine(
                "You fill your pipe, packing the tobacco down tightly in the bowl, and proceed to light it. You immediatly feel relaxed.");

        return "";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.House => "Tobacco on a wooden table",
            LocationType.Kitchen => "Tobacco on the kitchen counter",
            LocationType.Garden => "Tobacco on a garden bench",
            LocationType.Outside => "Tobacco on the ground",
            _ => "Tobacco"
        };
    }
}