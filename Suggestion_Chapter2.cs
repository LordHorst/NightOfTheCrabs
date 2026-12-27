// =====================================================================
// ENUM ADDITIONS - add these values to your existing enums in World.cs
// =====================================================================

// LocationType:
//     InterrogationRoom, Cave, Waterline
//
// KnowledgeType (optional, if you want to track the Bradley connection):
//     KnowsBradley

// =====================================================================
// STORY ADDITIONS - paste these methods into your existing Story class.
// All player transfers are marked with TODO comments, because I cannot
// see how your engine moves the player between locations.
// =====================================================================

// File: Story.cs (add inside the existing Story class)

using static NightOfTheCrabs.Output;

public static class Story
{
    // Chapter 1 foreshadowing: Cliff rings Sir Ronald Bradley before he
    // leaves London. Triggered by using the Telephone in the Living Room.
    internal static string BradleyPhoneCall()
    {
        TypeWriteLine(@"
Before you lock up the house, you sit down at the telephone and dial a number you have known for the better part of twenty years.
'Sir Ronald Bradley's office.'
'Tell him it's Cliff Davenport. He'll take the call.'
There is a click, a pause, and then the familiar dry voice: 'Cliff. You sound like a man who hasn't slept.'
You tell him about Ian and Julie. About the car on the island, the empty water, the search that has already gone quiet. He listens without interrupting, the way he learned to listen in rooms where every word was weighed.
'And you're going down there,' he says at last. It is not a question.
'I want to see the place with my own eyes.'
'Then take care. That stretch of coast has more of the War Department on it than most people realise, and they are not patient with nosy civilians.' A pause. 'If any of them take an interest in you, Cliff, use my name. Any checkpoint, any earnest young man with a pistol. My name will open more doors than your professorship will.'
You thank him, and he grunts something dismissive, and the line goes dead.
Whatever is waiting for you on that coast, at least you will not face it entirely alone.");

        // Optional: GetCharacterKnowledge()?.Discover(KnowledgeType.KnowsBradley);

        return "";
    }

    // Interrogation, release, and the automatic return to the guesthouse.
    // Suggested trigger: the player is moved here out of the detention
    // cell after a short delay (your engine decides when), or by an
    // explicit action such as knocking on the cell door.
    internal static string InterrogationAndRelease()
    {
        TypeWriteLine(@"
They come for you in the evening.
The room they take you to is bare: a metal table, a straight-backed chair, a single bulb in a wire cage. The man behind the table is civilian-suited, older than the guards, and patient in a way that is worse than shouting.
The questions are the same in a dozen shapes. Your name. Your profession. Why a professor of botany was lying flat in the long grass with field glasses aimed at a restricted airfield. You tell the truth, which sounds barely better than a lie. He writes nothing down, which you find far more alarming than a notebook would have been.
'This is wasting both our evenings,' you say at last. 'I am here because my nephew and his fiancée vanished off that beach. Now, either you charge me with something, or you ring Sir Ronald Bradley. He is expecting to hear from you.'
The man looks at you for a long moment. Then he rises, straightens his jacket, and leaves the room without a word.
You hear a telephone buzz somewhere down the corridor. Once. Twice. A long silence.
When he comes back, the change in him is precise and complete. 'Sir Ronald confirms your account,' he says, as if reciting from a board. 'The War Department apologises for the inconvenience.' The handcuffs come off, and your wrists ache with the sudden freedom. 'You will speak to no one about what you saw inside this fence.'
'I saw nothing inside your fence,' you say. 'Only the outside of it.'
A jeep takes you back across the island as the light dies over the estuary, and drops you at the gate of Mrs Jones's guesthouse. In the lounge, a woman you have not met looks up from a paperback she is clearly not reading.
Mrs Jones appears behind her, hands wringing. 'Professor! Goodness me, we'd heard the military had taken somebody—'
'I'm back, Mum,' you say. 'And this time I'm staying out of trouble.' You are not at all sure that you mean it.");

        // TODOs for your engine, in this order:
        //   1. Move the player: DetentionCell -> InterrogationRoom
        //   2. Remove the Handcuffs item from the player
        //      (e.g. GetInventory()?.RemoveItem("Handcuffs");)
        //   3. Move the player: ShellIsland -> HotelLounge (Llanbedr),
        //      where Pat Benson waits.

        return "";
    }

    // The chapter's climax: the crabs come ashore, Bartholomew is taken,
    // and Cliff and Pat are left shocked on the beach.
    // Triggered by using / examining the sea from the Waterline at night.
    internal static string CrabLanding()
    {
        TypeWriteLine(@"
The sun drops behind the headland and dusk comes up out of the sea like a slow tide. Pat has gone quiet beside you, her arm through yours, both of you watching the water go from silver to pewter to black.
Then she squeezes your arm. 'Cliff. Look at the sand.'
Not the water. The sand. The wet flats below you are moving. Shapes are rising out of them, dozens of them, then hundreds: crabs, but crabs the size of dogs, their shells dark and glistening, their legs whispering over the sand in a dry, scraping chorus. They pour out of the sea in a silent, scuttling flood, and the beach that held bathers' footprints all afternoon fills with tracks like the ones you photographed at dawn.
'They're coming ashore,' you hear yourself say. 'Good God, they're coming ashore.'
Up the beach, near the cave, a lantern is swinging. Old Bartholomew is out with his sack, stooping over the tideline for whatever the sea has given back tonight. You open your mouth to shout a warning.
What happens next happens too fast to stop and too slow to forget. The lantern swings wildly, once, twice. The old man straightens, turns, and the night swallows his cry whole. Then the lantern is down, and the scrabbling of a thousand legs rolls over the beach like rain.
You are running before you have decided to run, Pat's hand locked in yours, but by the time you reach the cave with its embers still glowing, there is no Bartholomew. There is only his sack, split and empty, and a wide drag-trail of dark marks leading down to the water.
You stand with Pat's shoulders shaking under your hands, both of you staring at the sea. And out on the black water, faint and far, the surface is still moving.

End of Chapter Two.");

        // TODO: if you want to lock the chapter here, disable movement
        // away from the Waterline / Cave until you start Chapter Three.

        return "";
    }
}

// =====================================================================
// LOCATIONS
// =====================================================================

// ---------------------------------------------------------------------
// File: World/ShellIsland/InterrogationRoom.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.WdCompound;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class InterrogationRoom() : Location("Interrogation Room",
    @"
A bare room lit by a single bulb in a wire cage. A metal table stands in the middle, and behind it a chair that is plainly not meant for comfort. A high slit of a window, half filled with wire-reinforced glass, lets in a grey suggestion of the evening.
Your wrists are locked in a pair of handcuffs, and somewhere down the corridor a telephone is silent, for now.",
    WorldLocationType.ShellIsland,
    LocationType.InterrogationRoom)
{
    protected override void InitializeItems()
    {
        AddItem(new Handcuffs());
        AddItem(new UncomfortableChair());
    }
}

// ---------------------------------------------------------------------
// File: World/ShellIsland/Cave.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Cave() : Location("Beach Cave",
    @"
A shallow cave in the low cliff at the far end of the beach, dry and smelling of woodsmoke, salt, and old rope. Someone keeps a home here: a heap of blankets in a corner, a blackened kettle on a spirit stove, and a great pile of flotsam sorted into neat bundles. Bottles by their colour, rope by its thickness, driftwood by its length.
An old man sits by the entrance, a lantern at his feet and a broken sack across his knees, watching the sea with the patience of a man who has watched it all his life.",
    WorldLocationType.ShellIsland,
    LocationType.Cave)
{
    protected override void InitializeItems()
    {
        AddItem(new Bartholomew());
        AddItem(new FlotsamPile());
    }
}

// ---------------------------------------------------------------------
// File: World/ShellIsland/Waterline.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Waterline() : Location("Waterline",
    @"
The tide has turned, and the beach in front of you is emptying of light. The sea lies flat and dark, breathing against the sand with long, slow strokes.
Far out, the surface of the water is moving, though there is no wind to move it. Behind you the dunes have gone black, and the lights of the campsite are small and foolish against the dark.",
    WorldLocationType.ShellIsland,
    LocationType.Waterline)
{
    protected override void InitializeItems()
    {
        AddItem(new NightSea());
    }
}

