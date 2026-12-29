using NightOfTheCrabs.Inventory.Items;
using NightOfTheCrabs.Inventory.Items.House.Bedroom;
using NightOfTheCrabs.World.House;
using HouseTelephone = NightOfTheCrabs.Inventory.Items.House.LivingRoom.Telephone;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;
namespace NightOfTheCrabs;

public enum CommandType
{
    Exit,
    Take,
    Drop,
    Move,
    Use,
    Answer,
    Pack,
    Examine,
    ExamineItem,
    Inventory,
    ReadItem,
    DrinkItem,
    EatItem,
    FollowPat,
    LeavePat,
    TalkToItem,
    TellTruth,
    TellLie,
    WalkAlongBeach,
    BeginChapterThree,
    Score,
    Unknown
}

public class CommandHandler
{
    private readonly string[] _direction;

    public bool DidSleepThisTurn { get; private set; }
    public bool ConsumesTurn { get; private set; }

    private static readonly Dictionary<string, CommandType> Commands = new(StringComparer.OrdinalIgnoreCase)
    {
        // Single word commands
        { "quit", CommandType.Exit },
        { "exit", CommandType.Exit },
        { "inventory", CommandType.Inventory },
        { "inv", CommandType.Inventory },
        { "i", CommandType.Inventory },
        { "list", CommandType.Inventory },
        { "score", CommandType.Score },
        { "tell truth", CommandType.TellTruth },
        { "tell lie", CommandType.TellLie },
        { "walk along beach", CommandType.WalkAlongBeach },
        { "walk along the beach", CommandType.WalkAlongBeach },
        { "walk the beach", CommandType.WalkAlongBeach },
        { "stroll along the beach", CommandType.WalkAlongBeach },
        { "sleep", CommandType.BeginChapterThree },
        { "wait until morning", CommandType.BeginChapterThree }
    };

    private static readonly Dictionary<string, CommandType> PrefixCommands = new(StringComparer.OrdinalIgnoreCase)
    {
        { "take", CommandType.Take },
        { "pick up", CommandType.Take },
        { "drop", CommandType.Drop },
        { "put down", CommandType.Drop },
        { "use", CommandType.Use },
        { "answer", CommandType.Answer },
        { "pack", CommandType.Pack },
        { "examine", CommandType.ExamineItem },
        { "look", CommandType.ExamineItem },
        { "read", CommandType.ReadItem },
        { "drink", CommandType.DrinkItem },
        { "eat", CommandType.EatItem },
        { "talk", CommandType.TalkToItem },
        { "tell", CommandType.TalkToItem },
        { "ask", CommandType.TalkToItem },
        { "pat follow", CommandType.FollowPat },
        { "pat stay", CommandType.LeavePat }
    };

    private static readonly string[] MovementPrefixes = ["go", "move", "run", "travel", "head"];

    public CommandHandler(string[] direction)
    {
        //_inv = inv;
        _direction = direction;
    }

