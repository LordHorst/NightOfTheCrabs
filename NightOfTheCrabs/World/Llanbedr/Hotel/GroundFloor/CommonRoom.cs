using NightOfTheCrabs.Inventory.Items.Llanbedr.Hotel.CommonRoom.Bookshelf;

namespace NightOfTheCrabs.World.Llanbedr.Hotel.GroundFloor;

public class CommonRoom() : Location("Common Room",
    @"The common room glows with the kind of warmth you don’t find in chain hotels. A large picture window looks over the vast, rugged coast line, and two armchairs that have moulded to the shape of countless guests over the years.
A side table holds a neat stack of newspapers, some weeks old but folded as crisply as the day they were printed.

Above the mantel, a stuffed pike glowers down like a relic of some long-forgotten angler’s triumph, but there’s humour in its presence rather than menace — a reminder
that life here is stubbornly, defiantly simple. The faint smell of polish and pipe tobacco lingers in the air, comforting as an old cardigan.

A small bar occupies one corner, stocked not with sophistication, but with sincerity. The beer may be cold, but the welcome never is.

On another wall is a large bookshelf. Filled with various books and magazines to keep the guests occupied during stints of bad weather.",
    worldLocationType: World.WorldLocationType.Llanbedr, World.LocationType.HotelDiningRoom)
{
    protected override void InitializeItems()
    {
        AddItem(new Bookshelf());
        AddItem(new CrabBook());
        AddItem(new ShelfReadingMaterial(
            "Practical Sea Fishing",
            "You skim a chapter on beach casting. The author insists that patience, the right tide, and a sound knot can overcome almost anything. You are not entirely convinced about the last claim.",
            ["sea fishing", "fishing book"]));
        AddItem(new ShelfReadingMaterial(
            "Reader's Digest",
            "You flip through Reader's Digest: household tips, a condensed adventure story, and a joke about a forgetful husband. The joke is old, but the story has a brisk, satisfying ending.",
            ["readers digest", "digest"]));
        AddItem(new ShelfReadingMaterial(
            "Popular Mechanics",
            "You browse a 1968 issue of Popular Mechanics. One article cheerfully explains how to build a fallout shelter beneath your garden shed; another promises that the future belongs to the home computer.",
            ["popular mechanics magazine"]));
        AddItem(new ShelfReadingMaterial(
            "Angler's Mail",
            "You thumb through Angler's Mail. Between reports of record catches and advertisements for improbably advanced reels, a short note recommends the quieter pools along the Mawddach.",
            ["anglers mail", "fishing magazine"]));
    }
}