// =====================================================================
// ITEMS
// =====================================================================

// ---------------------------------------------------------------------
// File: Inventory/Items/House/LivingRoom/Telephone.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.LivingRoom;

public class Telephone : Item
{
    public Telephone()
        : base("Telephone", "The black bakelite telephone on the table by the window.",
            alternateNames: ["phone"],
            cantPickupMessage: "The telephone is tied to the wall, and to an era in which that was simply how telephones worked.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        return Story.BradleyPhoneCall();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.House => "A black telephone stands on the table by the window",
            _ => "A telephone"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/WdCompound/Handcuffs.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

// Worn item: add it to the player when the arrest happens and remove it
// in Story.InterrogationAndRelease() (TODO in that method).
public class Handcuffs : Item
{
    public Handcuffs()
        : base("Handcuffs", "A pair of regulation handcuffs, locked around your wrists.",
            alternateNames: ["cuffs", "manacles"],
            cantPickupMessage: "They are already on your wrists; you cannot very well pick them up.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        return "You give the cuffs an experimental tug. The steel bites and does not yield. You will not be slipping these through sleight of hand.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.InterrogationRoom => "Handcuffs lock your wrists together",
            _ => "A pair of handcuffs"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/WdCompound/UncomfortableChair.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class UncomfortableChair : Item
{
    public UncomfortableChair()
        : base("Interrogation Chair", "A plain wooden chair with a straight back, designed by someone who hates spines.",
            alternateNames: ["chair"],
            cantPickupMessage: "The chair belongs to the War Department, along with everything else in this building.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        return "You shift from one side to the other. The chair disapproves of both.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.InterrogationRoom => "A straight-backed wooden chair waits behind the table",
            _ => "A chair"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/Llanbedr/PatBenson.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

// NPC modelled as an item, matching your engine's item-based approach.
public class PatBenson : Item
{
    public PatBenson()
        : base("Pat Benson", "A woman in her early thirties sitting alone in the lounge with a paperback she is not reading.",
            alternateNames: ["pat", "benson", "woman"],
            cantPickupMessage: "Pat has opinions about being picked up, and none of them are quiet.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "Pat Benson arrived at Mrs Jones's this morning: freshly divorced, she says, and hiding from well-meaning relatives until the dust settles. Sharp-eyed, quick to smile, and plainly glad of someone new to talk to. She reminds you that grief is not the only thing that can make a person leave London in a hurry.";
    }

    public override string Use()
    {
        return "You tell her as much of it as you can put into words: the letter, the empty car, the sea that gives nothing back. She listens without once looking at her book. 'Then show me the beach, Professor,' she says, marking her page with a receipt. 'Before it gets dark. I've had enough of ceilings this year.'";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelLounge => "Pat Benson sits in the armchair by the window",
            _ => "Pat Benson"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/Bartholomew.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

// NPC modelled as an item, matching your engine's item-based approach.
public class Bartholomew : Item
{
    public Bartholomew()
        : base("Bartholomew", "An old man with a white beard and a sack over one shoulder, sorting the sea's leftovers by lamplight.",
            alternateNames: ["old man", "bartholomew"],
            cantPickupMessage: "Bartholomew has opinions about being picked up too, and his are delivered with a boathook.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "Bartholomew lives in the little cave above the tideline and makes his living from what the sea throws back: bottles, rope, brass, driftwood. He has been at it longer than anyone can remember, and he speaks to the sea the way other men speak to a stubborn employer.";
    }

    public override string Use()
    {
        return "'Sea's been wrong this week,' Bartholomew says, not looking up from his sack. 'Things washing up I never seen before. And the gulls won't go near the water of an evening. Birds know things, Professor.' He taps the side of his nose. 'Whatever your business is down here, don't be on the sand after dark.'";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Cave => "Bartholomew sits by the entrance with his lantern",
            _ => "An old man"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/FlotsamPile.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class FlotsamPile : Item
{
    public FlotsamPile()
        : base("Flotsam", "A great pile of flotsam sorted into bundles: bottles by their colour, rope by its thickness, driftwood by its length.",
            alternateNames: ["flotsam pile", "jetsam", "bundles"],
            cantPickupMessage: "The pile is Bartholomew's livelihood. Carrying off an old man's property is beneath you.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "Sorted with a care that would not shame a museum. Among the bottles and rope you notice a child's shoe, a ship's lantern with the glass cracked, and a wooden crate stamped with a foreign port name and a date from before the war.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Cave => "A neatly sorted pile of flotsam fills the back of the cave",
            _ => "A pile of flotsam"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/NightSea.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

// Scripted-event trigger: using or examining the sea from the Waterline
// at night starts the chapter's climax.
public class NightSea : Item
{
    public NightSea()
        : base("Sea", "The sea at nightfall: flat, dark, and breathing against the sand.",
            alternateNames: ["the sea", "water", "ocean", "waves"],
            cantPickupMessage: "You would need a very large bucket.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "The sea has gone dark and oil-smooth. Along the tideline the foam shifts in ways foam should not, and far out the surface seems to be moving against the tide.";
    }

    public override string Use()
    {
        return Story.CrabLanding();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Waterline => "The dark sea breathes against the sand",
            _ => "The sea"
        };
    }
}

// =====================================================================
// WIRING NOTES (not code)
//
// 1. Register the new locations (InterrogationRoom, Cave, Waterline)
//    wherever you register the others.
//
// 2. Suggested connections:
//    ShellIsland: DetentionCell <-> InterrogationRoom
//    Beach <-> Waterline, Beach <-> Cave, Waterline <-> Cave
//
// 3. Telephone: add it to the Living Room in London so the player can
//    learn about Sir Ronald Bradley before leaving (chapter 1).
//    Optional: discover KnowledgeType.KnowsBradley in
//    Story.BradleyPhoneCall().
//
// 4. Handcuffs: add the item to the player's inventory when the arrest
//    happens (Story.MilitaryArrest in the chapter 1 canvas) and remove
//    it in Story.InterrogationAndRelease() - both are marked with TODOs.
//
// 5. Pat Benson and Bartholomew are NPCs modelled as items to match
//    your engine. Pat sits in the HotelLounge; the release story ends
//    there, so the player meets her automatically. Pat.Use() points the
//    player towards the evening walk; the Beach -> Waterline route is
//    engine-side.
//
// 6. Chapter trigger chain:
//    LivingRoom: Telephone.Use -> BradleyPhoneCall (foreshadowing)
//    Cell/InterrogationRoom: InterrogationAndRelease -> back at the
//      pension, Pat introduced
//    HotelLounge: PatBenson.Use -> sets up the beach walk
//    Waterline at night: NightSea.Use/Examine -> CrabLanding ->
//      Bartholomew taken, chapter two ends with Cliff and Pat shocked.
// =====================================================================