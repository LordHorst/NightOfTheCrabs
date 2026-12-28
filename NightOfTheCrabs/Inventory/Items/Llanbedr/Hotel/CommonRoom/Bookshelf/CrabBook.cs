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
        alternateNames: ["book", "crabbook", "crabs book", "crustacea", "anatomical and behavioral study"],
        canBePickedUp: false, canBeRead: false)
    {
        CanBeUsed = true;
        SetDisallowedLocations(LocationType.Underwater);
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        var bookshelfExamined = GetCharacterKnowledge().HasDiscovered(KnowledgeType.ExaminedBookshelf);
        var hasSeenCrabs = GetCharacterKnowledge().HasDiscovered(KnowledgeType.HasSeenCrabs);
        if (bookshelfExamined && hasSeenCrabs)
        {
            CanBePickedUp = true;
            CanBeRead = true;
        }

        // Only show the book if the bookshelf has been examined
        return bookshelfExamined
            ? "A book about crabs catches your eye among the paperbacks and magazines"
            : string.Empty; // Return empty string to hide the item from the location description
    }

    public override string GetCantPickUpReason()
    {
        if (!GetCharacterKnowledge().HasDiscovered(KnowledgeType.HasSeenCrabs))
            return EarlyReadingText;

        CanBePickedUp = true;
        CanBeRead = true;
        return string.Empty;
    }

    public override string Read()
    {
        return Examine();
    }

    public override string Examine()
    {
        if (!GetCharacterKnowledge().HasDiscovered(KnowledgeType.HasSeenCrabs))
            return EarlyReadingText;

        if (!GetCharacterKnowledge().HasDiscovered(KnowledgeType.ExaminedBookshelf))
        {
            GetCharacterKnowledge().Discover(KnowledgeType.ExaminedBookshelf);
            AwardChapterPoints("examine-crab-bookshelf", 2);
            TypeWriteLine("You examine the bookshelf carefully. Among the various marine biology texts, " +
                          "a particular book about crabs catches your attention.");
        }
        else
        {
            if (!GetInventory().HasItem(this))
            {
                TypeWriteLine("You pick up the book first");
                GetInventory().AddItem(this);
            }

            AwardChapterPoints("read-crab-book", 4);
            TypeWriteLine(Description);
            GetCharacterKnowledge().Discover(KnowledgeType.ReadCrabBook);
        }

        return string.Empty;
    }

    private const string EarlyReadingText =
        "You open the book at random and skim a few pages about crab anatomy and behaviour. Interesting. You might want to study it properly later. For now, you put it back on the shelf.";
}