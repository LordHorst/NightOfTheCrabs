using NightOfTheCrabs.Inventory.Items;
using NightOfTheCrabs.Inventory.Items.Llanbedr;
using NightOfTheCrabs.World.House;
using NightOfTheCrabs.World.Llanbedr;
using NightOfTheCrabs.World.Llanbedr.Hotel.FirstFloor;
using NightOfTheCrabs.World.Llanbedr.Hotel.GroundFloor;
using NightOfTheCrabs.World.ShellIsland;
using static NightOfTheCrabs.Output;

namespace NightOfTheCrabs.World;

public static class World
{
    public enum WorldLocationType
    {
        London,
        Llanbedr,
        ShellIsland
    }
    public enum LocationType
    {
        House,
        Outside,
        Garden,
        Kitchen,
        Underwater,
        HotelLlanbedr,
        HotelDiningRoom,
        HotelRoomCliff,
        HotelRoomPat,
        Laboratory,
        HotelAttic,
        HotelLounge,
        PoliceStation,
        Dunes,
        Beach,
        Tideline,
        WdFence,
        DetentionCell,
        InterrogationRoom,
        Cave,
        Waterline
    }
    [Flags]
    public enum LocationRequirements
    {
        None = 0,
        HasPipe = 1,
        HasTobacco = 2,
        HasTicket = 4,
        HasBackpack = 8,
        HasInformedMilitary = 256
        // Add more requirements as needed
    }

    private static Location? _currentLocation;
    private static Location? _detentionCell;
    private static Location? _interrogationRoom;
    private static Location? _hotelLounge;
    private static PatBenson? _pat;
    private static bool _patFollows;
    private static bool _chapterOneComplete;
    private static bool _chapterTwoComplete;
    private static int _chapterOneScore;
    private static int _chapterTwoScore;
    private static readonly HashSet<string> AwardedScoreEvents = [];
    private static bool _awaitingLlanbedrConfirmation;
    private static readonly Inventory.Inventory Inventory = new();
    private static readonly CharacterKnowledge CharacterKnowledge = new();
    private static readonly List<MovementRestriction> MovementRestrictions = [];
    private static readonly Dictionary<string, TravelDestination> TravelDestinations = new();

    private static void AddTravelDestination(TravelDestination destination)
    {
        TravelDestinations[destination.Command] = destination;
        foreach (var alias in destination.Aliases)
        {
            TravelDestinations[alias] = destination;
        }
    }
    public static Inventory.Inventory GetInventory() => Inventory;

    public static void AddToInventory(Item item)
    {
        if (Inventory == null)
            throw new Exception("Inventory is null");
        if(!Inventory.HasItem(item))
            Inventory.AddItem(item);
    }
    internal static bool RemoveFromInventory(Item item)
    {
        return GetInventory() != null && GetInventory().RemoveItem(item.Name);
    }
    public static bool TryTravelTo(string destination)
    {
        if (!TravelDestinations.TryGetValue(destination.ToLower(), out var travelDest))
        {
            return false;
        }

        if (_currentLocation == null || !CanMove(_currentLocation.WorldLocationType, travelDest.WorldDestination))
        {
            return false;
        }

        TypeWriteLine(travelDest.TravelMessage);
        var previousLocation = _currentLocation;
        SetCurrentLocation(destination);
        var patMoved = MovePatWithPlayer(previousLocation, _currentLocation);

        _currentLocation.DescribeLocation();
        if (patMoved)
            TypeWriteLine("Pat follows you.");
        return true;
    }

    public static string PromptForLlanbedrTravel()
    {
        if (_awaitingLlanbedrConfirmation)
            return "Please answer Yes or No first.";

        _awaitingLlanbedrConfirmation = true;
        return "The road to Llanbedr is waiting. Would you like to travel there? (Yes/No)";
    }

    public static bool HandleTravelConfirmation(string response)
    {
        if (!_awaitingLlanbedrConfirmation)
            return false;

        if (response.Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            _awaitingLlanbedrConfirmation = false;
            TryTravelTo("llanbedr");
        }
        else if (response.Equals("no", StringComparison.OrdinalIgnoreCase))
        {
            _awaitingLlanbedrConfirmation = false;
            TypeWriteLine("You decide to stay a while longer; there are still things you need to get in order.");
        }
        else
        {
            TypeWriteLine("Please answer Yes or No.");
        }

        return true;
    }

    private static void SetCurrentLocation(string destination)
    {
        TravelDestinations.TryGetValue(destination, out var travelDest);
        _currentLocation = travelDest?.InitialLocation;
    }
    internal static void InitializeLondon()
    {
        // Create locations
        var kitchen = new Kitchen();
        var livingRoom = new LivingRoom();
        var laboratory = new Laboratory();
        
        // Add exits to locations
        kitchen.AddExit("south", livingRoom);
        livingRoom.AddExit("north", kitchen);
        livingRoom.AddExit("east", laboratory);
        laboratory.AddExit("west", livingRoom);
        livingRoom.AddTriggeredExit("west", () => TypeWriteLine(PromptForLlanbedrTravel()), "Llanbedr");

        // Set starting location
        _currentLocation = livingRoom;
        
        // Add travel destinations
        AddTravelDestination(new TravelDestination(
            "home",
            ["house", "go home", "return home"],
            WorldLocationType.London,
            livingRoom,
            "The mysteries of Llanbedr still weigh heavily on your mind. You still decide you have done what you could. You return home."
        ));
        // Add movement restrictions
        InitializeMovementRestrictions();
    }