    public void HandleCommand(string userAction)
    {
        DidSleepThisTurn = false;
        ConsumesTurn = true;
        var normalizedInput = userAction.ToLower().Trim();
        if (IsGameEnded && normalizedInput is not ("quit" or "exit" or "score"))
        {
            TypeWriteLine("The story has ended.");
            return;
        }

        if (IsChapterTwoComplete && !IsChapterThreeStarted &&
            normalizedInput is not ("quit" or "exit" or "score" or "sleep" or "wait until morning"))
        {
            TypeWriteLine("Chapter Two has ended.");
            return;
        }

        if (HandleTravelConfirmation(normalizedInput))
            return;

#if DEBUG
        if (normalizedInput.Equals("cl"))
        {
            TypeWriteLine(GetCurrentLocationDebug());
            return;
        }
#endif
        var (commandType, remainingText) = DetermineCommandTypeAndRemainingText(normalizedInput);
        ConsumesTurn = commandType is not (CommandType.Inventory or CommandType.Score);

        switch (commandType)
        {
            case CommandType.Exit:
                HandleExit();
                break;
            case CommandType.Take:
                HandleItemAction(remainingText, TakeItem, "take");
                break;
            case CommandType.Drop:
                HandleItemAction(remainingText, DropItem, "drop");
                break;
            case CommandType.Move:
                HandleMoveCommand(normalizedInput);
                break;
            case CommandType.Use:
                HandleItemAction(remainingText, UseItem, "use");
                break;
            case CommandType.Answer:
                HandleItemAction(remainingText, AnswerItem, "answer");
                break;
            case CommandType.Pack:
                HandleItemAction(remainingText, PackItem, "pack");
                break;
            case CommandType.Examine:
                DescribeCurrentLocation(forceFullDescription: true);
                break;
            case CommandType.ExamineItem:
                HandleItemAction(remainingText,
                    item => TypeWriteLine(item?.Examine() ?? "I found no item to examine."),
                    "examine");
                break;
            case CommandType.ReadItem:
                HandleItemAction(remainingText, ReadItem, "read");
                break;
            case CommandType.DrinkItem:
                HandleItemAction(remainingText, DrinkItem, "drink");
                break;
            case CommandType.EatItem:
                HandleItemAction(remainingText, EatItem, "eat");
                break;
            case CommandType.FollowPat:
                FollowPat();
                break;
            case CommandType.LeavePat:
                LeavePatHere();
                break;
            case CommandType.TalkToItem:
                var target = remainingText.Equals("attack", StringComparison.OrdinalIgnoreCase)
                    ? "pat"
                    : remainingText;
                var aboutIndex = target.IndexOf(" about ", StringComparison.OrdinalIgnoreCase);
                if (aboutIndex >= 0)
                    target = target[..aboutIndex].Trim();
                HandleItemAction(target, UseItem, "talk to");
                break;
            case CommandType.TellTruth:
                RespondToInterrogation(toldTruth: true);
                break;
            case CommandType.TellLie:
                RespondToInterrogation(toldTruth: false);
                break;
            case CommandType.WalkAlongBeach:
                WalkAlongBeach();
                break;
            case CommandType.BeginChapterThree:
                DidSleepThisTurn = BeginChapterThree();
                break;
            case CommandType.Score:
                TypeWriteLine(GetScoreSummary());
                break;
            case CommandType.Inventory:
                GetInventory().ListItems();
                break;
            case CommandType.Unknown:
            default:
                TypeWriteLine("I'm sorry, I didn't understand that.");
                break;
        }
    }

    private (CommandType type, string remainingText) DetermineCommandTypeAndRemainingText(string input)
    {
        if (Commands.TryGetValue(input, out var commandType))
            return (commandType, string.Empty);
        
        if (input.StartsWith("look around") 
            || input.StartsWith("examine room")
            || input.StartsWith("examine area")
            || input.StartsWith("examine location")
            || input.Equals("look")
            || input.Equals("examine")
            || input.Equals("search"))
            return (CommandType.Examine, string.Empty);

        foreach (var (prefix, type) in PrefixCommands)
        {
            if (input.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return (type, input[prefix.Length..].Trim());
        }

        if (MovementPrefixes.Any(prefix => input.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            || _direction.Contains(input))
            return (CommandType.Move, input);

        return (CommandType.Unknown, input);
    }
    
    private void HandleItemAction(string itemName, Action<Item?> action, string actionName)
    {
        if (string.IsNullOrWhiteSpace(itemName))
        {
            TypeWriteLine($"I don't know what to {actionName}.");
            return;
        }
        action(GetItem(itemName));
    }

    private static void HandleExit()
    {
        RequestExit();
    }

    private void HandleMoveCommand(string input)
    {
        if (MovementPrefixes.Any(cmd => input.StartsWith(cmd, StringComparison.OrdinalIgnoreCase)))
        {
            var destination = input.Split(' ', 2)[1];
            if (TryTravelTo(destination))
                return;

            if (_direction.Contains(destination, StringComparer.OrdinalIgnoreCase))
                TryMove(destination);
            return;
        }

        if (_direction.Contains(input, StringComparer.OrdinalIgnoreCase))
        {
            TryMove(input);
            return;
        }

        if (TryTravelTo(input))
            return;
    }
    /* special item handlers */
    private void TakeItem(Item? item)
    {
        TryTakeItem(item);
    }

    private bool TryTakeItem(Item? item)
    {
        if (item == null)
        {
            TypeWriteLine("That item doesn't exist.");
            return false;
        }

        var currentLocation = GetCurrentLocation();
        if (currentLocation == null || !currentLocation.HasItem(item.Name))
        {
            TypeWriteLine($"There is no {item.Name} here to take.");
            return false;
        }

        if (item is HouseTelephone telephone && currentLocation.LocationType == LocationType.House &&
            IsGrisedaleCallRinging)
        {
            TypeWriteLine(telephone.Answer());
            return true;
        }

        if (!item.CanBePickedUp)
        {
            var reason = item.GetCantPickUpReason();

            if (!string.IsNullOrEmpty(reason)) // we can pick it up after all
            {
                TypeWriteLine(reason);
                return false;
            }
        }

        if (currentLocation.RemoveItem(item.Name) is { } removedItem && GetInventory().AddItem(removedItem))
        {
            item.OnPickUp();
            AwardPickupPoints(item);
            TypeWriteLine($"You pick up the {item.Name}.");
            return true;
        }

        TypeWriteLine($"You couldn't pick up the {item.Name}.");
        return false;
    }

    private static void AwardPickupPoints(Item item)
    {
        var points = item.Name switch
        {
            "Pipe" or "Tobacco" => 3,
            "Camera" or "Binoculars" => 2,
            "Knife" or "Coffee Cup" => 1,
            _ => 0
        };

        AwardChapterPoints($"pickup:{item.Name}", points);
    }

    private void DropItem(Item? item)
    {
        if (item == null)
        {
            TypeWriteLine("That item doesn't exist.");
            return;
        }

        var currentLocation = GetCurrentLocation();
        if (currentLocation == null)
        {
            TypeWriteLine("Something went wrong with the current location.");
            return;
        }

        if (!GetInventory().HasItem(item.Name))
        {
            TypeWriteLine($"You don't have {item.Name} to drop.");
            return;
        }

        if (GetInventory().RemoveItem(item.Name))
        {
            item.OnDrop();
            currentLocation.AddItem(item);
            TypeWriteLine(currentLocation.GetDropDescription(item.Name));
            return;
        }

        TypeWriteLine($"Failed to drop the {item.Name}.");
    }

    private Item? GetItem(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName)) 
            return null;

        return GetInventory().GetItem(itemName) ?? GetCurrentLocation()?.GetItem(itemName);
    }

