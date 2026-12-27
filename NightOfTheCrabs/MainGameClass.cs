using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;
namespace NightOfTheCrabs;

public class MainGameClass
{
    private readonly CommandHandler _commandHandler;
    private readonly bool _gameBeat;
    private readonly string[] _direction =
    [
        "north", "n",
        "south", "s",
        "east", "e",
        "west", "w",
        "up", "u",
        "upstairs",
        "down", "d"
    ];

    public MainGameClass(bool gameBeat)
    {
        _gameBeat = gameBeat;
        _commandHandler = new CommandHandler(_direction);
        
        InitializeLlanbedr();
        //London is starting location of the game, should be initialized last
        InitializeLondon();
        InitializeMovementRestrictions();
    }

    public void StartGame(bool consoleMode = false)
    {
        if (consoleMode)
        {
            Story.TitleSequence();
            Console.ReadLine();
            Story.IntroText();
            Console.ReadLine();
            Story.PostIntro();
            Console.ReadLine();
        }
        else
        {
            Story.TitleSequence();
            Story.IntroText();
            Story.PostIntro();
        }

        // Force full description of starting location
        DescribeCurrentLocation(forceFullDescription: true);
        TypeWriteLine("What do you do?");
        if (!consoleMode)
            return;

        while (!_gameBeat)
        {
            TypeWrite("? ");

            var userAction = Console.ReadLine();
            if (userAction == null)
            {
                TypeWriteLine("Something went wrong here, I'm sorry!");
                break;
            }
            ProcessPlayerAction(userAction);
        }

        TypeWriteLine(_gameBeat ? "You beat the game!" : "You lost.");
    }

    public void ProcessPlayerAction(string userAction)
    {
        var normalizedInput = userAction.Trim().ToLowerInvariant();
        if (IsGameEnded && normalizedInput is not ("quit" or "exit" or "score"))
        {
            TypeWriteLine("The story has ended.");
            return;
        }

        if (GameClock.HandleCommand(userAction))
        {
            ProcessGrisedaleIncomingCallTurn();
            CheckGrisedaleDeadline();
            return;
        }

        _commandHandler.HandleCommand(userAction);
        if (!IsGameEnded)
            GameClock.AdvanceTurn();
        ProcessGrisedaleIncomingCallTurn();
        CheckGrisedaleDeadline();
    }
}