using System.Text.Json;
using AutoBattler.Contracts;

namespace AutoBattler.Cards;

/// <summary>Читает уровни из levels.json и проверяет их.</summary>
public sealed class LevelProvider : ILevelProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly List<LevelInfo> _levels;

    private LevelProvider(List<LevelInfo> levels)
    {
        _levels = levels;
    }

    /// <summary>Читает уровни из файла.</summary>
    /// <exception cref="ConfigurationException">Нет файла или неверные данные.</exception>
    public static LevelProvider LoadFromFile(string path, ICardProvider cards)
    {
        if (!File.Exists(path)) throw new ConfigurationException($"Файл уровней не найден: {path}");
        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (IOException ex)
        {
            throw new ConfigurationException($"Не удалось прочитать файл уровней: {ex.Message}", ex);
        }

        return FromJson(json, cards);
    }

    /// <summary>Читает уровни из текста JSON.</summary>
    /// <exception cref="ConfigurationException">Неверный JSON или данные.</exception>
    public static LevelProvider FromJson(string json, ICardProvider cards)
    {
        if (cards == null) throw new ArgumentNullException(nameof(cards));

        LevelsFileDto? file;
        try
        {
            file = JsonSerializer.Deserialize<LevelsFileDto>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new ConfigurationException($"levels.json содержит ошибку: {ex.Message}", ex);
        }

        if (file == null || file.Levels == null || file.Levels.Count == 0)
            throw new ConfigurationException("В levels.json должен быть непустой список 'levels'.");

        var knownCards = new HashSet<string>(cards.GetAll().Select(c => c.Id), StringComparer.OrdinalIgnoreCase);
        var ids = new HashSet<int>();
        var levels = new List<LevelInfo>();

        for (int i = 0; i < file.Levels.Count; i++)
        {
            LevelDto? dto = file.Levels[i];
            string place = $"levels[{i}]";

            if (dto == null) throw new ConfigurationException($"{place}: пустая запись уровня.");
            if (string.IsNullOrWhiteSpace(dto.Name)) throw new ConfigurationException($"{place}: нужно поле 'name'.");
            if (dto.SquadSize < 1) throw new ConfigurationException($"{place} (id {dto.Id}): 'squadSize' должно быть не меньше 1.");
            if (dto.StartingHealth < 1) throw new ConfigurationException($"{place} (id {dto.Id}): 'startingHealth' должно быть не меньше 1.");
            if (dto.DamagePerSurvivor < 1) throw new ConfigurationException($"{place} (id {dto.Id}): 'damagePerSurvivor' должно быть не меньше 1.");
            if (!ids.Add(dto.Id)) throw new ConfigurationException($"{place}: id уровня {dto.Id} повторяется.");

            if (dto.AvailableCardIds != null)
            {
                foreach (string cardId in dto.AvailableCardIds)
                {
                    if (!knownCards.Contains(cardId))
                        throw new ConfigurationException($"{place} (id {dto.Id}): неизвестная карта '{cardId}'.");
                }
            }

            levels.Add(new LevelInfo(
                dto.Id,
                dto.Name.Trim(),
                dto.SquadSize,
                dto.StartingHealth,
                dto.DamagePerSurvivor,
                dto.AvailableCardIds?.ToList()));
        }

        levels = levels.OrderBy(l => l.Id).ToList();

        for (int i = 1; i < levels.Count; i++)
        {
            if (levels[i].SquadSize < levels[i - 1].SquadSize)
                throw new ConfigurationException(
                    $"Уровень {levels[i].Id}: 'squadSize' не может быть меньше, чем на уровне {levels[i - 1].Id}.");
        }

        return new LevelProvider(levels);
    }

    public IReadOnlyList<LevelInfo> GetAll() => _levels.AsReadOnly();

    public LevelInfo GetFirst() => _levels[0];

    public LevelInfo GetById(int id) =>
        _levels.FirstOrDefault(l => l.Id == id) ?? throw new KeyNotFoundException($"Уровень {id} не найден.");

    public LevelInfo? GetNext(int currentLevelId)
    {
        int index = _levels.FindIndex(l => l.Id == currentLevelId);
        if (index < 0) throw new KeyNotFoundException($"Уровень {currentLevelId} не найден.");
        return index + 1 < _levels.Count ? _levels[index + 1] : null;
    }
}