    internal static void InitializeLlanbedr()
    {
        var hotel = new Outside();
        //ground floor
        var common = new CommonRoom();
        var dining = new DiningRoom();
        //first floor
        var hall = new Hallway();
        var attic = new AtticRoom();
        var lounge = new HotelLounge();
        _pat = new PatBenson();
        lounge.AddItem(_pat);
        var policeStation = new PoliceStation();
        var dunes = new Dunes();
        var beach = new Beach();
        var tideline = new Tideline();
        var fence = new WdFence();
        _detentionCell = new DetentionCell();
        _interrogationRoom = new InterrogationRoom();
        _hotelLounge = lounge;
        var cave = new Cave();
        var waterline = new Waterline();

        hotel.AddExit("north", common);
        common.AddExit("south", hotel);
        hotel.AddExit("west", lounge);
        lounge.AddExit("east", hotel);
        hotel.AddExit("east", policeStation);
        policeStation.AddExit("west", hotel);
        hotel.AddExit("south", dunes);
        dunes.AddExit("north", hotel);

        common.AddExit("north", dining);
        dining.AddExit("south", common);

        common.AddExit("west", hall);

        hall.AddExit("east", common);
        hall.AddExit("north", attic);
        attic.AddExit("south", hall);

        dunes.AddExit("east", fence);
        fence.AddExit("west", dunes);
        dunes.AddExit("south", beach);
        beach.AddExit("north", dunes);
        beach.AddExit("east", tideline);
        tideline.AddExit("west", beach);
        tideline.AddExit("east", waterline);
        waterline.AddExit("west", tideline);
        beach.AddExit("west", cave);
        cave.AddExit("east", beach);
        cave.AddExit("south", waterline);
        waterline.AddExit("north", cave);

        _currentLocation = hotel;

        AddTravelDestination(new TravelDestination(
            "llanbedr",
            ["hotel", "go llanbedr", "go hotel"],
            WorldLocationType.Llanbedr,
            hotel,
            "After a long journey in your car, you arrive at the Llanbedr Hotel. The salty breeze carries whispers of something unnatural."
        ));
    }

    internal static void InitializeMovementRestrictions()
    {
        // Add movement restrictions
        MovementRestrictions.Add(new MovementRestriction(
            WorldLocationType.London,
            WorldLocationType.Llanbedr,
            LocationRequirements.HasPipe | LocationRequirements.HasTobacco,
            "You can't leave the house without your pipe and tobacco."
        ));

        // Add one-way restriction (can't return to house)
        MovementRestrictions.Add(new MovementRestriction(
            WorldLocationType.Llanbedr,
            WorldLocationType.London,
            LocationRequirements.HasInformedMilitary,
            "You can't return to the house now. Your mission awaits in Llanbedr.",
            confirmationRequired: true
        ));
    }
    private static bool CanMove(WorldLocationType from, WorldLocationType to)
    {
        MovementRestriction? restriction = null;
        foreach (var r in MovementRestrictions)
        {
            if (r.FromLocation == from && r.ToLocation == to)
            {
                restriction = r;
                break;
            }
        }

        if (restriction == null)
            return true;

        if (restriction.ConfirmationRequired)
        {
            TypeWriteLine("You have not yet solved the mystery. Do you really want to go home? (Y/N)");
            var res = Console.ReadKey();
            Console.WriteLine();
            if (res.Key != ConsoleKey.Y)
            {
                TypeWriteLine("You cannot bear the thought of not solving this mystery. You decide to stay.");
                return false;
            }
        }

        // Check if all required items/conditions are met
        var requirements = restriction.Requirements;
        
        if (requirements == LocationRequirements.None)
            return false; // This is a hard restriction (like not being able to return to house)

        var hasRequirements = true;
        
        if (requirements.HasFlag(LocationRequirements.HasPipe))
            hasRequirements &= CharacterKnowledge.HasDiscovered(KnowledgeType.HavePipe);
        
        if (requirements.HasFlag(LocationRequirements.HasTobacco))
            hasRequirements &= CharacterKnowledge.HasDiscovered(KnowledgeType.HaveTobacco);

        // Add more requirement checks as needed

        if (!hasRequirements)
        {
            TypeWriteLine(restriction.RestrictionMessage);
            return false;
        }

        return true;
    }

    public static void MovePlayerToDetentionCell()
    {
        if (_detentionCell == null)
            throw new InvalidOperationException("The detention cell has not been initialized.");

        _chapterOneComplete = true;
        TypeWriteLine($"Chapter One score: {_chapterOneScore}/25.");
        _patFollows = false;
        _currentLocation = _detentionCell;
        _currentLocation.DescribeLocation();
    }

