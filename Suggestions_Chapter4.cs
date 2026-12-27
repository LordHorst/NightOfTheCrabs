// =====================================================================
// ENUM ADDITIONS - add these values to your existing enums in World.cs
// =====================================================================

// LocationType:
//     VillageShop, UnderwaterCave
//
// KnowledgeType:
//     KnowsParaquat       (found via the weedkiller hint items)
//
// NOTE for the engine: treat UnderwaterCave as "underwater" for item
// restrictions (items with SetDisallowedLocations(LocationType.Underwater)
// should also be blocked there), otherwise tweak those items to list
// UnderwaterCave explicitly.

// =====================================================================
// STORY ADDITIONS - paste these methods into your existing Story class.
// =====================================================================

// File: Story.cs (add inside the existing Story class)

using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

public static class Story
{
    // Cliff plants the charge in the crab caves. The caves collapse -
    // and that same night the crabs reappear: they had a second way out.
    // Trigger: ExplosiveCharge.Use() while in the UnderwaterCave.
    internal static string PlantTheBomb()
    {
        TypeWriteLine(@"
The water closes over your head, and the world becomes a cold green room with one lamp for a sun.
You follow the base of the cliff until the black doorway of the big cave opens out of the rock. Your beam slides across pale stone and ribbon weed, across the marks your own last visit left in the silt. No movement. No eyes. Whatever sleeps, sleeps deep inside.
The charge is a flat disc of high explosive with a rubber pad on its face, twice the size of your fist and ugly with purpose. You press it to the rock at the narrowest point of the tunnel, hold it until the suction takes, and check the fuse with fingers that are steadier than you have any right to expect.
Then you swim, and you do not look back.
The shockwave meets you halfway up, a soft, enormous shove that flutters your ribs and fills the water with a single deep, felt-more-than-heard boom. When you break the surface, Pat is the first thing you see, and the relief on her face is worth the whole cold swim.
Grisedale's men confirm it by teatime, almost apologetically: the roof of the tunnel has come down, the outer cave with it. The caverns are sealed under a hillside of rock. 'Nothing could get out of those caves now,' the engineer says, and everyone nods, and Mrs Jones opens a second pot of tea, and for one whole evening the coast dares to feel safe.
It is almost full dark when the shouting starts.
Shapes are moving in the streets of the village. Big ones. They did not stay buried, because they never had to: somewhere beyond the big cave there was another tunnel, leading up and inland, and no one knew it was there. The things you buried are out in the open, and they are between the town and the sea.
The last battle for the coast has begun.");

        // TODO (engine):
        //   - Discover(KnowledgeType.HasPlantedBomb) if you track it.
        //   - Move the player to a night-time Llanbedr location where
        //     Commander Grisingdale waits (see his Use() branch below).

        return "";
    }

    // Cliff confronts Grisedale with the paraquat idea. Requires
    // KnowledgeType.KnowsParaquat, otherwise use GrisingdaleDespair().
    internal static string GrisingdaleParaquatPlan()
    {
        TypeWriteLine(@"
Grisedale looks like a man who has been reading the same report for an hour and is now reading it again. 'Tanks are useless. Mortars are useless. A man at the Ministry used the words "nuclear option" to me on the telephone, and I am not sure he was joking.'
'There is something,' you say. 'It has been sitting in front of us the whole time. In a shed. On a label.'
He looks up.
'Paraquat,' you say. 'Weedkiller. Every farm shop on this coast sells it. Read the back of a tin: poisonous to all life, absorbed straight through the skin, no antidote. These creatures breathe through gills, Commander - fine membranes, made for exchanging what the water carries. If the water carries paraquat, they will take it in the same way. Spray them with it and you are not fighting their shell any more. You are fighting their lungs.'
Grisedale is very still for a moment. Then he is on his feet and reaching for the telephone, and the man who answers at the county Farm Supplies is treated to the most polite burst of urgency you have ever heard.
'How soon can you have it down here? Today? Excellent. Yes - the sprayers as well. And whoever can fit a crop-spray rig to an aircraft. Thank you.' He puts the receiver down like a man laying down cards he knows will win. 'Well, Professor. Let us go and do some gardening.'");

        // TODO (engine): advance time / place the aircraft at the quay,
        // then let the player start the spray run (see SprayOperation).

        return "";
    }

    // Grisedale has nothing without the paraquat idea.
    internal static string GrisingdaleDespair()
    {
        TypeWriteLine(@"
Grisedale spreads his hands, and there is nothing in them. 'I have telephoned everyone there is to telephone. Guns, mines, fire - we have tried all of it, and all of it bounces off. Unless something occurs to you that has not occurred to me, Professor, all we can do is hold the line as long as we can and pray the sea takes them back.'
Outside, the night is full of engine noise and worse than engine noise.");
        return "";
    }

    // The spray run and the happy ending. Trigger: the player boards /
    // starts the aircraft after GrisingdaleParaquatPlan().
    internal static string SprayOperation()
    {
        TypeWriteLine(@"
The aircraft is an agricultural crop-sprayer, patched and practical, with cannisters of paraquat lashed down behind the seats and a rig that still smells of its last job on somebody's turnips. Pat is not allowed to come, and says so at length.
Then you are low over the coast, low enough to count the chimneys, and the great crabs are below you like a spilt cargo of boulders, pushing into the town.
'Spray!' you shout, and the nozzle opens.
A fine film drifts down, hanging in the air like the ghost of a fog. It settles on shells and legs and eyestalks, and the effect is nothing like gunfire. Nothing like fire. The creatures simply begin to falter, as if the evening had turned poisoned, as if the world itself had been salted. They turn. All of them, in one slow, shuddering collective decision, they turn towards the sea.
The strangest retreat in the history of warfare: a clicking, shambling tide going back down the way it came, the aircraft pacing it, spraying all the while, until the foremost waders are knee-deep, then chest-deep, then gone, and the water off Shell Island is quieter than it has been all summer.
What the paraquat does not finish, the sea finishes for them. By the next tide the great shapes are washing up along the sands, empty of menace at last, and the boys from the Ministry collect specimens with tongs and wheelbarrows and expressions of profound professional satisfaction.
In the evening there is tea at Mrs Jones's, and Grisedale permits himself one cigar, and Pat laughs at something you say, the first proper laugh since the lantern went out.
The accounts will be written by other people. Yours is shorter, and true: the answer was never going to come out of an armoury. It was sitting in a shed on a label, the whole time.

                *  *  *

                    T H E   E N D");

        // TODO (engine): return to the title screen, offer a restart,
        // and roll credits if you have them.

        return "";
    }

    // The bad ending: the coast is overrun. The fate of Pat and Cliff
    // remains deliberately uncertain.
    internal static string CoastOverrunEnding()
    {
        TypeWriteLine(@"
The line breaks at dawn.
It breaks the way a sea-wall breaks, not all at once but everywhere at once, and after that there is no more line, only the road inland and the crowd upon it and the sound behind it that no one who heard it has ever managed to describe correctly.
Tanks go the way of the bathing huts. The artillery does what artillery does, and the tide of shells moves nothing that the tide of legs cannot climb over. Somewhere in the confusion of that morning there is a moment when you have Pat's hand in yours, and a moment after when the crowd surges, and it is not afterwards possible to say which things were lost on which side of it.
The evacuation worked to the west and failed to the north. The maps were redrawn a second time that year, and the guidebooks gave up on the bay entirely.
Whether Cliff Davenport and Pat Benson made the hills that night, no record tells. Some who came out said they saw a tall man and a red-haired woman helping an injured soldier onto a lorry, and some said nothing of the kind. The sea was asked, and kept its opinion.

                *  *  *

                THE COAST WAS LOST

                    G A M E   O V E R");

        // TODO (engine): return to the title screen or offer a restart.

        return "";
    }
}

// =====================================================================
// LOCATIONS
// =====================================================================

// ---------------------------------------------------------------------
// File: World/Llanbedr/VillageShop.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.Llanbedr;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.Llanbedr;

public class VillageShop() : Location("Village Shop",
    @"
The village shop smells of paraffin, WD, and bacon. Shelves of tinned goods crowd one wall, a rack of postcards and badly printed guidebooks another, and somewhere behind the counter there is always a kettle not far from boiling.
Among the seed packets and fly-papers, agricultural supplies jostle for space: rat poison, sheep dip, and, in its familiar yellow tin, the coast's answer to every weed that ever dared a garden path.",
    WorldLocationType.Llanbedr,
    LocationType.VillageShop)
{
    protected override void InitializeItems()
    {
        AddItem(new WeedkillerCan());
        AddItem(new Shopkeeper());
    }
}

// ---------------------------------------------------------------------
// File: World/ShellIsland/UnderwaterCave.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.Military;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

// Reached during the dive (chapter 4). Treat as underwater for item
// restrictions. The ExplosiveCharge is the only thing that matters here.
public class UnderwaterCave() : Location("Underwater Cave",
    @"
The cave mouth opens at the base of the low cliff: a black doorway in the rock, wide enough for a bus and breathing cold water out at you like a held sigh. Your lamp beam slides over pale stone and ribbon weed, and the sound of the sea falls away behind you into a vast, echoing stillness.
This is where they sleep. Every instinct you own is telling you so, and every instinct you own is begging you to leave.",
    WorldLocationType.ShellIsland,
    LocationType.UnderwaterCave)
{
    protected override void InitializeItems()
    {
        // The charge is carried in the player's inventory; nothing lives
        // here except the player's nerves.
    }
}

// =====================================================================
// ITEMS
// =====================================================================

// ---------------------------------------------------------------------
// File: Inventory/Items/House/Garden/WeedkillerCan.cs
// ---------------------------------------------------------------------
// The paraquat hint. Add one instance to the Garden (or Laboratory) in
// London for chapter 1, and another to the VillageShop for chapter 3.
// The hint must be found by chapter 3 at the latest.

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Garden;

public class WeedkillerCan : Item
{
    public WeedkillerCan()
        : base("Weedkiller", "A tin of 'Unkraut-Ex' weedkiller, its yellow paint chipped and its label half peeled.",
            alternateNames: ["weedkiller can", "unkraut-ex", "tin", "paraquat"],
            cantPickupMessage: "The tin is going nowhere, and neither, at the moment, are you.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        GetCharacterKnowledge()?.Discover(KnowledgeType.KnowsParaquat);
        return "The warnings are still legible: PARAQUAT. EXTREMELY POISONOUS. ABSORBED THROUGH THE SKIN. NO KNOWN ANTIDOTE. You turn the tin over in your hands. It kills everything green down to the root, and it does not need to be swallowed to work - skin and gills and breathing pores are enough. A thought stirs at the back of your mind, small and cold. You write it in the notebook before it can escape: 'If the water can carry it, they will breathe it.'";
    }

    public override string Use()
    {
        return "Spraying the garden is not today's problem. The label, though, is worth reading properly.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Garden => "A yellow tin of 'Unkraut-Ex' weedkiller stands by the shed",
            LocationType.VillageShop => "Yellow tins of 'Unkraut-Ex' line the agricultural shelf",
            _ => "A tin of weedkiller"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/Llanbedr/Shopkeeper.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

// NPC modelled as an item, matching your engine's item-based approach.
public class Shopkeeper : Item
{
    public Shopkeeper()
        : base("Shopkeeper", "A broad, cheerful woman with flour on her apron and opinions on everything.",
            alternateNames: ["shop keeper", "clerk"],
            cantPickupMessage: "The shopkeeper has a rolling pin, and the will to use it.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "She has run this shop since before the war and missed nothing that has happened on this coast since. Ask her the right questions and she will talk all afternoon; the trick is finding the right ones.";
    }

    public override string Use()
    {
        return "'Weedkiller?' She pulls a yellow tin off the agricultural shelf without looking. 'Unkraut-Ex. Kills everything it touches, that stuff. My sister's husband got it on his hands once and was poorly for a week - it goes straight through you, see, no need to drink it at all. There's folk that say the Ministry's been buying up every can in Merioneth this week. Now. What else can I get you?'";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.VillageShop => "The shopkeeper watches you from behind the counter",
            _ => "A shopkeeper"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/Military/ExplosiveCharge.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Military;

public class ExplosiveCharge : Item
{
    public ExplosiveCharge()
        : base("Explosive Charge", "A flat disc of high explosive with a rubber suction pad and a fuse, built to cling to steel or stone. The military's parting gift.",
            alternateNames: ["charge", "bomb", "explosive", "limpet"])
    {
        CanBeUsed = true;
        SetDisallowedLocations(LocationType.Underwater);
        // NOTE: the charge must be USABLE in the UnderwaterCave - make
        // sure the engine does not block it there (see location note).
    }

    public override string Use()
    {
        var locationType = GetCurrentLocation()?.LocationType;

        if (locationType == LocationType.UnderwaterCave)
        {
            return Story.PlantTheBomb();
        }

        if (locationType == LocationType.Underwater)
        {
            return "Not here. The charge goes against the rock of the cave itself, at the narrowest point of the tunnel, or it is wasted.";
        }

        return "Detonating a disc of high explosive in a guesthouse is the sort of thing Grisedale would remember.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelAttic => "The explosive charge lies wrapped in your spare shirt",
            _ => "An explosive charge"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/Military/DivingKit.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Military;

public class DivingKit : Item
{
    public DivingKit()
        : base("Diving Kit", "Aqualung, demand valve, weighted belt, and a diving suit that smells of other men's courage. Army stores issue, hardly used.",
            alternateNames: ["aqualung", "diving suit", "kit", "scuba"])
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        var locationType = GetCurrentLocation()?.LocationType;

        if (locationType == LocationType.Underwater || locationType == LocationType.UnderwaterCave)
        {
            return "The kit is already doing its work: air on demand, one cold breath at a time.";
        }

        return "Strapping on aqualung and weights in a hotel room is a discipline of its own. You check the straps, the valve, and the little reserve lever twice, because the sea forgives nothing and forgets less.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelAttic => "The diving kit hangs from the wardrobe door like a second skin",
            _ => "A diving kit"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/Llanbedr/CommanderGrisingdale.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

// NPC modelled as an item. Place him in the night-time Llanbedr location
// once the Grisedale arrival trigger (still TODO from chapter 3) fires.
// His conversation is the game's final branching point.
public class CommanderGrisingdale : Item
{
    public CommanderGrisingdale()
        : base("Commander Grisedale", "A spare, grey man with the look of someone who has not slept in the same bed twice this month.",
            alternateNames: ["grisedale", "commander", "grizzly"],
            cantPickupMessage: "Grisedale is a Commander of the Royal Navy, not a piece of luggage.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "He arrived a few days ago full of committee doubts, and has since spent one long afternoon watching the Royal Navy fail to dent a crab. Whatever doubts are left, he is keeping them to himself.";
    }

    public override string Use()
    {
        var knowledge = GetCharacterKnowledge();

        if (knowledge != null && knowledge.HasDiscovered(KnowledgeType.KnowsParaquat))
        {
            return Story.GrisingdaleParaquatPlan();
        }

        return Story.GrisingdaleDespair();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelLounge => "Commander Grisedale sits by the window with a cold cup of coffee",
            _ => "Commander Grisedale"
        };
    }
}

// =====================================================================
// WIRING NOTES (not code)
//
// 1. Paraquat hint across the game:
//    - Chapter 1: WeedkillerCan in the Garden (or Laboratory), London.
//    - Chapter 3: WeedkillerCan + Shopkeeper in the VillageShop, plus
//      the shopkeeper's dialogue ("goes straight through you", the
//      Ministry buying up cans). Both Examine() calls discover
//      KnowsParaquat, so either path is enough.
//    - Deadline: add KnowsParaquat to the chapter 3 readiness
//      checklist. If the Grisedale trigger fires without it, the para
//      conversation is unreachable and the game will end badly - which
//      is the intended "too late" consequence.
//
// 2. Chapter 4 flow:
//    Grisedale has arrived (chapter 3 trigger) -> he issues the
//      DivingKit and the ExplosiveCharge (hand-over scene, engine-side).
//    Dive: player reaches the UnderwaterCave with the kit ->
//      ExplosiveCharge.Use() -> Story.PlantTheBomb() -> caves collapse,
//      that night the crabs reappear through the second tunnel and the
//      attack on the town begins.
//    Final branch (CommanderGrisingdale.Use()):
//      - KnowsParaquat found -> Story.GrisingdaleParaquatPlan() ->
//        aircraft ordered -> Story.SprayOperation() -> happy ending.
//      - KnowsParaquat missing -> Story.GrisingdaleDespair() -> when
//        your engine ends the night, Story.CoastOverrunEnding() ->
//        coast lost, fate of Pat and Cliff uncertain, game over.
//
// 3. Register: VillageShop (Llanbedr), UnderwaterCave (ShellIsland).
//    Suggested connections: Llanbedr <-> VillageShop; during the dive
//    the launch/offshore point leads to the UnderwaterCave and back.
//
// 4. Pat appears in the launch/night scenes only through the story
//    text; no romantic content in this adaptation.
// =====================================================================