using System.Text.Json;
using AutoBattler.Contracts;

namespace AutoBattler.Game;

/// <summary>Сохраняет игру в JSON. Сначала пишет во временный файл, потом заменяет основной.</summary>
public sealed class SaveService : ISaveService
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly string _path;

    public SaveService(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("Save path is required.", nameof(filePath));
        _path = filePath;
    }

    public bool HasSave => File.Exists(_path);

    public void Save(GameSave save)
    {
        if (save == null) throw new ArgumentNullException(nameof(save));

        string? directory = Path.GetDirectoryName(Path.GetFullPath(_path));
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        string temporary = _path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(save, JsonOptions));
        File.Move(temporary, _path, overwrite: true);
    }

    public GameSave Load()
    {
        if (!File.Exists(_path)) throw new SaveDataException("Файл сохранения не найден.");

        GameSave? save;
        try
        {
            save = JsonSerializer.Deserialize<GameSave>(File.ReadAllText(_path), JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new SaveDataException($"Файл сохранения повреждён: {ex.Message}", ex);
        }
        catch (IOException ex)
        {
            throw new SaveDataException($"Не удалось прочитать файл сохранения: {ex.Message}", ex);
        }

        if (save == null) throw new SaveDataException("Файл сохранения пуст.");
        if (save.Version != GameSave.CurrentVersion)
            throw new SaveDataException($"Версия сохранения {save.Version} не поддерживается (нужна {GameSave.CurrentVersion}).");
        if (save.Players == null) throw new SaveDataException("В сохранении нет игроков.");

        foreach (PlayerSave? player in save.Players)
        {
            if (player == null || player.DeckCardIds == null || string.IsNullOrWhiteSpace(player.Name))
                throw new SaveDataException("В сохранении есть неверная запись игрока.");
        }

        return save;
    }

    public void Delete()
    {
        if (File.Exists(_path)) File.Delete(_path);
    }
}
