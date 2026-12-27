using NightOfTheCrabs.World;
using static NightOfTheCrabs.World.World;

namespace NightOfTheCrabs.Inventory.Items.House.LivingRoom;

public class Telegram() : Item("Telegram",
    "The folded paper is creased from being handled too many times." +
    "\n“REGRET TO INFORM YOU IAN AND JULIE MISSING STOP LAST SEEN NEAR MOCHRAS STOP SEARCH CONTINUES STOP”" +
    "\n\nBrief. Official. It offers nothing. But you see what they’re trying to hide in what they don’t say."
    , canBePickedUp: false
    , canBeRead: true
    , associatedKnowledge: KnowledgeType.ReadTelegram)
{
    public override string GetLocationDescription(World.World.LocationType locationType)
    {
        return GetCharacterKnowledge().HasDiscovered(KnowledgeType.ReadTelegram) == true
            ? Name + " - Read and re-read several times"
            : Name + " - sent by the police force of Gwynedd County";
    }

    public override string GetCantPickUpReason()
    {
        return GetCharacterKnowledge().HasDiscovered(KnowledgeType.ReadTelegram)
            ? "You have already read the telegram. You see no need to carry it around."
            : "You take the telegram and read it:" +
              Environment.NewLine + Environment.NewLine +
              Examine() +
              Environment.NewLine + Environment.NewLine +
              "You put the telegram down.";
    }

    public override string Read()
    {
        return Examine();
    }

    public override string Examine()
    {
        if (!GetCharacterKnowledge().HasDiscovered(KnowledgeType.ReadTelegram))
        {
            GetCharacterKnowledge().Discover(KnowledgeType.ReadTelegram);
            AwardChapterPoints("read-telegram", 2);
            return Description;
        }
        
        return string.Empty;
    }
}