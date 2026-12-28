using NightOfTheCrabs.World;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr.Hotel.CommonRoom.Bookshelf;

public class Bookshelf() : Item("Bookshelf",
    @"A modest bookshelf stands against the far wall, its shelves bowing slightly under the weight of decades. The collection isn’t curated so much as
accumulated — a few local newspapers and yellow press outlets; bits and pieces left behind by guests, each volume carrying the scent of old paper and forgotten holidays.

The top shelf holds a row of Reader’s Digest Condensed Books, their spines dulled by years of handling. Next to them, a scattering of Guy N. Smith paperbacks,
their covers creased, promising pulpish horrors in the British landscape. 

Lower down, the fare turns more eclectic: “Practical Sea Fishing”, “Crustacea: An Anatomical and Behavioral Study”, and a dog-eared paperback of “Flying Saucers Have Landed”,
its lurid cover a flash of 1950s paranoia. There’s even a battered copy of “The Complete Works of William Shakespeare”, its pages as brittle as autumn leaves.

One shelf is dedicated to magazines, stacked in uneven piles: last year’s Country Life, a few tatty Woman’s Weeklies, several Angler’s Mails, and — rather
improbably — a 1968 issue of Popular Mechanics, offering you tips on how to build a nuclear fallout shelter in your own garden.

On the bottom shelf, a few children’s annuals lean against a faded atlas of the world, pages marked with fingerprints from an age when travel meant ships and
steamer trunks.

A small wooden plaque above the shelf reads in neat hand-painted letters:
“Take One, Leave One If You Can.”"
    , canBePickedUp: false
    , canBeRead: true
    , cantPickupMessage: "The bookshelf is too heavy to carry."
    , associatedKnowledge: KnowledgeType.ExaminedBookshelf)
{
    public override string Examine()
    {
        //TODO: HasSeenCrabs knowledge; it unlocks the book about crabs
        TypeWriteLine(Description);
        if (!GetCharacterKnowledge().HasDiscovered(KnowledgeType.ExaminedBookshelf))
        {
            if (GetCharacterKnowledge().HasDiscovered(KnowledgeType.HasSeenCrabs))
            {
                GetCharacterKnowledge().Discover(KnowledgeType.ExaminedBookshelf);
                AwardChapterPoints("examine-crab-bookshelf", 2);
                TypeWriteLine("You examine the bookshelf carefully. Among the various marine biology texts, " +
                              "a particular book about crabs catches your attention.");    
            }
        }
        else
        {
            TypeWriteLine("The bookshelf contains various scientific volumes. You've already noticed the book about crabs.");
        }
        
        return string.Empty;
    }

    public override string Read()
    {
        return "You leaf through a Reader's Digest Condensed Book, skim an earnest article about sea fishing, and flick through a stack of magazines. A lurid paperback promises horrors closer to home than its cover suggests. The reading is an agreeable way to pass a few minutes.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return "A well-used bookshelf crowded with paperbacks, Reader's Digest volumes, and dog-eared magazines";
    }

}