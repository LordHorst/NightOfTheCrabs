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

    public MainWindow()
    {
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
            Text = GameClock.DisplayTime,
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

        _game = new MainGameClass(gameBeat: false);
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
        TypeWriteLine($"> {command}");
        _game.ProcessPlayerAction(command);
        _commandInput.Focus();
    }

    private void AppendOutput(string text)
    {
        _transcript.Text += text;
        _transcript.CaretIndex = _transcript.Text.Length;
    }

    private void UpdateClock(DateTime _) => _clock.Text = GameClock.DisplayTime;

    private void OnClosed(object? sender, EventArgs e)
    {
        TextWritten -= AppendOutput;
        ExitRequested -= Close;
        GameClock.TimeChanged -= UpdateClock;
    }
}
