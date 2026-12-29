using System.Globalization;
using System.Text.Json;
using static NightOfTheCrabs.Output;
using static NightOfTheCrabs.World.World;
namespace NightOfTheCrabs;

public class MainGameClass
{
    private readonly CommandHandler _commandHandler;
    private readonly bool _gameBeat;
    private readonly SaveManager _saveManager;
    private readonly List<string> _commandLog = [];
    private bool _awaitingIntroContinue;
    private bool _isReplaying;
    private int? _pendingOverwriteSlot;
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

    public MainGameClass(bool gameBeat, bool historyEnabled = false)
    {
        _gameBeat = gameBeat;
        _commandHandler = new CommandHandler(_direction);
        _saveManager = new SaveManager(historyEnabled);
        GameClock.Reset();
        InitializeNewGame();
    }

    public bool IsAwaitingIntroContinue => _awaitingIntroContinue;
    public event Action<IReadOnlyList<string>>? HistoryRestored;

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
            TypeWriteLine();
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
        if (HandleSaveCommand(userAction))
            return;

        if (IsGameEnded && normalizedInput is not ("quit" or "exit" or "score"))
        {
            TypeWriteLine("The story has ended.");
            return;
        }

        if (!_isReplaying)
            _commandLog.Add(userAction);

        var timeBeforeClockCommand = GameClock.CurrentTime;
        if (GameClock.HandleCommand(userAction))
        {
            ProcessGrisedaleIncomingCallTurn();
            if (GameClock.CurrentTime != timeBeforeClockCommand)
                ProcessHotelPeopleTurn();
            CheckGrisedaleDeadline();
            return;
        }

        _commandHandler.HandleCommand(userAction);
        if (_commandHandler.ConsumesTurn)
        {
            if (!IsGameEnded && !_commandHandler.DidSleepThisTurn)
                GameClock.AdvanceTurn();
            ProcessGrisedaleIncomingCallTurn();
            ProcessUnmannedAircraftTurn();
            ProcessHotelPeopleTurn();
            CheckGrisedaleDeadline();
        }
    }

    private bool HandleSaveCommand(string input)
    {
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (_pendingOverwriteSlot is { } pendingSlot)
        {
            if (input.Trim().Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                _pendingOverwriteSlot = null;
                SaveSlot(pendingSlot);
            }
            else if (input.Trim().Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                _pendingOverwriteSlot = null;
                TypeWriteLine("Save cancelled.");
            }
            else
            {
                TypeWriteLine("Please answer Yes or No.");
            }

            return true;
        }

        if (parts.Length == 0)
            return false;

        if (parts[0].Equals("save", StringComparison.OrdinalIgnoreCase))
        {
            if (parts.Length == 1)
            {
                TypeWriteLine("Use 'save <0-9>' to save the current game.");
                ListSaveSlots();
                return true;
            }

            if (parts.Length != 2 || !TryGetSaveSlot(parts[1], out var slot))
            {
                TypeWriteLine("Choose a save slot from 0 to 9.");
                return true;
            }

            if (_saveManager.HasSave(slot))
            {
                _pendingOverwriteSlot = slot;
                TypeWriteLine($"Slot {slot} already contains a save. Overwrite it? (Yes/No)");
            }
            else
            {
                SaveSlot(slot);
            }

            return true;
        }

        if (!parts[0].Equals("load", StringComparison.OrdinalIgnoreCase))
            return false;

        if (parts.Length != 2 || !TryGetSaveSlot(parts[1], out var loadSlot))
        {
            TypeWriteLine("Use 'load <0-9>' to load a saved game.");
            ListSaveSlots();
            return true;
        }

        LoadSlot(loadSlot);
        return true;
    }

    private void ListSaveSlots()
    {
        TypeWriteLine("Existing slots:");
        for (var slot = 0; slot < 10; slot++)
        {
            if (!_saveManager.HasSave(slot))
            {
                TypeWriteLine($"Slot {slot}: <empty>");
                continue;
            }

            try
            {
                var savedAt = _saveManager.GetSavedAt(slot);
                TypeWriteLine($"Slot {slot}: {savedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)}");
            }
            catch (Exception ex) when (ex is IOException or JsonException or InvalidDataException)
            {
                TypeWriteLine($"Slot {slot}: <invalid>");
                TypeWriteLine($"Could not read save slot {slot}: {ex.Message}");
            }
        }
    }

    private void SaveSlot(int slot)
    {
        try
        {
            _saveManager.Save(slot, _commandLog);
            TypeWriteLine($"Game saved in slot {slot}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            TypeWriteLine($"Could not save slot {slot}: {ex.Message}");
        }
    }

    private void LoadSlot(int slot)
    {
        if (!_saveManager.HasSave(slot))
        {
            TypeWriteLine($"Save slot {slot} is empty.");
            return;
        }

        GameSaveData data;
        try
        {
            data = _saveManager.Load(slot);
        }
        catch (Exception ex) when (ex is IOException or JsonException or InvalidDataException or UnauthorizedAccessException)
        {
            TypeWriteLine($"Could not load slot {slot}: {ex.Message}");
            return;
        }

        RestoreCommands(data.Commands);
        var history = _saveManager.RestoreHistory(data);
        HistoryRestored?.Invoke(history);
        TypeWriteLine($"Game loaded from slot {slot}.");
        DescribeCurrentLocation(forceFullDescription: true);
    }

    private void RestoreCommands(IReadOnlyList<string> commands)
    {
        var previousSuppression = SuppressOutput;
        SuppressOutput = true;
        _isReplaying = true;
        try
        {
            GameClock.Reset();
            Output.ResetTransientState();
            InitializeNewGame();
            DescribeCurrentLocation(forceFullDescription: true);
            _commandLog.Clear();

            foreach (var command in commands)
                ProcessPlayerAction(command);

            _commandLog.AddRange(commands);
        }
        finally
        {
            _isReplaying = false;
            SuppressOutput = previousSuppression;
            Output.ResetTransientState();
        }
    }

    private static bool TryGetSaveSlot(string text, out int slot) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out slot) && slot is >= 0 and <= 9;
}