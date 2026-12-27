// =====================================================================
// ENUM ADDITIONS - add these values to your existing enums in World.cs
// =====================================================================

// WorldLocationType:
//     ShellIsland
//
// LocationType:
//     Laboratory, HotelAttic, HotelLounge, PoliceStation,
//     Dunes, Beach, Tideline, WdFence, DetentionCell
//
// KnowledgeType:
//     HaveBinoculars

// =====================================================================
// STORY ADDITION - paste this method into your existing Story class.
// NOTE: The player transfer into the cell is marked with a TODO, because
// I could not see how your engine moves the player between locations.
// Replace the TODO with your actual move/teleport call.
// =====================================================================

// File: Story.cs (add inside the existing Story class)

using static NightOfTheCrabs.Output;

public static class Story
{
    internal static string MilitaryArrest()
    {
        TypeWriteLine(@"
You settle the glasses on the nearest of the small aircraft, working the focus back and forth. Its lines are those of a jet shrunk to glider size, silent and predatory on the runway. You study the undercarriage carefully: two ordinary wheels, nothing more. No exotic landing gear, no secret device. Which means the prints out on the sand were made by something else entirely.

The thought has barely formed when a voice cuts through the grass behind you.
'Don't move.'
You turn your head. A man in uniform is kneeling barely five yards away, and what he holds is not a rifle but a compact automatic pistol, aimed steadily at your back. A second figure rises at your other side. You never heard either of them approach.
'On your feet. Slowly.'
There is nothing to be gained by arguing with a cocked pistol. You stand, and the walk to the gate is short and utterly silent. More uniforms appear from nowhere as you pass through the wire, falling in on either side of you, and every time you slow down something hard prods between your shoulder blades. On the beach, barely a few hundred yards away, families are pitching tents and playing games, unaware that anything at all is happening.
You are led to a squat, flat-roofed concrete building set apart from the huts. The door is unlocked, you are pushed over the threshold, and before you can get your bearings the door swings shut and the lock clicks home.");

        // TODO: transfer the player into the cell here, using your engine's
        // actual API, for example:
        // World.MovePlayerTo(WorldLocationType.ShellIsland, LocationType.DetentionCell);

        return "";
    }
}

// =====================================================================
// LOCATIONS
// =====================================================================

// ---------------------------------------------------------------------
// File: World/House/Laboratory.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.House.Laboratory;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.House;

public class Laboratory() : Location("Laboratory",
    @"
Your laboratory opens off the back of the house, and it smells of salt, seaweed, and old brass. Glass tanks line one wall, some half-drained so that the specimens of sea plants inside can dry before the next round of experiments. Drying racks and labelled jars crowd the workbench, next to a brass microscope and your field camera.
Notebooks lie open, their margins full of sketches and figures. This room is your kingdom: orderly, methodical, and entirely explicable.
At least, it used to be.",
    WorldLocationType.London,
    LocationType.Laboratory)
{
    protected override void InitializeItems()
    {
        AddItem(new Camera());
        AddItem(new Microscope());
        AddItem(new SpecimenTank());
    }
}

// ---------------------------------------------------------------------
// File: World/Llanbedr/AtticRoom.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.Llanbedr;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.Llanbedr;

public class AtticRoom() : Location("Attic Room",
    @"
A low room under the hotel roof, all sloping beams and whitewashed plaster. A narrow bed stands against the wall, a washstand in the corner, and your suitcase lies open at the foot of the bed.
The small dormer window looks out over the estuary; on a clear evening you can pick out the dark line of the dunes on Shell Island. The room is humble, but it has a roof, and for now that is enough.",
    WorldLocationType.Llanbedr,
    LocationType.HotelAttic)
{
    protected override void InitializeItems()
    {
        AddItem(new Suitcase());
        // If your engine has a starting inventory instead, put the
        // Binoculars and WalkingStick there; otherwise leave them here
        // so the player picks them up before crossing to the island:
        // AddItem(new Binoculars());
        // AddItem(new WalkingStick());
    }
}

// ---------------------------------------------------------------------
// File: World/Llanbedr/HotelLounge.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.Llanbedr;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.Llanbedr;

public class HotelLounge() : Location("Hotel Lounge",
    @"
The lounge is a small parlour that smells of tea, coal, and furniture polish. A table by the window is laid for one, and the kettle has only just gone quiet in the kitchen.
Mrs Jones keeps this room for her regulars, and every armchair in it has moulded itself to a familiar shape over the years. The window looks onto the village street, quiet in the evening light.",
    WorldLocationType.Llanbedr,
    LocationType.HotelLounge)
{
    protected override void InitializeItems()
    {
        AddItem(new Tea());
        AddItem(new Teapot());
    }
}

// ---------------------------------------------------------------------
// File: World/Llanbedr/PoliceStation.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.Llanbedr;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.Llanbedr;

public class PoliceStation() : Location("Police Station",
    @"
The police station is a single stone room smelling of polish and pipe smoke. A wooden counter separates visitors from a cluttered desk stacked with folders and an ageing telephone.
A noticeboard beside the door carries the usual collection of local announcements, and one notice that was not there last summer. Sergeant Hughes is not a man who seems pleased to see you, but then he does not seem pleased to see anyone.",
    WorldLocationType.Llanbedr,
    LocationType.PoliceStation)
{
    protected override void InitializeItems()
    {
        AddItem(new MissingPoster());
    }
}

// ---------------------------------------------------------------------
// File: World/ShellIsland/Dunes.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Dunes() : Location("Sand Dunes",
    @"
Low hills of marram grass roll between the campsite and the sea, humming with bees in the sunshine. Tents dot the hollows, and the distant sound of the surf carries over the ridge.
To the north, across the flat ground, you can make out the military compound: grey huts, a low control tower, and runways hemmed in by wire. A signpost stands where the path forks.",
    WorldLocationType.ShellIsland,
    LocationType.Dunes)
{
    protected override void InitializeItems()
    {
        AddItem(new Signpost());
    }
}

