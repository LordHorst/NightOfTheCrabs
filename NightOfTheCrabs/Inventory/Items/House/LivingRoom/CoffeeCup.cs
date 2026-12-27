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
                return "You drink the hot coffee. It warms you through and you feel refreshed and full of energy.";

            if (coffeeAge < TimeSpan.FromMinutes(40))
                return "The coffee is lukewarm, but it still puts you in good spirits. You feel ready for the long drive.";

            return "The coffee is cold. You are annoyed with yourself for forgetting it again, and hope this isn't a bad omen for what is to come.";
        }

        return "The cup is empty.";
    }

    public override string Use()
    {
        return Drink();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        var returnText = locationType switch
        {
            LocationType.House => _isFull ? "A cup of freshly brewed coffee on the table beside the armchair" : "An empty coffee mug on the table besides the armchair.",
            LocationType.Kitchen => _isFull ? "A cup of coffee on the kitchen counter" : "An empty coffee mug on the kitchen counter",
            LocationType.Garden => _isFull ? "A cup of coffee on a garden bench" : "An empty coffee on a garden bench",
            LocationType.Outside => _isFull ? "A cup of coffee on the ground" : "An empty coffee on the ground",
            _ => "A cup of coffee"
        };

        return returnText;
    }
}