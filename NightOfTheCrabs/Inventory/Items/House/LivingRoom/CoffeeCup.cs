using static NightOfTheCrabs.World.World;
namespace NightOfTheCrabs.Inventory.Items.House.LivingRoom;

public class CoffeeCup : Item
{
    private readonly DateTime _brewedAt = GameClock.CurrentTime;
    private bool _isFull = true;

    public CoffeeCup()
        : base("Coffee Cup", "A cup of freshly brewed coffee.", alternateNames: ["coffee", "cup"], canBeDrunk: true)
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
            if (currentLocation != null && !IsAllowedAt(currentLocation.LocationType))
                return "You cannot drink coffee underwater.";

            _isFull = false;
            Description = "An empty coffee cup.";
            AwardChapterPoints("drink-coffee", 1);

            var coffeeAge = GameClock.CurrentTime - _brewedAt;
            if (coffeeAge < TimeSpan.FromMinutes(20))
                return "You drink the hot coffee. It warms you through; Cliff feels refreshed and full of energy.";

            if (coffeeAge < TimeSpan.FromMinutes(40))
                return "The coffee is lukewarm, but it still puts you in good spirits. Cliff feels ready for the long drive.";

            return "The coffee is cold. Cliff is annoyed with himself for forgetting it again, and hopes this isn't a bad omen for what is to come.";
        }

        return "The cup is empty.";
    }

    public override string Use()
    {
        return Drink();
    }

    public override string GetLocationDescription(World.World.LocationType locationType)
    {
        var returnText = locationType switch
        {
            NightOfTheCrabs.World.World.LocationType.House => "A cup of freshly brewed coffee on the table beside the armchair",
            NightOfTheCrabs.World.World.LocationType.Kitchen => "A cup of coffee on the kitchen counter",
            NightOfTheCrabs.World.World.LocationType.Garden => "A cup of coffee on a garden bench",
            NightOfTheCrabs.World.World.LocationType.Outside => "A cup of coffee on the ground",
            _ => "A cup of coffee"
        };

        return returnText + (_isFull ? ". It is still full." : ". It is empty.");
    }
}