    public static void BeginInterrogation()
    {
        if (_interrogationRoom == null)
            throw new InvalidOperationException("The interrogation room has not been initialized.");

        TypeWriteLine("\nChapter One ends with your arrest. Chapter Two begins.");
        _currentLocation = _interrogationRoom;
        _currentLocation.DescribeLocation();
    }

    public static void ReleaseToHotelLounge()
    {
        if (_hotelLounge == null)
            throw new InvalidOperationException("The hotel lounge has not been initialized.");

        Inventory.RemoveItem("Handcuffs");
        _currentLocation = _hotelLounge;
        _currentLocation.DescribeLocation();
    }

    public static bool IsPatAtCurrentLocation =>
        _pat != null && _currentLocation?.HasItem(_pat.Name) == true;

    public static void FollowPat()
    {
        if (!IsPatAtCurrentLocation)
        {
            TypeWriteLine("Pat isn't here.");
            return;
        }

        _patFollows = true;
        TypeWriteLine("Pat will follow you.");
    }

    public static void LeavePatHere()
    {
        if (!IsPatAtCurrentLocation)
        {
            TypeWriteLine("Pat isn't here.");
            return;
        }

        _patFollows = false;
        TypeWriteLine("Pat will wait here.");
    }

    public static bool IsChapterTwoComplete => _chapterTwoComplete;

    public static void AwardChapterPoints(string eventKey, int points)
    {
        if (points <= 0 || !AwardedScoreEvents.Add(eventKey))
            return;

        if (!_chapterOneComplete)
        {
            var awardedPoints = Math.Min(points, 25 - _chapterOneScore);
            _chapterOneScore += awardedPoints;
            WritePointsAwarded(awardedPoints);
        }
        else if (!_chapterTwoComplete)
        {
            var awardedPoints = Math.Min(points, 25 - _chapterTwoScore);
            _chapterTwoScore += awardedPoints;
            WritePointsAwarded(awardedPoints);
        }
    }

    private static void WritePointsAwarded(int points)
    {
        if (points == 0)
            return;

        var unit = points == 1 ? "point" : "points";
        TypeWriteLine($"You gain {points} {unit}.");
    }

    public static string GetScoreSummary()
    {
#if DEBUG
        var chapterOneStatus = _chapterOneComplete ? "complete" : "in progress";
        var chapterTwoStatus = _chapterTwoComplete ? "complete" : "in progress";
        return $"Total score: {_chapterOneScore + _chapterTwoScore}/50{Environment.NewLine}" +
               $"Chapter One: {_chapterOneScore}/25 ({chapterOneStatus}){Environment.NewLine}" +
               $"Chapter Two: {_chapterTwoScore}/25 ({chapterTwoStatus})";
#else
        return $"Total score: {_chapterOneScore + _chapterTwoScore}/50";
#endif
    }

    public static void CompleteChapterTwo()
    {
        if (_chapterTwoComplete)
            return;

        _chapterTwoComplete = true;
        TypeWriteLine($"Chapter Two score: {_chapterTwoScore}/25.");
    }

    public static bool TryMove(string direction)
    {
        if (_currentLocation != null)
        {
            if (direction.Trim().Length == 1)
                direction = Translate(direction);

            if (_currentLocation.TryTriggerExit(direction))
                return true;
            
            var newLocation = _currentLocation.GetExit(direction);
            if (newLocation == null)
            {
                TypeWriteLine($"You can't go {direction}.");
                return false;
            }
            
            if (!CanMove(_currentLocation.WorldLocationType, newLocation.WorldLocationType))
                return false;

            var previousLocation = _currentLocation;
            _currentLocation = newLocation;
            var patMoved = MovePatWithPlayer(previousLocation, newLocation);
            _currentLocation.DescribeLocation();
            if (patMoved)
                TypeWriteLine("Pat follows you.");
        }
        
        return true;
    }

    private static bool MovePatWithPlayer(Location? previousLocation, Location? newLocation)
    {
        if (!_patFollows || _pat == null || previousLocation == null || newLocation == null ||
            !previousLocation.HasItem(_pat.Name))
            return false;

        previousLocation.RemoveItem(_pat.Name);
        newLocation.AddItem(_pat);
        return true;
    }

    private static string Translate(string direction)
    {
        return direction switch
        {
            "n" => "north",
            "e" => "east",
            "w" => "west",
            "s" => "south",
            "u" => "up",
            "d" => "down",
            _ => ""
        };
    }
    public static void DescribeCurrentLocation(bool forceFullDescription = false)
    {
        _currentLocation?.DescribeLocation(forceFullDescription);
    }

    public static Location? GetCurrentLocation() => _currentLocation;
    
    public static string GetCurrentLocationDebug()
    {
        var loc = _currentLocation?.LocationType + " - " + _currentLocation?.WorldLocationType;
        loc += " -- " + string.Join(", ", _currentLocation?.GetItem() ?? throw new InvalidOperationException());
        return loc;
    }

    public static void DescribeCurrentLocation()
    {
        _currentLocation?.DescribeLocation();
    }
    
    public static CharacterKnowledge GetCharacterKnowledge() => CharacterKnowledge;
}