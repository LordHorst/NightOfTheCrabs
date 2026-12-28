namespace NightOfTheCrabs.World;

public enum KnowledgeType
{
    HavePipe,
    HaveTobacco,
    ExaminedBookshelf,
    HasSeenCrabs,
    SuspectedAircraftConnection,
    HaveBinoculars,
    PackedSuitcase,
    HasGrisedaleContact,
    ReadCrabBook,
    SawCrabLanding,
    DiscussedAttackWithPat,
    CalledGrisedale,
    ExaminedCrabTracks,
    ExaminedCaveAftermath,
    PatSawCrabLanding,
    KnowsParaquat,
    LiedToMilitary,
    GrisedaleHeardAboutLie
}

public class CharacterKnowledge
{
    private readonly HashSet<KnowledgeType> _discoveredKnowledge = [];

    public void Discover(KnowledgeType knowledge)
    {
        _discoveredKnowledge.Add(knowledge);
    }

    public bool HasDiscovered(KnowledgeType knowledge)
    {
        return _discoveredKnowledge.Contains(knowledge);
    }

    public void Lost(KnowledgeType knowledge)
    {
        _discoveredKnowledge.Remove(knowledge);
    }

    internal void Clear() => _discoveredKnowledge.Clear();
}