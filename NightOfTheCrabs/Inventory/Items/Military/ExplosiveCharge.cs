using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Military;

public class ExplosiveCharge : Item
{
    public ExplosiveCharge()
        : base("Explosive Charge", "A flat disc of high explosive with a rubber suction pad and a fuse, built to cling to steel or stone. The military's parting gift.",
            alternateNames: ["charge", "bomb", "explosive", "limpet"])
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        var locationType = GetCurrentLocation()?.LocationType;

        if (locationType == LocationType.UnderwaterCave)
        {
            if (IsBombPlanted)
                return "The charge has already been planted and detonated.";

            var result = Story.PlantTheBomb();
            StartNightAttack();
            return result;
        }

        if (locationType == LocationType.Underwater)
            return "Not here. The charge goes against the rock of the cave itself, at the narrowest point of the tunnel, or it is wasted.";

        return "Detonating a disc of high explosive in a guesthouse is the sort of thing Grisedale would remember.";
    }
}