// ---------------------------------------------------------------------
// File: World/ShellIsland/Beach.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Beach() : Location("South End Beach",
    @"
The beach at the South End is a broad crescent of firm golden sand, and with the tide fully out it seems to run on forever. Children build sandcastles near the dunes, and gulls scream over the waterline.
Out beyond the low ridge of a sandbank the sea lies flat and glittering, calm enough to look harmless. It is a beautiful afternoon, and you cannot shake the feeling of being watched by something that is not there.",
    WorldLocationType.ShellIsland,
    LocationType.Beach)
{
    protected override void InitializeItems()
    {
        AddItem(new Driftwood());
    }
}

// ---------------------------------------------------------------------
// File: World/ShellIsland/Tideline.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.ShellIsland;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class Tideline() : Location("Tideline",
    @"
You stand where the sea has only just withdrawn. The sand here is dark, damp, and ribbed with shallow ridges, and each fresh wave slides up to lick at your boots. Oystercatchers pick anxiously along the edge of the water, and every so often the gulls above you wheel and set up a fresh chorus of complaint.
And then you see them: impressions pressed into the wet sand, pointed like pincers, some longer than your forearm. They trail along the water's edge in a loose line, as if something enormous walked out of the sea, considered the matter, and walked back in.
No bird made these. No machine you know of made these.",
    WorldLocationType.ShellIsland,
    LocationType.Tideline)
{
    protected override void InitializeItems()
    {
        AddItem(new ClawMarks());
    }
}

// ---------------------------------------------------------------------
// File: World/ShellIsland/WdFence.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.WdCompound;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class WdFence() : Location("Compound Fence",
    @"
The ground here rises slightly, and the grass grows thick and waist-high: excellent cover, right up to the wire.
Beyond the perimeter fence two small aircraft sit motionless on the runway, small enough to be gliders, shaped like jets. A sentry in RAF uniform patrols the fence with a rifle slung across his back, his boots grinding slowly on the gravel path.
From the beach behind you, faintly, comes the sound of a holiday in progress.",
    WorldLocationType.ShellIsland,
    LocationType.WdFence)
{
    protected override void InitializeItems()
    {
        AddItem(new BarbedWireFence());
        AddItem(new PilotlessAircraft());
    }
}

