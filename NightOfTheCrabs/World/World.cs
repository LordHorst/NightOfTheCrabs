using NightOfTheCrabs.Inventory.Items;
using NightOfTheCrabs.Inventory.Items.Llanbedr;
using NightOfTheCrabs.Inventory.Items.Military;
using NightOfTheCrabs.Inventory.Items.ShellIsland;
using NightOfTheCrabs.Inventory.Items.WdCompound;
using NightOfTheCrabs.World.House;
using NightOfTheCrabs.World.House.Upstairs;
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
        HouseBedroom,
        Outside,
        Garden,
        Kitchen,
        Underwater,
        HotelLlanbedr,
        HotelDiningRoom,
        HotelOffice,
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
        Waterline,
        VillageShop,
        UnderwaterCave,
        Quay
    }
    [Flags]
    public enum LocationRequirements
    {
        None = 0,
        HasPipe = 1,
        HasTobacco = 2,
        HasTicket = 4,
        HasBackpack = 8,
        HasPackedSuitcase = 16,
        HasInformedMilitary = 256
        // Add more requirements as needed
    }

    private static Location? _currentLocation;
    private static Location? _livingRoom;
    private static Location? _detentionCell;
    private static Location? _interrogationRoom;
    private static Location? _hotelLounge;
    private static Location? _hotelOffice;
    private static Location? _hotelCommonRoom;
    private static Location? _hotelDiningRoom;
    private static Location? _hotelHallway;
    private static Location? _beach;
    private static Location? _tideline;
    private static Location? _bartholomewCave;
    private static Location? _caveMorning;
    private static Location? _waterline;
    private static Location? _underwaterCave;
    private static Location? _villageShop;
    private static Location? _quay;
    private static Location? _policeStation;
    private static PatBenson? _pat;
    private static MrsJones? _mrsJones;
    private static Bartholomew? _bartholomew;
    private static Location? _mrsJonesLocation;
    private static Location? _bartholomewLocation;
    private static int _mrsJonesMovementTurns;
    private static int _mrsJonesRouteIndex;
    private static bool _mrsJonesOffMap;
    private static int _bartholomewPatrolTurns;
    private static int _bartholomewRouteIndex;
    private static CommanderGrisedale? _commander;
    private static bool _patFollows;
    private static bool _chapterOneComplete;
    private static bool _chapterTwoComplete;
    private static int _truthfulInterrogationAnswers;
    private static bool _chapterThreeStarted;
    private static bool _chapterThreeComplete;
    private static bool _chapterFourStarted;
    private static bool _gameEnded;
    private static bool _incomingGrisedaleCallStarted;
    private static bool _incomingGrisedaleCallRinging;
    private static int _incomingGrisedaleCallTurnsRemaining;
    private static int _beachTurnsSinceAircraftSighting;
    private static int _aircraftSightingCount;
    private static bool _grisedaleArrived;
    private static bool _bombPlanted;
    private static bool _sprayPlanReady;
    private static bool _coastOverrunPending;
    private static bool _paraquatAvailableAtArrival;
    private static DateTime? _grisedaleDeadline;
    private static int _chapterFourScore;
    private static int _chapterOneScore;
    private static int _chapterTwoScore;
    private static int _chapterThreeScore;
    private static readonly HashSet<string> AwardedScoreEvents = [];
    private static bool _awaitingLlanbedrConfirmation;
    private static bool _awaitingHomeConfirmation;
    private static bool _confirmingHomeTravel;
    private static readonly Inventory.Inventory Inventory = new();
    private static readonly CharacterKnowledge CharacterKnowledge = new();
    private static readonly List<MovementRestriction> MovementRestrictions = [];
    private static readonly Dictionary<string, TravelDestination> TravelDestinations = new();
    private static readonly DateTime GrisedaleCallTime = GameClock.CurrentTime.Date.AddHours(9);
    private const int GrisedaleCallRingingTurns = 10;

    public static bool IsGrisedaleCallRinging => _incomingGrisedaleCallRinging;

    internal static void InitializeNewGame()
    {
        ResetState();
        InitializeLlanbedr();
        InitializeLondon();
        InitializeMovementRestrictions();
    }

    private static void ResetState()
    {
        _currentLocation = null;
        _livingRoom = null;
        _detentionCell = null;
        _interrogationRoom = null;
        _hotelLounge = null;
        _hotelOffice = null;
        _hotelCommonRoom = null;
        _hotelDiningRoom = null;
        _hotelHallway = null;
        _beach = null;
        _tideline = null;
        _bartholomewCave = null;
        _caveMorning = null;
        _waterline = null;
        _underwaterCave = null;
        _villageShop = null;
        _quay = null;
        _policeStation = null;
        _pat = null;
        _mrsJones = null;
        _bartholomew = null;
        _mrsJonesLocation = null;
        _bartholomewLocation = null;
        _mrsJonesMovementTurns = 0;
        _mrsJonesRouteIndex = 0;
        _mrsJonesOffMap = false;
        _bartholomewPatrolTurns = 0;
        _bartholomewRouteIndex = 0;
        _commander = null;
        _patFollows = false;
        _chapterOneComplete = false;
        _chapterTwoComplete = false;
        _truthfulInterrogationAnswers = 0;
        _chapterThreeStarted = false;
        _chapterThreeComplete = false;
        _chapterFourStarted = false;
        _gameEnded = false;
        _incomingGrisedaleCallStarted = false;
        _incomingGrisedaleCallRinging = false;
        _incomingGrisedaleCallTurnsRemaining = 0;
        _beachTurnsSinceAircraftSighting = 0;
        _aircraftSightingCount = 0;
        _grisedaleArrived = false;
        _bombPlanted = false;
        _sprayPlanReady = false;
        _coastOverrunPending = false;
        _paraquatAvailableAtArrival = false;
        _grisedaleDeadline = null;
        _chapterOneScore = 0;
        _chapterTwoScore = 0;
        _chapterThreeScore = 0;
        _chapterFourScore = 0;
        _awaitingLlanbedrConfirmation = false;
        _awaitingHomeConfirmation = false;
        _confirmingHomeTravel = false;
        AwardedScoreEvents.Clear();
        Inventory.Clear();
        CharacterKnowledge.Clear();
        MovementRestrictions.Clear();
        TravelDestinations.Clear();
    }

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
        if (GetInventory().RemoveItem(item.Name))
            return true;

        return false;
    }
    public static bool TryTravelTo(string destination)
    {
        if (!TravelDestinations.TryGetValue(destination.ToLowerInvariant(), out var travelDest))
        {
            return false;
        }

        if (_currentLocation == null || !CanMove(_currentLocation.WorldLocationType, travelDest.WorldDestination))
        {
            return false;
        }

        GameClock.Advance(travelDest.TravelDuration);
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
        if (_awaitingHomeConfirmation)
        {
            if (response.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                _awaitingHomeConfirmation = false;
                _confirmingHomeTravel = true;
                try
                {
                    TryTravelTo("home");
                }
                finally
                {
                    _confirmingHomeTravel = false;
                }
            }
            else if (response.Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                _awaitingHomeConfirmation = false;
                TypeWriteLine("You cannot bear the thought of abandoning the mystery. You decide to stay.");
            }
            else
            {
                TypeWriteLine("Please answer Yes or No.");
            }

            return true;
        }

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
        var bedroom = new Bedroom();
        _livingRoom = livingRoom;
        
        // Add exits to locations
        kitchen.AddExit("south", livingRoom);
        livingRoom.AddExit("north", kitchen);
        livingRoom.AddExit("east", laboratory);
        livingRoom.AddExit("up", bedroom);
        bedroom.AddExit("down", livingRoom);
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
            "The mysteries of Llanbedr still weigh heavily on your mind. You still decide you have done what you could. You return home.",
            TimeSpan.FromHours(4)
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
        _hotelCommonRoom = common;
        _hotelDiningRoom = dining;
        //first floor
        var hall = new Hallway();
        _hotelHallway = hall;
        var attic = new AtticRoom();
        var lounge = new HotelLounge();
        _pat = new PatBenson();
        var office = new HotelOffice();
        _hotelOffice = office;
        _hotelLounge = lounge;
        _mrsJones = new MrsJones();
        office.AddItem(_mrsJones);
        _mrsJonesLocation = office;
        var policeStation = new PoliceStation();
        var dunes = new Dunes();
        var beach = new Beach();
        var tideline = new Tideline();
        var fence = new WdFence();
        _detentionCell = new DetentionCell();
        _interrogationRoom = new InterrogationRoom();
        var cave = new Cave();
        _bartholomewCave = cave;
        var waterline = new Waterline();
        _beach = beach;
        _tideline = tideline;
        _waterline = waterline;
        _bartholomew = new Bartholomew();
        beach.AddItem(_bartholomew);
        _bartholomewLocation = beach;
        var underwaterCave = new UnderwaterCave();
        _underwaterCave = underwaterCave;
        _villageShop = new VillageShop();
        _quay = new Quay();
        _policeStation = policeStation;
        _commander = new CommanderGrisedale();
        _caveMorning = new CaveMorning();
        lounge.AddItem(new HotelTelephone());

        hotel.AddExit("north", common);
        common.AddExit("south", hotel);
        hotel.AddExit("west", lounge);
        lounge.AddExit("east", hotel);
        lounge.AddExit("north", office);
        office.AddExit("south", lounge);
        hotel.AddExit("east", policeStation);
        policeStation.AddExit("west", hotel);
        hotel.AddExit("south", dunes);
        dunes.AddExit("north", hotel);

        common.AddExit("north", dining);
        dining.AddExit("south", common);

        common.AddExit("west", hall);

        hall.AddExit("east", common);
        hall.AddExit("up", attic);
        attic.AddExit("down", hall);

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
            "You load the packed suitcase into the car and set off for Llanbedr. After a long drive, you arrive at the hotel, where the salty breeze carries whispers of something unnatural.",
            TimeSpan.FromHours(4)
        ));
    }

    internal static void InitializeMovementRestrictions()
    {
        // Add movement restrictions
        MovementRestrictions.Add(new MovementRestriction(
            WorldLocationType.London,
            WorldLocationType.Llanbedr,
            LocationRequirements.HasPipe | LocationRequirements.HasTobacco | LocationRequirements.HasPackedSuitcase,
            "You pause at the door. Wales is lovely, but Cliff will want a clean shirt before he spends any time there. Better pack the suitcase first."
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

        if (restriction.ConfirmationRequired && !_confirmingHomeTravel)
        {
            _awaitingHomeConfirmation = true;
            TypeWriteLine("You have not yet solved the mystery. Do you really want to go home? (Yes/No)");
            return false;
        }

        // Check if all required items/conditions are met
        var requirements = restriction.Requirements;
        
        if (requirements == LocationRequirements.None)
            return false; // This is a hard restriction (like not being able to return to house)

        if (requirements.HasFlag(LocationRequirements.HasPackedSuitcase))
        {
            if (!CharacterKnowledge.HasDiscovered(KnowledgeType.PackedSuitcase))
            {
                TypeWriteLine(restriction.RestrictionMessage);
                return false;
            }
        }

        if ((requirements.HasFlag(LocationRequirements.HasPipe) &&
             !CharacterKnowledge.HasDiscovered(KnowledgeType.HavePipe)) ||
            (requirements.HasFlag(LocationRequirements.HasTobacco) &&
             !CharacterKnowledge.HasDiscovered(KnowledgeType.HaveTobacco)))
        {
            TypeWriteLine("A trip to Wales without both your pipe and tobacco would leave you feeling decidedly incomplete.");
            return false;
        }

        return true;
    }

    public static void ProcessGrisedaleIncomingCallTurn()
    {
        if (!_incomingGrisedaleCallStarted && GameClock.CurrentTime >= GrisedaleCallTime)
        {
            _incomingGrisedaleCallStarted = true;
            _incomingGrisedaleCallRinging = _currentLocation?.WorldLocationType == WorldLocationType.London;
            _incomingGrisedaleCallTurnsRemaining =
                _incomingGrisedaleCallRinging ? GrisedaleCallRingingTurns : 0;
        }

        if (!_incomingGrisedaleCallRinging)
            return;

        if (_currentLocation?.WorldLocationType != WorldLocationType.London)
        {
            _incomingGrisedaleCallRinging = false;
            _incomingGrisedaleCallTurnsRemaining = 0;
            return;
        }

        TypeWriteLine("\nThe telephone is ringing in the living room.");
        _incomingGrisedaleCallTurnsRemaining--;
        if (_incomingGrisedaleCallTurnsRemaining == 0)
        {
            _incomingGrisedaleCallRinging = false;
            TypeWriteLine("The telephone stops ringing.");
        }
    }

    public static void ProcessUnmannedAircraftTurn()
    {
        if (_chapterTwoComplete ||
            _currentLocation?.LocationType is not (LocationType.Beach or LocationType.Tideline))
        {
            _beachTurnsSinceAircraftSighting = 0;
            return;
        }

        _beachTurnsSinceAircraftSighting++;
        if (_beachTurnsSinceAircraftSighting < 2)
            return;

        _beachTurnsSinceAircraftSighting = 0;
        TypeWriteLine($"\n{Story.UnmannedAircraftSighting(_aircraftSightingCount++)}");
    }

    public static void ProcessHotelPeopleTurn()
    {
        ProcessMrsJonesTurn();
        ProcessBartholomewTurn();
    }

    private static void ProcessMrsJonesTurn()
    {
        if (_mrsJones == null || _hotelOffice == null)
            return;

        if (GameClock.CurrentTime.Hour >= 22 || GameClock.CurrentTime.Hour < 6)
        {
            if (_mrsJonesLocation == _currentLocation)
                TypeWriteLine("Mrs Jones closes her ledger and slips away for the night.");
            MoveMrsJonesTo(null);
            _mrsJonesOffMap = true;
            return;
        }

        if (_mrsJonesOffMap)
        {
            _mrsJonesOffMap = false;
            _mrsJonesRouteIndex = 0;
            MoveMrsJonesTo(_hotelOffice);
            return;
        }

        var isInOffice = _mrsJonesLocation == _hotelOffice;
        if (++_mrsJonesMovementTurns < (isInOffice ? 5 : 2))
            return;

        _mrsJonesMovementTurns = 0;
        var route = new[] { _hotelLounge, _hotelCommonRoom, _hotelDiningRoom, _hotelHallway };
        var destination = isInOffice ? route[_mrsJonesRouteIndex++ % route.Length] : _hotelOffice;
        var wasHere = _mrsJonesLocation == _currentLocation;
        var comesHere = destination == _currentLocation;
        MoveMrsJonesTo(destination);
        if (wasHere && !comesHere)
            TypeWriteLine("Mrs Jones steps out to see to her duties.");
        else if (comesHere && !wasHere)
            TypeWriteLine("Mrs Jones comes in with a ledger under her arm.");
    }

    private static void MoveMrsJonesTo(Location? destination)
    {
        if (_mrsJones == null || _mrsJonesLocation == destination)
            return;

        _mrsJonesLocation?.RemoveItem(_mrsJones.Name);
        _mrsJonesLocation = destination;
        destination?.AddItem(_mrsJones);
    }

    private static void ProcessBartholomewTurn()
    {
        if (_bartholomew == null || !_chapterOneComplete || _chapterTwoComplete ||
            _currentLocation?.LocationType is not (LocationType.Dunes or LocationType.Beach or
                LocationType.Tideline or LocationType.Waterline or LocationType.Cave))
            return;

        if (GameClock.IsTooDarkOutside)
        {
            MoveBartholomewTo(_bartholomewCave);
            return;
        }

        if (++_bartholomewPatrolTurns < 5)
            return;

        _bartholomewPatrolTurns = 0;
        var route = new[] { _tideline, _beach, _bartholomewCave };
        var destination = route[_bartholomewRouteIndex++ % route.Length];
        var wasHere = _bartholomewLocation == _currentLocation;
        var comesHere = destination == _currentLocation;
        MoveBartholomewTo(destination);
        if (wasHere && !comesHere)
            TypeWriteLine(destination?.LocationType switch
            {
                LocationType.Tideline => "Bartholomew shoulders his sack and ambles east toward the tideline.",
                LocationType.Cave => "Bartholomew turns west toward his little cave, lantern in hand.",
                _ => "Bartholomew wanders west along the beach."
            });
        else if (comesHere && !wasHere)
            TypeWriteLine("Bartholomew wanders into view, stooping to inspect something the tide has left behind.");
    }

    private static void MoveBartholomewTo(Location? destination)
    {
        if (_bartholomew == null || _bartholomewLocation == destination)
            return;

        _bartholomewLocation?.RemoveItem(_bartholomew.Name);
        _bartholomewLocation = destination;
        destination?.AddItem(_bartholomew);
    }

    public static void WalkAlongBeach()
    {
        if (_chapterTwoComplete)
        {
            TypeWriteLine("Chapter Two has ended.");
            return;
        }

        if (!_chapterOneComplete || _currentLocation?.LocationType is not
            (LocationType.Beach or LocationType.Tideline or LocationType.Waterline))
        {
            TypeWriteLine("This is not the time or place for a walk along the beach.");
            return;
        }

        GameClock.Advance(GameClock.TimeUntilNightfall());
        TypeWriteLine(_pat != null && IsPatAtCurrentLocation
            ? "You and Pat stroll along the shore as the last daylight drains from the sky."
            : "You stroll along the shore as the last daylight drains from the sky.");
        MoveBartholomewTo(_bartholomewCave);
        Story.CrabLanding();
        CompleteChapterTwo();
    }

    public static string AnswerGrisedaleIncomingCall()
    {
        if (!_incomingGrisedaleCallRinging)
            return "The telephone is silent.";

        _incomingGrisedaleCallRinging = false;
        _incomingGrisedaleCallTurnsRemaining = 0;
        CharacterKnowledge.Discover(KnowledgeType.HasGrisedaleContact);
        AwardChapterPoints("grisedale-phone-call", 3);
        return Story.GrisedaleIncomingCall();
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

        GameClock.Advance(TimeSpan.FromDays(1));
        TypeWriteLine("A day passes in the cell. At last, the door opens and you are taken for questioning.");
        TypeWriteLine("\nChapter One ends with your arrest. Chapter Two begins.");
        _currentLocation = _interrogationRoom;
        _currentLocation.DescribeLocation();
    }

    public static void ArrestAtMilitaryCompound()
    {
        if (_chapterOneComplete || _currentLocation?.LocationType != LocationType.WdFence)
            return;

        Story.MilitaryArrest();
        AddToInventory(new Handcuffs());
        MovePlayerToDetentionCell();
    }

    public static void RespondToInterrogation(bool toldTruth)
    {
        if (_currentLocation?.LocationType != LocationType.InterrogationRoom)
        {
            TypeWriteLine("There is no one here questioning you.");
            return;
        }

        if (CharacterKnowledge.HasDiscovered(KnowledgeType.HasGrisedaleContact))
        {
            TypeWriteLine("The officer is waiting for you to speak with Commander Grisedale. Use the telephone.");
            return;
        }

        GameClock.Advance(TimeSpan.FromHours(6));
        if (!toldTruth)
        {
            _truthfulInterrogationAnswers = 0;
            CharacterKnowledge.Discover(KnowledgeType.LiedToMilitary);
            TypeWriteLine("You give them a lie. The officer catches a contradiction, closes his notebook, and says they will ask again after checking your story.");
            return;
        }

        _truthfulInterrogationAnswers++;
        if (_truthfulInterrogationAnswers < 3)
        {
            TypeWriteLine($"You tell the truth again. The officer notes the consistency and says they will verify it before deciding. ({_truthfulInterrogationAnswers}/3)");
            return;
        }

        TypeWriteLine("After three rounds of questions, your account holds together. The officers check it with the local police and decide you are a harmless, grieving relative rather than a spy.");
        TypeWriteLine("They drive you back to Mrs Jones's hotel. In the lounge, Mrs Jones introduces her guest Pat Benson: 'Pat, this is Professor Davenport. Professor, Pat has been keeping me company while she takes a few days away from London.'");
        CharacterKnowledge.Discover(KnowledgeType.HasGrisedaleContact);
        ReleaseToHotelLounge();
    }

    public static void ReleaseToHotelLounge()
    {
        if (_hotelLounge == null)
            throw new InvalidOperationException("The hotel lounge has not been initialized.");

        Inventory.RemoveItem("Handcuffs");
        if (_pat != null && !_hotelLounge.HasItem(_pat.Name))
            _hotelLounge.AddItem(_pat);
        MoveMrsJonesTo(_hotelLounge);
        _mrsJonesRouteIndex = 0;
        _mrsJonesMovementTurns = 0;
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
    public static bool IsChapterThreeStarted => _chapterThreeStarted;

    public static bool BeginChapterThree()
    {
        if (_coastOverrunPending)
        {
            _coastOverrunPending = false;
            GameClock.Advance(TimeSpan.FromHours(8));
            _gameEnded = true;
            Story.CoastOverrunEnding();
            return true;
        }

        if (_chapterTwoComplete && !_chapterThreeStarted)
        {
            if (_hotelLounge == null || _beach == null || _caveMorning == null || _waterline == null)
                throw new InvalidOperationException("Chapter Three locations have not been initialized.");

            _chapterThreeStarted = true;
            GameClock.Advance(GameClock.TimeUntilNextSunrise());
            if (CharacterKnowledge.HasDiscovered(KnowledgeType.CalledGrisedale))
                StartGrisedaleCountdown();
            var wasWithPat = IsPatAtCurrentLocation;
            _waterline.RemoveItem("Sea");

            _beach.AddExit("west", _caveMorning);
            _caveMorning.AddExit("east", _beach);
            _waterline.AddExit("north", _caveMorning);
            _caveMorning.AddExit("south", _waterline);
            _waterline.AddItem(new CrabTracks());

            if (wasWithPat && _pat != null && _currentLocation != null)
            {
                _currentLocation.RemoveItem(_pat.Name);
                _hotelLounge.AddItem(_pat);
            }

            _currentLocation = _hotelLounge;
            _policeStation?.AddExit("east", _villageShop);
            _villageShop?.AddExit("west", _policeStation);
            TypeWriteLine(Story.ChapterThreeIntro());
            _currentLocation.DescribeLocation();
            return true;
        }

        if (!GameClock.IsTooDarkOutside)
        {
            TypeWriteLine("It is not late enough to sleep yet.");
            return false;
        }

        GameClock.Advance(GameClock.TimeUntilNextSunrise());
        TypeWriteLine($"You sleep until morning. It is now {GameClock.DisplayTime}.");
        DescribeCurrentLocation();
        return true;
    }

    public static void AwardChapterPoints(string eventKey, int points)
    {
        if (points <= 0 || AwardedScoreEvents.Contains(eventKey))
            return;

        int awardedPoints;
        if (!_chapterOneComplete)
        {
            awardedPoints = Math.Min(points, 25 - _chapterOneScore);
            _chapterOneScore += awardedPoints;
        }
        else if (!_chapterTwoComplete)
        {
            awardedPoints = Math.Min(points, 25 - _chapterTwoScore);
            _chapterTwoScore += awardedPoints;
        }
        else if (_chapterThreeStarted)
        {
            if (!_chapterThreeComplete)
            {
                awardedPoints = Math.Min(points, 25 - _chapterThreeScore);
                _chapterThreeScore += awardedPoints;
            }
            else if (_chapterFourStarted)
            {
                awardedPoints = Math.Min(points, 25 - _chapterFourScore);
                _chapterFourScore += awardedPoints;
            }
            else
                return;
        }
        else
            return;

        AwardedScoreEvents.Add(eventKey);
        Output.QueuePointsAwarded(awardedPoints);
    }

    public static string GetScoreSummary()
    {
#if DEBUG
        var chapterOneStatus = _chapterOneComplete ? "complete" : "in progress";
        var chapterTwoStatus = _chapterTwoComplete ? "complete" : "in progress";
        var chapterThreeStatus = _chapterThreeComplete ? "complete" :
            _chapterThreeStarted ? "in progress" : "not started";
        var chapterFourStatus = _chapterFourStarted ? _gameEnded ? "complete" : "in progress" : "not started";
        return $"Total score: {_chapterOneScore + _chapterTwoScore + _chapterThreeScore + _chapterFourScore}/100{Environment.NewLine}" +
               $"Chapter One: {_chapterOneScore}/25 ({chapterOneStatus}){Environment.NewLine}" +
               $"Chapter Two: {_chapterTwoScore}/25 ({chapterTwoStatus}){Environment.NewLine}" +
               $"Chapter Three: {_chapterThreeScore}/25 ({chapterThreeStatus}){Environment.NewLine}" +
               $"Chapter Four: {_chapterFourScore}/25 ({chapterFourStatus})";
#else
        return $"Total score: {_chapterOneScore + _chapterTwoScore + _chapterThreeScore + _chapterFourScore}/100";
#endif
    }

    public static void CompleteChapterTwo()
    {
        if (_chapterTwoComplete)
            return;

        _chapterTwoComplete = true;
        _bartholomewLocation?.RemoveItem("Bartholomew");
        _bartholomewLocation = null;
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

            if (GameClock.IsTooDarkOutside && !_bombPlanted && IsOutdoors(newLocation.LocationType))
            {
                TypeWriteLine("It is too dark to see your way outside. Wait until morning.");
                return false;
            }

            if (newLocation.LocationType == LocationType.UnderwaterCave &&
                !Inventory.HasItem("Diving Kit"))
            {
                TypeWriteLine("You need the diving kit before you can enter the underwater cave.");
                return false;
            }

            var previousLocation = _currentLocation;
            _currentLocation = newLocation;
            var patMoved = MovePatWithPlayer(previousLocation, newLocation);
            _currentLocation.DescribeLocation();
            if (patMoved)
                TypeWriteLine("Pat follows you.");
        }
        
        return true;
    }

    private static bool IsOutdoors(LocationType locationType) => locationType is
        LocationType.Outside or LocationType.Garden or LocationType.Dunes or LocationType.Beach or
        LocationType.Tideline or LocationType.WdFence or LocationType.Waterline or LocationType.Quay;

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

    internal static void MovePackedSuitcaseToLivingRoom(Item suitcase)
    {
        var livingRoom = _livingRoom ??
                         throw new InvalidOperationException("The living room has not been initialized.");
        var currentLocation = GetCurrentLocation() ??
                              throw new InvalidOperationException("There is no current location.");

        if (currentLocation.LocationType != LocationType.HouseBedroom)
            throw new InvalidOperationException("The suitcase can only be packed in the bedroom.");

        var packedSuitcase = currentLocation.RemoveItem(suitcase.Name) ??
                             throw new InvalidOperationException("The suitcase is not in the bedroom.");
        livingRoom.AddItem(packedSuitcase);
    }
    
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

    public static bool IsChapterFourStarted => _chapterFourStarted;
    public static bool IsGameEnded => _gameEnded;
    public static bool IsBombPlanted => _bombPlanted;
    public static bool IsSprayPlanReady => _sprayPlanReady;
    public static bool HasParaquatPlan => _paraquatAvailableAtArrival;

    public static void StartGrisedaleCountdown()
    {
        if (!_chapterThreeStarted || _grisedaleDeadline.HasValue)
            return;

        _grisedaleDeadline = GameClock.CurrentTime.AddDays(3);
    }

    public static void CheckGrisedaleDeadline()
    {
        if (_gameEnded || _grisedaleArrived || !_grisedaleDeadline.HasValue ||
            GameClock.CurrentTime < _grisedaleDeadline.Value)
            return;

        _grisedaleArrived = true;
        _chapterThreeComplete = true;
        TypeWriteLine($"Chapter Three score: {_chapterThreeScore}/25.");

        if (!CharacterKnowledge.HasDiscovered(KnowledgeType.ReadCrabBook) ||
            !CharacterKnowledge.HasDiscovered(KnowledgeType.ExaminedCrabTracks) ||
            !CharacterKnowledge.HasDiscovered(KnowledgeType.ExaminedCaveAftermath))
        {
            _gameEnded = true;
            Story.GameOverSourceNotFound();
            return;
        }

        BeginChapterFour();
    }

    private static void BeginChapterFour()
    {
        if (_chapterFourStarted || _hotelLounge == null || _waterline == null ||
            _underwaterCave == null || _commander == null)
            return;

        _chapterFourStarted = true;
        TypeWriteLine("\nChapter Three ends. Chapter Four begins.");
        _paraquatAvailableAtArrival = CharacterKnowledge.HasDiscovered(KnowledgeType.KnowsParaquat);
        Inventory.AddItem(new DivingKit());
        Inventory.AddItem(new ExplosiveCharge());
        _hotelLounge.AddItem(_commander);
        _waterline.AddExit("down", _underwaterCave);
        _underwaterCave.AddExit("up", _waterline);
        _currentLocation = _hotelLounge;

        AwardChapterPoints("grisedale-arrives", 3);
        TypeWriteLine("Commander Grisedale has arrived. He issues you a diving kit and an explosive charge, and asks you to find the source of the crabs before nightfall.");
        _currentLocation.DescribeLocation();
    }

    public static void StartNightAttack()
    {
        if (!_chapterFourStarted || _bombPlanted || _hotelLounge == null || _currentLocation == null)
            return;

        _bombPlanted = true;
        Inventory.RemoveItem("Explosive Charge");
        GameClock.Advance(TimeSpan.FromHours(10));
        _currentLocation = _hotelLounge;
        TypeWriteLine("You surface at the quay. Grisedale is waiting at the hotel lounge as the first reports of movement reach the village.");
        _currentLocation.DescribeLocation();
    }

    public static void PrepareSprayRun()
    {
        if (!_bombPlanted || _quay == null || _villageShop == null || _sprayPlanReady)
            return;

        _sprayPlanReady = true;
        _villageShop.AddExit("south", _quay);
        _quay.AddExit("north", _villageShop);
        _quay.AddItem(new CropSprayer());
        TypeWriteLine("The crop-sprayer is ready at the quay. Go there and use it to start the run.");
    }

    public static void MarkCoastOverrunPending() => _coastOverrunPending = true;

    public static void EndGame()
    {
        _gameEnded = true;
    }
}