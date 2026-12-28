using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using static NightOfTheCrabs.Output;

namespace NightOfTheCrabs;

public class MainWindow : Window
{
    private readonly TextBox _transcript;
    private readonly TextBlock _clock;
    private readonly TextBox _commandInput;
    private readonly MainGameClass _game;
    private readonly string _historyPath;
    private readonly List<string> _history = [];
    private int _historyIndex;
    private string _historyDraft = string.Empty;

    public MainWindow()
    {
        _historyPath = Path.Combine(AppContext.BaseDirectory, ".history");
        File.WriteAllText(_historyPath, string.Empty);

        Title = "Night of the Crabs";
        Width = 900;
        Height = 650;
        MinWidth = 540;
        MinHeight = 400;

        _transcript = new TextBox
        {
            IsReadOnly = true,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(12)
        };
        _clock = new TextBlock
        {
            Text = GameClock.GuiDisplayTime,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(12),
            FontSize = 16
        };
        _commandInput = new TextBox
        {
            PlaceholderText = "Enter a command...",
            Margin = new Thickness(12, 0, 6, 12)
        };
        _commandInput.KeyDown += OnCommandKeyDown;

        var sendButton = new Button
        {
            Content = "Send",
            Margin = new Thickness(6, 0, 12, 12),
            MinWidth = 80
        };
        sendButton.Click += (_, _) => SubmitCommand();

        var header = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,Auto"),
            Margin = new Thickness(12, 4)
        };
        var title = new TextBlock
        {
            Text = "Night of the Crabs",
            FontSize = 22,
            FontWeight = FontWeight.Bold,
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetColumn(_clock, 1);
        header.Children.Add(title);
        header.Children.Add(_clock);

        var commandBar = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,Auto")
        };
        Grid.SetColumn(sendButton, 1);
        commandBar.Children.Add(_commandInput);
        commandBar.Children.Add(sendButton);

        var layout = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*,Auto")
        };
        Grid.SetRow(_transcript, 1);
        Grid.SetRow(commandBar, 2);
        layout.Children.Add(header);
        layout.Children.Add(_transcript);
        layout.Children.Add(commandBar);
        Content = layout;

        TextWritten += AppendOutput;
        ExitRequested += Close;
        GameClock.TimeChanged += UpdateClock;
        Closed += OnClosed;

        _game = new MainGameClass(gameBeat: false, historyEnabled: true);
        _game.HistoryRestored += RestoreHistory;
        _game.StartGame();
        _commandInput.Focus();
    }

    private void OnCommandKeyDown(object? sender, KeyEventArgs e)
    {
        if (_game.IsAwaitingIntroContinue)
        {
            _commandInput.Clear();
            _game.ContinueAfterIntro();
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Up)
        {
            RecallPreviousCommand();
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Down)
        {
            RecallNextCommand();
            e.Handled = true;
            return;
        }

        if (e.Key != Key.Enter)
            return;

        SubmitCommand();
        e.Handled = true;
    }

    private void SubmitCommand()
    {
        var command = _commandInput.Text?.Trim();
        if (string.IsNullOrEmpty(command))
            return;

        _commandInput.Clear();
        File.AppendAllText(_historyPath, command + Environment.NewLine);
        _history.Add(command);
        _historyIndex = _history.Count;
        _historyDraft = string.Empty;
        TypeWriteLine($"> {command}");
        _game.ProcessPlayerAction(command);
        TypeWriteLine();
        _commandInput.Focus();
    }

    private void RecallPreviousCommand()
    {
        if (_history.Count == 0)
            return;

        if (_historyIndex == _history.Count)
            _historyDraft = _commandInput.Text ?? string.Empty;

        if (_historyIndex > 0)
            _historyIndex--;

        SetCommandInputText(_history[_historyIndex]);
    }

    private void RecallNextCommand()
    {
        if (_historyIndex >= _history.Count)
            return;

        _historyIndex++;
        SetCommandInputText(_historyIndex == _history.Count ? _historyDraft : _history[_historyIndex]);
    }

    private void SetCommandInputText(string text)
    {
        _commandInput.Text = text;
        _commandInput.CaretIndex = text.Length;
    }

    private void RestoreHistory(IReadOnlyList<string> commands)
    {
        _history.Clear();
        _history.AddRange(commands);
        _historyIndex = _history.Count;
        _historyDraft = string.Empty;
    }

    private void AppendOutput(string text)
    {
        _transcript.Text += text;
        _transcript.CaretIndex = _transcript.Text.Length;
    }

    private void UpdateClock(DateTime _) => _clock.Text = GameClock.GuiDisplayTime;

    private void OnClosed(object? sender, EventArgs e)
    {
        TextWritten -= AppendOutput;
        ExitRequested -= Close;
        GameClock.TimeChanged -= UpdateClock;
        _game.HistoryRestored -= RestoreHistory;
        File.Delete(_historyPath);
    }
}
