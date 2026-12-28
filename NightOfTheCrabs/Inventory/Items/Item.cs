using NightOfTheCrabs.World;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items;

public class Item
{
    public string Name { get; }
    public string[]? AlternateNames { get; }
    public string Description { get; protected set; }
    public bool CanBePickedUp { get; protected set; }
    internal bool CanBeUsed { get; init; }
    public bool CanBeRead { get; protected set; }
    public bool CanBeDrunk { get; protected set; }
    public bool CanBeEaten { get; protected set; }
    protected List<LocationType> AllowedLocations { get; } = [];
    protected List<LocationType> DisallowedLocations { get; } = [];
    internal bool RemoveAfterUse { get; init; }
    private KnowledgeType? AssociatedKnowledge { get; }
    private string? CantPickupMessage { get; }

    protected Item(string name,
        string description,
        string[]? alternateNames = null,
        bool canBePickedUp = true,
        bool canBeRead = false,
        KnowledgeType? associatedKnowledge = null,
        string? cantPickupMessage = null,
        bool canBeDrunk = false,
        bool canBeEaten = false)
    {
        Name = name;
        Description = description;
        AlternateNames = alternateNames;
        CanBePickedUp = canBePickedUp;
        CanBeRead = canBeRead;
        CanBeDrunk = canBeDrunk;
        CanBeEaten = canBeEaten;
        AssociatedKnowledge = associatedKnowledge;
        CantPickupMessage = cantPickupMessage;
    }

    protected static bool Init()
    {
        if (GetInventory() == null)
        {
            TypeWriteLine("Error: Inventory not properly initialized");
            return false;
        }

        return true;
    }

    protected bool RemoveFromInventory()
    {
        return GetInventory() != null && GetInventory().RemoveItem(Name);
    }

    public virtual string Examine()
    {
        return Description;
    }

    public virtual string Use()
    {
        var currentLocation = GetCurrentLocation();
        if (currentLocation != null)
        {
            var locationType = currentLocation.LocationType;

            if (!CanBeUsed)
                return $"You can't use the {Name}.";

            if (!IsAllowedAt(locationType))
                return $"You can't use the {Name} here.";
        }

        var result = $"You use the {Name}.";

        if (RemoveAfterUse)
        {
            RemoveFromInventory();
        }

        return result;
    }

    public virtual string Read()
    {
        var currentLocation = GetCurrentLocation();
        if (currentLocation != null)
        {
            var locationType = currentLocation.LocationType;

            if (!CanBeRead)
                return $"You can't read the {Name}.";

            if (!IsAllowedAt(locationType))
                return $"You can't red the {Name} here.";
        }

        var result = $"You use the {Name}.";
        
        return result;
    }

    public virtual string Drink()
    {
        return CanBeDrunk ? $"You drink the {Name}." : "You can't drink that";
    }

    public virtual string Eat()
    {
        return CanBeEaten ? $"You eat the {Name}." : "You can't eat that";
    }

    protected void SetAllowedLocations(params LocationType[] locations)
    {
        AllowedLocations.Clear();
        AllowedLocations.AddRange(locations);
    }

    protected void SetDisallowedLocations(params LocationType[] locations)
    {
        DisallowedLocations.Clear();
        DisallowedLocations.AddRange(locations);
    }

    internal bool IsAllowedAt(LocationType locationType)
    {
        var underwaterCaveCountsAsUnderwater = locationType == LocationType.UnderwaterCave;
        if (DisallowedLocations.Contains(locationType) ||
            underwaterCaveCountsAsUnderwater && DisallowedLocations.Contains(LocationType.Underwater))
            return false;

        return AllowedLocations.Count == 0 || AllowedLocations.Contains(locationType) ||
               underwaterCaveCountsAsUnderwater && AllowedLocations.Contains(LocationType.Underwater);
    }

    public virtual string GetLocationDescription(LocationType locationType)
    {
        // Default implementation just returns the item name
        return Name;
    }

    public virtual string GetCantPickUpReason()
    {
        return CanBePickedUp ? string.Empty : CantPickupMessage ?? $"The {Name} is too heavy to carry.";
    }

    public virtual void OnPickUp()
    {
        if (AssociatedKnowledge.HasValue && GetCharacterKnowledge() != null)
        {
            GetCharacterKnowledge().Discover(AssociatedKnowledge.Value);
        }
    }

    public void OnDrop()
    {
        if (AssociatedKnowledge.HasValue && GetCharacterKnowledge() != null)
        {
            GetCharacterKnowledge().Lost(AssociatedKnowledge.Value);
        }
    }
}