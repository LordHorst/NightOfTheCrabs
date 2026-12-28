using System.Text.Json;

namespace NightOfTheCrabs;

internal sealed class SaveManager
{
    private const int FormatVersion = 1;
    private readonly string _saveDirectory = Path.Combine(AppContext.BaseDirectory, "saves");
    private readonly string _historyPath = Path.Combine(AppContext.BaseDirectory, ".history");
    private readonly bool _historyEnabled;

    internal SaveManager(bool historyEnabled)
    {
        _historyEnabled = historyEnabled;
    }

    internal bool HasSave(int slot) => File.Exists(GetSavePath(slot));

    internal DateTime GetSavedAt(int slot) => Load(slot).SavedAt;

    internal void Save(int slot, IReadOnlyList<string> commands)
    {
        var directory = GetSlotDirectory(slot);
        Directory.CreateDirectory(directory);

        var data = new GameSaveData
        {
            FormatVersion = FormatVersion,
            SavedAt = DateTime.Now,
            Commands = commands.ToList(),
            HistoryContent = _historyEnabled && File.Exists(_historyPath)
                ? File.ReadAllText(_historyPath)
                : string.Empty
        };

        var savedHistoryPath = Path.Combine(directory, ".history");
        if (_historyEnabled)
            File.WriteAllText(savedHistoryPath, data.HistoryContent);
        else
            File.Delete(savedHistoryPath);

        var savePath = GetSavePath(slot);
        var temporaryPath = savePath + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        }));
        File.Move(temporaryPath, savePath, overwrite: true);
    }

    internal GameSaveData Load(int slot)
    {
        var savePath = GetSavePath(slot);
        if (!File.Exists(savePath))
            throw new FileNotFoundException($"Save slot {slot} is empty.", savePath);

        var data = JsonSerializer.Deserialize<GameSaveData>(File.ReadAllText(savePath)) ??
                   throw new InvalidDataException($"Save slot {slot} is invalid.");

        if (data.FormatVersion != FormatVersion || data.SavedAt == default ||
            data.Commands == null || data.Commands.Any(command => command == null) ||
            data.HistoryContent == null)
            throw new InvalidDataException($"Save slot {slot} has an unsupported or invalid format.");

        return data;
    }

    internal IReadOnlyList<string> RestoreHistory(GameSaveData data)
    {
        if (!_historyEnabled)
            return [];

        File.WriteAllText(_historyPath, data.HistoryContent);
        return File.ReadAllLines(_historyPath);
    }

    private string GetSavePath(int slot) =>
        Path.Combine(GetSlotDirectory(slot), "save.json");

    private string GetSlotDirectory(int slot)
    {
        if (slot is < 0 or > 9)
            throw new ArgumentOutOfRangeException(nameof(slot), "Save slots must be from 0 to 9.");

        return Path.Combine(_saveDirectory, slot.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }
}

internal sealed class GameSaveData
{
    public int FormatVersion { get; set; }
    public DateTime SavedAt { get; set; }
    public List<string> Commands { get; set; } = [];
    public string HistoryContent { get; set; } = string.Empty;
}
