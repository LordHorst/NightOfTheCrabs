using static NightOfTheCrabs.World.World;
namespace NightOfTheCrabs.Inventory.Items.House.LivingRoom;

public class WhiskeyGlass : Item
{
    private bool _isFull = true;

    public WhiskeyGlass()
        : base("Whiskey Glass", "A whiskey glass. It is full.", alternateNames: ["whiskey", "glass"], canBeDrunk: true)
    {
        CanBeUsed = true;
        SetDisallowedLocations(LocationType.Underwater);
    }

    public override string Drink()
    {
        if (!Init())
            return "";

        if (_isFull)
        {
            var currentLocation = GetCurrentLocation();
            if (currentLocation != null && DisallowedLocations.Contains(currentLocation.LocationType))
                return "You cannot drink whiskey while being underwater.";

            _isFull = false;
            Description = "A whiskey glass. It's empty.";
            AwardChapterPoints("drink-whiskey", 1);
            return "You swallow the whiskey in one go. The strong alcohol sends waves of warmess through your body.";
        }

        return "The glass is empty";
    }

    public override string Use()
    {
        return Drink();
    }

    public override string GetLocationDescription(World.World.LocationType locationType)
    {
        var returnText = locationType switch
        {
            NightOfTheCrabs.World.World.LocationType.House => "A whiskey glass on a table besides the arm-chair",
            NightOfTheCrabs.World.World.LocationType.Kitchen => "A whiskey glass on the kitchen counter",
            NightOfTheCrabs.World.World.LocationType.Garden => "A whiskey glass on a garden bench",
            NightOfTheCrabs.World.World.LocationType.Outside => "A whiskey glass on the ground",
            _ => "A whiskey glass"
        };

        return returnText + (_isFull ? ". It is full." : ". It is empty");
    }
}