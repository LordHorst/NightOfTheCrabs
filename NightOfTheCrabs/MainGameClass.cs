using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;
namespace NightOfTheCrabs;

public class MainGameClass
{
    private readonly CommandHandler _commandHandler;
    private readonly bool _gameBeat;
    private bool _awaitingIntroContinue;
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

    public bool IsAwaitingIntroContinue => _awaitingIntroContinue;

    public void StartGame(bool consoleMode = false)
    {
        Story.TitleSequence();
        Story.IntroText();

        if (consoleMode)
        {
            TypeWriteLine("Press any key to continue");
            if (Console.IsInputRedirected)
                Console.ReadLine();
            else
                Console.ReadKey(intercept: true);
            Story.PostIntro();
            ShowStartingLocation();
        }
        else
        {
            TypeWriteLine("Press any key to continue");
            _awaitingIntroContinue = true;
            return;
        }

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

    public void ContinueAfterIntro()
    {
        if (!_awaitingIntroContinue)
            return;

        _awaitingIntroContinue = false;
        Story.PostIntro();
        ShowStartingLocation();
    }

    private void ShowStartingLocation()
    {
        // Force full description of starting location
        DescribeCurrentLocation(forceFullDescription: true);
        TypeWriteLine("What do you do?");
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