using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Kitchen;

public class Cookie : Item
{
    public Cookie() 
        : base("Cookie", "A delicious chocolate chip cookie.")
    {
        CanBeUsed = true;
        CanBeEaten = true;
        RemoveAfterUse = true;
        //cannot be used under water
        SetDisallowedLocations(LocationType.Underwater);
    }

    public override string Use()
    {
        var currentLocation = GetCurrentLocation();
        
        if(currentLocation?.LocationType == LocationType.Underwater)
            TypeWriteLine("The cookie would taste all watery!");
        else if (currentLocation != null && DisallowedLocations.Contains(currentLocation.LocationType))
            TypeWriteLine("You cannot eat the cookie here!");
        else if (RemoveFromInventory())
        {
            AwardChapterPoints("eat-cookie", 2);
            TypeWriteLine("You eat the cookie. Yum!");
        }
        else
            TypeWriteLine("Something went wrong while trying to eat the cookie.");
        
        return "";
    }

    public override string Eat()
    {
        var currentLocation = GetCurrentLocation();

        if (currentLocation?.LocationType == LocationType.Underwater)
            return "The cookie would taste all watery!";
        if (currentLocation != null && DisallowedLocations.Contains(currentLocation.LocationType))
            return "You cannot eat the cookie here!";
        if (RemoveFromInventory())
        {
            AwardChapterPoints("eat-cookie", 2);
            return "You eat the cookie. Yum!";
        }

        return "Something went wrong while trying to eat the cookie.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.House => "A cookie on a wooden table",
            LocationType.Kitchen => "A cookie on the kitchen counter",
            LocationType.Garden => "A cookie on a garden bench",
            LocationType.Outside => "A cookie on the ground",
            _ => "A cookie"
        };
    }
}