    private void UseItem(Item? item)
    {
        if (item == null)
        {
            TypeWriteLine("That item doesn't exist.");
            return;
        }

        var locationHasItem = GetCurrentLocation()?.HasItem(item.Name) ?? false;

        if (!GetInventory().HasItem(item.Name) && !locationHasItem)
        {
            TypeWriteLine($"You don't have a/the {item.Name} and you can't find it here.");
            return;
        }

        if (GetCurrentLocation() is { } currentLocation && !item.IsAllowedAt(currentLocation.LocationType))
        {
            TypeWriteLine($"You can't use the {item.Name} here.");
            return;
        }

        TypeWriteLine(item.Use());
    }

    private void AnswerItem(Item? item)
    {
        if (item is HouseTelephone telephone && GetCurrentLocation()?.LocationType == LocationType.House)
        {
            TypeWriteLine(telephone.Answer());
            return;
        }

        TypeWriteLine(item == null ? "That item doesn't exist." : "There is no call to answer on that item.");
    }

    private void PackItem(Item? item)
    {
        if (item is Suitcase suitcase)
        {
            TypeWriteLine(suitcase.Pack());
            return;
        }

        TypeWriteLine(item == null ? "That item doesn't exist." : $"You can't pack the {item.Name}.");
    }

    private void ReadItem(Item? item)
    {
        if (item == null)
        {
            TypeWriteLine("I found no item to read.");
            return;
        }

        if (GetCurrentLocation() is { } currentLocation && !item.IsAllowedAt(currentLocation.LocationType))
        {
            TypeWriteLine($"You can't read the {item.Name} here.");
            return;
        }

        TypeWriteLine(item.Read());
    }

    private void DrinkItem(Item? item)
    {
        if (item == null)
        {
            TypeWriteLine("That item doesn't exist.");
            return;
        }

        var locationHasItem = GetCurrentLocation()?.HasItem(item.Name) ?? false;
        if (!GetInventory().HasItem(item.Name) && !locationHasItem)
        {
            TypeWriteLine($"You don't have a/the {item.Name} and you can't find it here.");
            return;
        }

        TypeWriteLine(item.Drink());
    }

    private void EatItem(Item? item)
    {
        if (item == null)
        {
            TypeWriteLine("That item doesn't exist.");
            return;
        }

        if (!item.CanBeEaten)
        {
            TypeWriteLine(item.Eat());
            return;
        }

        var locationHasItem = GetCurrentLocation()?.HasItem(item.Name) ?? false;
        if (locationHasItem)
        {
            if (!TryTakeItem(item))
                return;
        }
        else if (!GetInventory().HasItem(item.Name))
        {
            TypeWriteLine($"You don't have a/the {item.Name} and you can't find it here.");
            return;
        }

        TypeWriteLine(item.Eat());
    }
}