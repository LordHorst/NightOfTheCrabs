using NightOfTheCrabs.Inventory.Items;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World;

public abstract class Location
{
    private string Name { get; }
    private string Description { get; }
    public WorldLocationType WorldLocationType { get; set; }
    public LocationType LocationType { get; }
    /// <summary>
    /// DO NOT use this outside of this class!
    /// Using Items.Add in a Location class will break the game!
    /// </summary>
    private readonly List<Item>? Items;
    private readonly Dictionary<string, Location?> _exits;
    private readonly Dictionary<string, string> _exitDescriptions = [];
    private readonly Dictionary<string, Action> _exitActions = [];
    private bool _hasBeenVisited;

    protected Location(string name, string description, WorldLocationType worldLocationType, LocationType locationType)
    {
        Name = name;
        Description = description;
        WorldLocationType = worldLocationType;
        LocationType = locationType;
        Items = [];
        _exits = new Dictionary<string, Location?>();
        _hasBeenVisited = false; // Initialize as not visited
        // ReSharper disable once VirtualMemberCallInConstructor
        InitializeItems(); // Called during construction
    }

    // Abstract method that derived classes must implement to set up their initial items
    protected abstract void InitializeItems();

    public void AddExit(string direction, Location? destination)
    {
        var normalizedDirection = direction.ToLowerInvariant();
        _exits[normalizedDirection] = destination;

        if (destination == null)
            _exitDescriptions.Remove(normalizedDirection);
        else
            _exitDescriptions[normalizedDirection] = destination.Name;
    }

    public void AddTriggeredExit(string direction, Action action, string destinationDescription)
    {
        var normalizedDirection = direction.ToLowerInvariant();
        _exits[normalizedDirection] = null;
        _exitActions[normalizedDirection] = action;
        _exitDescriptions[normalizedDirection] = destinationDescription;
    }

    public bool TryTriggerExit(string direction)
    {
        if (!_exitActions.TryGetValue(direction.ToLowerInvariant(), out var action))
            return false;

        action();
        return true;
    }

    public void AddItem(Item item)
    {
        Items?.Add(item);
    }

    public Item? RemoveItem(string itemName)
    {
        var item = Items?.FirstOrDefault(i => i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
        if (item != null)
            Items?.Remove(item);

        return item;
    }

    public bool HasItem(string itemName)
    {
        return Items != null && Items.Any(i => i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
    }

    public Location? GetExit(string direction)
    {
        return _exits.GetValueOrDefault(direction.ToLowerInvariant());
    }

    public void DescribeLocation(bool forceFullDescription = false)
    {
        TypeWriteLine($"\n{Name}");
        if (!_hasBeenVisited || forceFullDescription)
        {
            TypeWriteLine(Description);
            _hasBeenVisited = true;
        }
        
        if (Items?.Count != 0)
        {
            TypeWriteLine("\nYou can see:");
            if (Items != null)
                foreach (var item in Items.ToList())
                {
                    var locDesc = item.GetLocationDescription(LocationType);
                    if (!string.IsNullOrWhiteSpace(locDesc))
                        TypeWriteLine($"- {locDesc}");
                }
        }

        if (_exits.Count != 0)
        {
            TypeWriteLine("\nExits:");
            foreach (var exit in _exits)
            {
                var description = _exitDescriptions.GetValueOrDefault(exit.Key);
                TypeWriteLine(description == null
                    ? $"- {exit.Key}"
                    : $"- {exit.Key} ({description})");
            }
        }
    }

    public virtual string GetDropDescription(string itemName)
    {
        return LocationType switch
        {
            LocationType.Kitchen => $"You put the {itemName} on the kitchen counter",
            LocationType.House => $"You put the {itemName} on the table",
            LocationType.Garden => $"You put the {itemName} on the garden bench",
            LocationType.Outside => $"You put the {itemName} on the ground",
            LocationType.Underwater or LocationType.UnderwaterCave => $"You release the {itemName} into the water",
            _ => $"You drop the {itemName}"
        };
    }

    public Item? GetItem(string possItem)
    {
        if (Items != null)
        {
            var itemPresent =
                Items.FirstOrDefault(i => i.Name.Equals(possItem, StringComparison.OrdinalIgnoreCase)
                                          || i.AlternateNames != null
                                          && i.AlternateNames.Contains(possItem)
                );
            return itemPresent ?? null;
        }
        return null;
    }

    public List<Item>? GetItem()
    {
        return Items;
    }
}