// ---------------------------------------------------------------------
// File: World/ShellIsland/DetentionCell.cs
// ---------------------------------------------------------------------

using NightOfTheCrabs.Inventory.Items.WdCompound;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.World.ShellIsland;

public class DetentionCell() : Location("Detention Cell",
    @"
Four grey concrete walls, a flat concrete ceiling, a concrete floor. There is no window, and the only light seeps under the heavy steel door.
An iron bunk is bolted to one wall, and the air is cool, stale, and utterly silent. The lock clicked shut behind you with the finality of a full stop.",
    WorldLocationType.ShellIsland,
    LocationType.DetentionCell)
{
    protected override void InitializeItems()
    {
        AddItem(new CellDoor());
        AddItem(new IronBunk());
    }
}

// =====================================================================
// ITEMS
// =====================================================================

// ---------------------------------------------------------------------
// File: Inventory/Items/House/Laboratory/Camera.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Laboratory;

public class Camera : Item
{
    public Camera()
        : base("Camera", "Your field camera. Heavy, reliable, and loaded with film.",
            alternateNames: ["field camera"])
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        var locationType = GetCurrentLocation()?.LocationType;

        switch (locationType)
        {
            case LocationType.Tideline:
                return "You kneel and photograph the strange prints from several angles, your ruler alongside for scale. Whatever happens next, the evidence is now on film.";
            case LocationType.WdFence:
                return "Photographing a secret military installation is an excellent way to be arrested. You would know.";
            default:
                return "Now is not the moment for photography.";
        }
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Laboratory => "Your field camera lies on the workbench",
            _ => "A camera"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/House/Laboratory/Microscope.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Laboratory;

public class Microscope : Item
{
    public Microscope()
        : base("Microscope", "Your brass microscope, old but meticulously maintained.",
            cantPickupMessage: "You are not going to carry a brass microscope across Wales.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        return "You peer into the eyepiece out of habit, find the slide tray empty, and step back with a faint sense of guilt.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Laboratory => "A brass microscope stands at the end of the workbench",
            _ => "A microscope"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/House/Laboratory/SpecimenTank.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.Laboratory;

public class SpecimenTank : Item
{
    public SpecimenTank()
        : base("Specimen Tank", "A glass tank of seawater holding your specimens of sea plants, half-drained for drying.",
            cantPickupMessage: "The tank holds several gallons of seawater. You would need stronger arms, and a very good reason.")
    {
        CanBePickedUp = false;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Laboratory => "Glass tanks of specimens line the wall",
            _ => "A specimen tank"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/Llanbedr/Tea.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class Tea : Item
{
    public Tea()
        : base("Tea", "A cup of tea, strong and hot. Mrs Jones's remedy for everything.")
    {
        CanBeUsed = true;
        CanBeDrunk = true;
        RemoveAfterUse = true;
        SetDisallowedLocations(LocationType.Underwater);
    }

    public override string Use()
    {
        return Drink();
    }

    public override string Drink()
    {
        var locationType = GetCurrentLocation()?.LocationType;

        if (locationType == LocationType.Underwater)
            return "The tea would be ruinously diluted.";

        if (RemoveFromInventory())
            return "You drink the tea. It is scorching, milky, and exactly what you needed. Mrs Jones will refill the cup without being asked.";

        return "The cup is already empty.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelLounge => "A steaming cup of tea waits on the table",
            _ => "A cup of tea"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/Llanbedr/Teapot.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class Teapot : Item
{
    public Teapot()
        : base("Teapot", "A large brown teapot, well used and well loved.",
            cantPickupMessage: "Stealing Mrs Jones's teapot would be poor thanks for her hospitality.")
    {
        CanBePickedUp = false;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelLounge => "A brown teapot sits on the hearth",
            _ => "A teapot"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/Llanbedr/Suitcase.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class Suitcase : Item
{
    public Suitcase()
        : base("Suitcase", "Your battered suitcase, packed in haste: shirts, notebooks, and everything you thought you would need.",
            cantPickupMessage: "It would be pointless to haul an empty suitcase around the coast.")
    {
        CanBePickedUp = false;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelAttic => "Your suitcase lies open at the foot of the bed",
            _ => "A suitcase"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/Llanbedr/MissingPoster.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.Llanbedr;

public class MissingPoster : Item
{
    public MissingPoster()
        : base("Missing Poster", "A police notice pinned to the board beside the door.",
            alternateNames: ["notice", "poster", "missing notice"],
            canBeRead: true,
            cantPickupMessage: "The notice is pinned to the board for a reason. Leave it where the village can read it.")
    {
        CanBePickedUp = false;
    }

    public override string Read()
    {
        return "MISSING - IAN WRIGHT, 22, and JULIE COLES, 21, last seen on the south end of Shell Island. The police ask anyone with information to come forward. Below the text is a blurred photograph of a smiling young couple. You stare at it for a long moment.";
    }

    public override string Examine()
    {
        return Read();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.PoliceStation => "A missing-persons notice is pinned to the board",
            _ => "A notice"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/Binoculars.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class Binoculars : Item
{
    public Binoculars()
        : base("Binoculars", "Your high-powered field glasses. You have counted more birds, ships, and secrets through these than you can remember.",
            alternateNames: ["field glasses", "glasses"],
            associatedKnowledge: KnowledgeType.HaveBinoculars)
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        var locationType = GetCurrentLocation()?.LocationType;

        switch (locationType)
        {
            case LocationType.Tideline:
                return "You sweep the glasses across the empty sea. Nothing moves, which is somehow worse than if something did.";
            case LocationType.WdFence:
                return Story.MilitaryArrest();
            default:
                return "You raise the binoculars and scan the horizon. Nothing but sea and sky.";
        }
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelAttic => "Your binoculars lie on top of the suitcase",
            _ => "A pair of binoculars"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/WalkingStick.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class WalkingStick : Item
{
    public WalkingStick()
        : base("Walking Stick", "A long stick of ash, worn smooth by many miles of walking.",
            alternateNames: ["stick", "ash stick"])
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        return "You lean on the ash stick and look out over the water. It has been a good companion on a long walk, and it makes a reassuringly solid point when you jab the air for emphasis.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.HotelAttic => "Your walking stick leans in the corner",
            _ => "A walking stick"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/ClawMarks.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class ClawMarks : Item
{
    public ClawMarks()
        : base("Claw Marks", "Strange impressions in the damp sand, pointed like pincers and far larger than any print you have ever seen.",
            alternateNames: ["claw mark", "prints", "marks", "claw prints"],
            cantPickupMessage: "The prints are hollows pressed into wet sand. There is nothing here to pick up and carry.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "The nearest print is unmistakably a claw, of the kind you have sketched a hundred times in your notebooks, scaled up past all reason. You pace it out: the largest marks are the better part of three feet across. A crab the size of these prints would be a monster out of a bad dream, and yet the shape is not distorted, not deformed. Just big. The tide is already creeping back to erase them.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Tideline => "Huge claw-like prints trail along the wet sand",
            _ => "Marks in the sand"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/Driftwood.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class Driftwood : Item
{
    public Driftwood()
        : base("Driftwood", "A piece of bleached driftwood, polished pale by the sea.")
    {
        CanBeUsed = true;
    }

    public override string Use()
    {
        return "You turn the driftwood over in your hands, admire the grain, and put it down again. It is driftwood. It has already had a more interesting life than most.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Beach => "A piece of driftwood lies above the waterline",
            _ => "A piece of driftwood"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/ShellIsland/Signpost.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.ShellIsland;

public class Signpost : Item
{
    public Signpost()
        : base("Signpost", "A weathered wooden signpost at the fork of the path.",
            alternateNames: ["sign", "post"],
            cantPickupMessage: "The signpost is set firmly in the ground, as signposts tend to be.")
    {
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        return "The post leans at a practised angle. 'Shell Island - South End' points left, 'North End' points right, and a smaller board below reads 'Bathing Beach'. Someone has scratched a crude crab into the wood, probably years ago, probably as a joke.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Dunes => "A weathered signpost stands at the fork of the path",
            _ => "A signpost"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/WdCompound/BarbedWireFence.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class BarbedWireFence : Item
{
    public BarbedWireFence()
        : base("Barbed Wire", "Coil after coil of barbed wire strung between tall posts, sealing off the military compound.",
            alternateNames: ["barbed wire fence", "fence", "wire"],
            cantPickupMessage: "It is a fence. It belongs to the War Department. You would be wise to leave it exactly where it is.")
    {
        CanBePickedUp = false;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.WdFence => "The compound's barbed-wire fence cuts across the grass",
            _ => "A fence"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/WdCompound/PilotlessAircraft.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class PilotlessAircraft : Item
{
    public PilotlessAircraft()
        : base("Pilotless Aircraft", "A small remote-controlled aircraft standing on the runway inside the compound.",
            alternateNames: ["aircraft", "drone", "plane"],
            cantPickupMessage: "It is a War Department aircraft inside a guarded compound. Even your curiosity has limits. Barely.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Examine()
    {
        if (GetInventory() != null && GetInventory().HasItem("binoculars"))
        {
            return "Through the glasses the nearest aircraft resolves into detail: a jet in miniature, its skin shimmering in the heat. You study the undercarriage, and your hopes sink. Two wheels, utterly conventional. It could no more land on soft sand than a wardrobe could. Whatever walked out of the sea, it was not one of these.";
        }

        return "Two small aircraft stand on the runway beyond the wire, too far away to make out any detail. You would need your glasses for a proper look.";
    }

    public override string Use()
    {
        return Examine();
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.WdFence => "Two pilotless aircraft stand on the runway inside the wire",
            _ => "An aircraft"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/WdCompound/CellDoor.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class CellDoor : Item
{
    public CellDoor()
        : base("Cell Door", "A heavy steel door without a handle on this side.",
            alternateNames: ["door", "steel door"],
            cantPickupMessage: "The door is part of the building, and the building is not going anywhere.")
    {
        CanBeUsed = true;
        CanBePickedUp = false;
    }

    public override string Use()
    {
        return "The door is shut and locked from the outside, and the hinges are too well oiled to give you any hope. You are not leaving through it.";
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.DetentionCell => "A heavy steel door seals the cell",
            _ => "A door"
        };
    }
}

// ---------------------------------------------------------------------
// File: Inventory/Items/WdCompound/IronBunk.cs
// ---------------------------------------------------------------------

using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.WdCompound;

public class IronBunk : Item
{
    public IronBunk()
        : base("Iron Bunk", "An iron bunk with a thin grey blanket, bolted to the wall.",
            alternateNames: ["bunk", "bed"],
            cantPickupMessage: "The bunk is bolted to the wall, and whoever bolted it there meant it.")
    {
        CanBePickedUp = false;
    }

    public override string GetLocationDescription(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.DetentionCell => "An iron bunk is bolted to the wall",
            _ => "A bunk"
        };
    }
}

// =====================================================================
// WIRING NOTES (not code)
//
// 1. Register the new locations wherever you register LivingRoom,
//    Kitchen and Outside (keyed by WorldLocationType + LocationType).
//
// 2. Suggested connections:
//    London:  LivingRoom <-> Laboratory
//    Llanbedr: Outside (hotel) <-> AtticRoom, HotelLounge
//    Llanbedr <-> PoliceStation, Llanbedr <-> Dunes (walk of ~2 miles)
//    Shell Island: Dunes <-> Beach <-> Tideline, Dunes <-> WdFence
//
// 3. Binoculars + WalkingStick: either add them to the AtticRoom
//    (commented in there) or to the player's starting inventory.
//
// 4. The arrest triggers when the player USES the binoculars at the
//    Compound Fence. Story.MilitaryArrest() prints the scene; the TODO
//    inside must be replaced with your engine's location-change call.
//    A later "interrogation and release" scene can then unlock the
//    CellDoor and move the player back to Llanbedr.
// =====================================================================