// =====================================================================
// ENUM ADDITIONS - add these values to your existing enums in World.cs
// =====================================================================

// KnowledgeType:
//     SawCrabLanding          (Cliff/Pat witnessed the attack, ch. 2)
//     DiscussedAttackWithPat
//     CalledGrisedale
//     ReadCrabBook
//     ExaminedCrabTracks
//     ExaminedCaveAftermath
//
// NOTE: at the end of Story.CrabLanding() (chapter 2 canvas) add:
//     GetCharacterKnowledge()?.Discover(KnowledgeType.SawCrabLanding);
// (requires: using static NightOfTheCrabs.World.World;)

// =====================================================================
// STORY ADDITIONS - paste these methods into your existing Story class.
// =====================================================================

// File: Story.cs (add inside the existing Story class)

using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

public static class Story
{
    // Chapter 3 opening: the morning after the attack. Call this when
    // your day-transition moves the player to the hotel.
    internal static string ChapterThreeIntro()
    {
        TypeWriteLine(@"
You sleep badly, and wake to a morning that has no right to be so beautiful. Sunlight lies flat on the estuary, gulls are working the tide, and the sea off Shell Island looks exactly as innocent as it did before you knew better.
Downstairs the lounge smells of toast and Mrs Jones's gentle curiosity. Whatever you do today - the beach, the cave, the bookshelf in the common room - it had better add up to more than horror stories.
Somewhere out there is a thing that took your nephew. Last night it took old Bartholomew within sight of this house, and this morning the sea is smooth as glass and pretending nothing happened.");

        // TODO (engine): advance the day counter here; start the Grisedale
        // countdown only once KnowledgeType.CalledGrisedale is discovered.

        return "";
    }

    // Pat conversation: covers both paths. If Pat saw the attack, they
    // talk it through together; if not, Cliff recounts it. Keeps things
    // strictly platonic throughout.
    internal static string TalkToPatAfterAttack()
    {
        var knowledge = GetCharacterKnowledge();
        var wasPresent = knowledge != null && knowledge.HasDiscovered(KnowledgeType.SawCrabLanding);

        if (wasPresent)
        {
            TypeWriteLine(@"
Breakfast comes and goes, and neither of you eats much of it. Pat turns her cup slowly on its saucer, around and around, like something that can be steadied if it is kept moving.
'I keep seeing the lantern,' she says at last. 'How it went round and round. And then how it didn't.'
'I know,' you say. 'I saw it too.'
She sets the cup down. 'I should be on a train by now, Cliff. Any sane person would. My mother would be on two trains.' She looks up, and there is more iron in her face than there was yesterday. 'But I'm not going. Someone has to write down what we saw, and I don't trust anyone else to get it right.'
So you tell her the parts she did not see: the size of the prints, the numbers, the way every track led back into the water. She listens the way she listened in the lounge, completely, without once blinking first.
'Then we need help,' she says. 'The sort that comes with a uniform and a budget. Who do you know who isn't going to laugh at you?'
You think of two names. One of them owes you a phone call already.");
        }
        else
        {
            TypeWriteLine(@"
'You look like a man who has seen something,' Pat says, marking her page with a receipt. 'Sit down before you fall down, and tell me.'
So you tell her about last night. The sand that moved. The shapes rising out of the flats, hundreds of them, each the size of a dog and built like a nightmare's arithmetic. The lantern going round and round, and then not going round at all. The wide drag-trail running from the cave mouth straight down into the sea, and nothing coming back up it.
She listens without interrupting. You would have expected disbelief; what you get instead is attention, total and unblinking.
'And the old man?' she asks quietly.
'He never came back. By the time we reached the water there was nothing left to follow.'
Pat folds her hands on the book. 'You're going back out there, aren't you?'
'I am. And I'd think better of it with help.'
'Then you have it,' she says. 'Whoever you need to convince, convince them. I've had a whole year of people telling me things are fine. I'd rather hear about monsters from someone who tells the truth.'");
        }

        knowledge?.Discover(KnowledgeType.DiscussedAttackWithPat);
        return "";
    }

    // Cliff rings Commander Grisedale from the hotel. This is where the
    // player learns who Grisedale is, so the introduction is carried
    // entirely by the dialogue (no Colonel Goode in this adaptation).
    internal static string GrisingdalePhoneCall()
    {
        TypeWriteLine(@"
The number is one Ronald Bradley pressed into your hand with the words 'grumpy, but the best there is'.
'Grisedale.' The voice is clipped, tired, and impatient with its own tiredness.
'Commander, my name is Cliff Davenport. Professor of botany, late of London, currently of this telephone. Ronald Bradley suggested I ring you.'
'Bradley,' Grisedale repeats, and something in the tone sharpens. 'Go on, Professor. And be quick.'
Quickly, and as precisely as a report, you tell him: giant crabs off Shell Island; a man taken from the beach two nights ago; tracks three feet across; the Navy's weapons meaning nothing to them; the military's interest ending where the water starts.
There is a long silence on the line. Not the silence of disbelief - you know that silence - but the silence of a man doing arithmetic he does not like.
'Sizes. Numbers. Times and tides,' he says at last, and you give him all of it. 'Half my committee will say you're a crank, Professor. The other half will say you're a crank with a good tailor. But Bradley does not waste my time, and you do not sound like a man who has been drinking.'
'Then come and see for yourself.'
'I will. I can't promise more than a few days - things are moving in Europe and my desk grows its own weather. Until then: don't get yourself killed, don't go into the water, and don't talk to the press.'
The line clicks dead. A few days. You look out of the window at the bright, empty sea, and wonder what a few days will bring up with the tide.");

        GetCharacterKnowledge()?.Discover(KnowledgeType.CalledGrisedale);
        return "";
    }

    // Game over: Grisedale arrived before Cliff was prepared. The
    // epilogue makes clear that the source was never found and Llanbedr
    // was abandoned after a costly fight.
    internal static string GameOverSourceNotFound()
    {
        TypeWriteLine(@"
The days slipped past, and when Grisedale finally came down the coast road, he found rumours instead of evidence: tracks washed away by the tide, a cave with cold embers, a book nobody had finished reading. He was a reasonable man, and reason had only one answer for what you could show him.
The attacks did not wait for anyone.
The Navy fought them through the summer, with guns, with mines, with fire, and paid for every yard of coastline in men and ships. In the end the coast could not be held. Llanbedr was evacuated, and after it the villages along the bay, one by one, until the maps were redrawn and the guidebooks stopped mentioning them.
Llanbedr stands empty today. The guesthouses have been given back to the gulls, and the tide comes and goes through the empty streets as it always did, patient, and keeping what it has taken.

                *  *  *

                THE SOURCE WAS NEVER FOUND

                    G A M E   O V E R");

        // TODO (engine): return to the title screen or offer a restart.

        return "";
    }
}

// =====================================================================
// REVISED CrabBook.cs - replaces the existing file. The bookshelf
// gating logic (KnowledgeType.ExaminedBookshelf) is unchanged; the text
// now points towards the upcoming dive and discovers ReadCrabBook.
// =====================================================================

// File: Inventory/Items/Llanbedr/Hotel/CommonRoom/Bookshelf/CrabBook.cs

using NightOfTheCrabs.World;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr.Hotel.CommonRoom.Bookshelf;

public class CrabBook : Item
{
    public CrabBook() : base("Crustacea: An Anatomical and Behavioral Study - Dr. H. Malden, 1946",
        @"The standard work in the field of crustacean life. Of course you have read it before - decades ago as a young researcher.
But something compelled you to pull it down again now. The pages smell of dust and salt, the kind of mustiness only time and damp libraries can conjure.
Ink diagrams of crab morphology cover entire chapters: carapace variations, claw structure, mating rituals, molting phases.

One chapter, toward the end, is dog-eared. You must have marked it years ago.

> Chapter XVII - Unclassified Specimens and Mythological Reports

It's a curious inclusion for a scientific text. It speaks of accounts from fishermen in the Orkneys, the Hebrides, even West Africa - tales
of crabs larger than boats, claws strong enough to shear wood. Most marine biologists dismissed such reports as folklore. Dr. Malden did not.

You read:

""It is not beyond reason to suggest that certain abyssal species, rarely seen and poorly understood, may reach sizes far exceeding known specimens.
Were such creatures to ascend to shallower waters… their interaction with coastal ecosystems would be unpredictable and possibly catastrophic.""

There's a pencil margin note in your own hand beside that paragraph:

""Absurd? Or simply premature?""

No longer premature, Dr. Malden. You turn to the notes on habitat: on the shelters of deep-water species, the crevices and hollows where large crustacea pass the daylight hours, rising to feed under cover of darkness. The things you watched last night did not stay on the sand. They went back into the sea, and somewhere out beneath the grey water of this bay is the hollow that shelters them by day.
You cannot dredge for it. You cannot shell it from a distance, not without finding it first.
Sooner or later, someone is going to have to go down after them. Down into the cold and the dark, in a diving suit and a cylinder of air, with a lamp and a sharpened sense of his own mortality.
You close the book, suddenly certain who that someone will be.",
        alternateNames: ["book", "crabbook", "crabs book"],
        canBePickedUp: false, canBeRead: false)
    {
        CanBeUsed = true;
        SetDisallowedLocations(LocationType.Underwater);
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        if (GetCharacterKnowledge().HasDiscovered(KnowledgeType.ExaminedBookshelf))
        {
            CanBePickedUp = true;
            CanBeRead = true;
        }

        // Only show the book if the bookshelf has been examined
        return GetCharacterKnowledge().HasDiscovered(KnowledgeType.ExaminedBookshelf)
            ? "A book about crabs catches your eye among the scientific volumes"
            : string.Empty; // Return empty string to hide the item from the location description
    }

    public override string GetCantPickUpReason()
    {
        if (GetCharacterKnowledge().HasDiscovered(KnowledgeType.ExaminedBookshelf))
        {
            CanBePickedUp = true; // Allow picking up once bookshelf is examined
            CanBeRead = true;
            return string.Empty;
        }

        return "There are many books in this room. Be more specific.";
    }

    public override string Read()
    {
        return Examine();
    }

    public override string Examine()
    {
        if (!GetCharacterKnowledge().HasDiscovered(KnowledgeType.ExaminedBookshelf))
        {
            GetCharacterKnowledge().Discover(KnowledgeType.ExaminedBookshelf);
            TypeWriteLine("You examine the bookshelf carefully. Among the various marine biology texts, " +
                          "a particular book about crabs catches your attention.");
        }
        else
        {
            if (GetInventory().HasItem(this))
                TypeWriteLine(Description);
            else
            {
                TypeWriteLine("You pick up the book first");
                GetInventory().AddItem(this);
                TypeWriteLine(Description);
            }

            GetCharacterKnowledge().Discover(KnowledgeType.ReadCrabBook);
        }

        return string.Empty;
    }
}

// =====================================================================
// REVISED PatBenson.cs - replaces the chapter 2 version. Use() now
// branches: shared aftermath if she saw the attack, otherwise Cliff
// tells her about it ("talk pat" / "tell attack").
// =====================================================================

// File: Inventory/Items/Llanbedr/PatBenson.cs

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
        return "Pat Benson arrived at Mrs Jones's this morning: freshly divorced, she says, and hiding from well-meaning relatives until the dust settles. Sharp-eyed, quick to smile, and plainly glad of someone new to talk to. After last night there is a new stillness in her face.";
    }

    public override string Use()
    {
        var knowledge = GetCharacterKnowledge();
        var wasPresent = knowledge != null && knowledge.HasDiscovered(KnowledgeType.SawCrabLanding);

        if (wasPresent)
        {
            return Story.TalkToPatAfterAttack();
        }

        // Player can also trigger this by typing e.g. "tell attack":
        // map that verb in your parser to PatBenson.Use() as well.
        return Story.TalkToPatAfterAttack();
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

// =====================================================================
// NEW ITEMS
// =====================================================================

// ---------------------------------------------------------------------
// File: Inventory/Items/Llanbedr/HotelTelephone.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class HotelTelephone : Item
{
    public HotelTelephone()
        : base("Telephone", "Mrs Jones's telephone on the hall table, a candlestick model with a Bakelite earpiece.",
            alternateNames: ["phone", "hall telephone"],
            cantPickupMessage: "The telephone belongs to Mrs Jones, and so does the bill.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        var knowledge = GetCharacterKnowledge();
        if (knowledge != null && knowledge.HasDiscovered(KnowledgeType.CalledGrisedale))
        {
            return "You have already made your call. Now the waiting does its slow work, and the sea does whatever it is doing out there.";
        }

        return Story.GrisingdalePhoneCall();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelLounge => "A candlestick telephone stands on the hall table",
            _ => "A telephone"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/CrabTracks.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class CrabTracks : Item
{
    public CrabTracks()
        : base("Crab Tracks", "The tracks of last night's landing, pressed deep into the sand: paired lines of claw-points, some as wide as dinner plates.",
            alternateNames: ["tracks", "prints", "footprints"],
            cantPickupMessage: "The tracks are hollows pressed into damp sand, already softening at the edges.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        GetCharacterKnowledge()?.Discover(KnowledgeType.ExaminedCrabTracks);
        return "You walk the line of the tracks with your notebook open. They come ashore in their hundreds, scatter across the sand - and every single trail that leaves the surf goes back into it. Whatever these things are, the sea is their address. By day, at least, they are down there, under the grey water, in whatever hollow holds them until dark.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Waterline => "Deep claw-tracks cross the sand, every one of them leading back into the sea",
            _ => "Tracks in the sand"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/TornSack.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

// Place this in the Cave at the day transition (the morning after the
// attack), replacing the Bartholomew item.
public class TornSack : Item
{
    public TornSack()
        : base("Torn Sack", "Bartholomew's sack, split from end to end and half buried in the sand.",
            alternateNames: ["sack", "bag"],
            cantPickupMessage: "The torn canvas is heavy with wet sand, and carrying it off feels like grave-robbing.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        GetCharacterKnowledge()?.Discover(KnowledgeType.ExaminedCaveAftermath);
        return "The canvas is torn in long parallel cuts, the work of something with far too many blades. A wide drag-trail of dark marks runs from the cave mouth straight down to the tideline, and nothing comes back up it. The embers in the little stove are cold. Bartholomew is not coming back to warm them.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Cave => "Bartholomew's split sack lies half buried by the cave mouth",
            _ => "A torn sack"
        };
    }
}

// ---------------------------------------------------------------------
// File: World/ShellIsland/CaveMorning.cs (optional)
// ---------------------------------------------------------------------
// The chapter 2 Cave shows Bartholomew alive, so the morning after needs
// its own state. If your engine supports location variants or a day
// flag, use this version for chapter 3; otherwise swap the items
// (Bartholomew -> TornSack) at the day transition and adjust the
// description text below to taste.

using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class CaveMorning() : Location("Beach Cave",
    @"
The little cave in the low cliff is as it was, and entirely different. The blankets in the corner are thrown back, the kettle sits cold on its spirit stove, and the great sorted piles of flotsam stand waiting for a hand that will not come back to them.
By the entrance, half buried in sand blown in from the beach, lies Bartholomew's sack, split from end to end. A wide drag-trail of dark marks runs from the cave mouth straight down to the tideline.",
    WorldLocationType.ShellIsland,
    LocationType.Cave)
{
    protected override void InitializeItems()
    {
        AddItem(new TornSack());
        AddItem(new FlotsamPile());
    }
}

// =====================================================================
// WIRING NOTES (not code)
//
// 1. Register CaveMorning (or the item swap at the day transition),
//    and add HotelTelephone to the HotelLounge, CrabTracks to the
//    Waterline.
//
// 2. Chapter 3 flow:
//    Day transition -> Story.ChapterThreeIntro(), player in the hotel.
//    "talk pat" / "tell attack" -> PatBenson.Use() ->
//      Story.TalkToPatAfterAttack() (both paths marked with
//      DiscussedAttackWithPat).
//    HotelTelephone.Use() -> Story.GrisingdalePhoneCall() ->
//      CalledGrisedale starts the Grisedale countdown (engine-side).
//    Exploration: CrabTracks.Examine (Waterline),
//      TornSack.Examine (Cave), CrabBook.Read (hotel bookshelf) ->
//      ReadCrabBook, which sets up the dive that is coming.
//
// 3. Grisedale trigger - deliberately NOT implemented yet, as agreed.
//    Suggested checklist for when you build it:
//      - CalledGrisedale starts the countdown (a few in-game days).
//      - Trigger fires when the countdown expires (or via an explicit
//        engine hook for Grisedale's arrival in Llanbedr).
//      - Readiness check when the trigger fires; if any of these are
//        missing -> Story.GameOverSourceNotFound():
//          ReadCrabBook, ExaminedCrabTracks, ExaminedCaveAftermath,
//          DiscussedAttackWithPat.
//      - On success: Grisedale arrival scene (separate prompt).
//
// 4. Pat and Cliff's relationship stays strictly platonic in this
//    adaptation; the dialogue above carries the partnership through
//    shared resolve instead.
// =====================================================================