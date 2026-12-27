using static NightOfTheCrabs.World.World;
namespace NightOfTheCrabs.World;

public class TravelDestination
{
    public string Command { get; }
    public string[] Aliases { get; }
    public WorldLocationType WorldDestination { get; }
    public string TravelMessage { get; }
    public TimeSpan TravelDuration { get; }

    public TravelDestination(string command, string[] aliases, WorldLocationType worldDestination, 
        Location initialLocation, string travelMessage, TimeSpan travelDuration = default)
    {
        Command = command;
        Aliases = aliases;
        WorldDestination = worldDestination;
        InitialLocation = initialLocation;
        TravelMessage = travelMessage;
        TravelDuration = travelDuration;
    }

    public Location InitialLocation { get; }
}