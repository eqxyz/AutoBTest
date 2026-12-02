using System.Text.Json;
using AutoBattler.Cards.Abilities;
using AutoBattler.Contracts;

namespace AutoBattler.Cards;

/// <summary>Читает карты из cards.json и проверяет их.</summary>
public sealed class CardProvider : ICardProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly List<Card> _cards;
    private readonly Dictionary<string, Card> _byId;

    private CardProvider(List<Card> cards)
    {
        _cards = cards;
        _byId = cards.ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Читает карты из файла.</summary>
    /// <exception cref="ConfigurationException">Нет файла или неверные данные.</exception>
    public static CardProvider LoadFromFile(string path)
    {
        if (!File.Exists(path)) throw new ConfigurationException($"Файл карт не найден: {path}");
        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (IOException ex)
        {
            throw new ConfigurationException($"Не удалось прочитать файл карт: {ex.Message}", ex);
        }

        return FromJson(json);
    }

    /// <summary>Читает карты из текста JSON.</summary>
    /// <exception cref="ConfigurationException">Неверный JSON или данные.</exception>
    public static CardProvider FromJson(string json)
    {
        CardsFileDto? file;
        try
        {
            file = JsonSerializer.Deserialize<CardsFileDto>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new ConfigurationException($"cards.json содержит ошибку: {ex.Message}", ex);
        }

        if (file == null || file.Cards == null || file.Cards.Count == 0)
            throw new ConfigurationException("В cards.json должен быть непустой список 'cards'.");

        var cards = new List<Card>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < file.Cards.Count; i++)
        {
            CardDto? dto = file.Cards[i];
            string place = $"cards[{i}]";

            if (dto == null) throw new ConfigurationException($"{place}: пустая запись карты.");
            if (string.IsNullOrWhiteSpace(dto.Id)) throw new ConfigurationException($"{place}: нужно поле 'id'.");
            if (string.IsNullOrWhiteSpace(dto.Name)) throw new ConfigurationException($"{place}: нужно поле 'name'.");
            if (dto.Health <= 0) throw new ConfigurationException($"{place} ({dto.Id}): 'health' должно быть больше 0.");
            if (dto.Damage <= 0) throw new ConfigurationException($"{place} ({dto.Id}): 'damage' должно быть больше 0.");
            if (dto.Ability == null) throw new ConfigurationException($"{place} ({dto.Id}): нужно поле 'ability'.");
            if (!AbilityFactory.IsKnown(dto.Ability.Type))
                throw new ConfigurationException($"{place} ({dto.Id}): неизвестный тип способности '{dto.Ability.Type}'.");
            if (dto.Ability.Value <= 0)
                throw new ConfigurationException($"{place} ({dto.Id}): 'value' способности должно быть больше 0.");
            if (!ids.Add(dto.Id)) throw new ConfigurationException($"{place}: id карты '{dto.Id}' повторяется.");

            cards.Add(new Card(
                dto.Id.Trim(),
                dto.Name.Trim(),
                dto.Health,
                dto.Damage,
                new AbilityData(dto.Ability.Type!.Trim().ToLowerInvariant(), dto.Ability.Value)));
        }

        return new CardProvider(cards);
    }

    public IReadOnlyList<Card> GetAll() => _cards.AsReadOnly();

    public Card GetById(string id)
    {
        if (id == null) throw new ArgumentNullException(nameof(id));
        return _byId.TryGetValue(id, out Card? card)
            ? card
            : throw new KeyNotFoundException($"Карта '{id}' не найдена.");
    }

    public IReadOnlyList<Card> GetAvailableFor(LevelInfo level)
    {
        if (level == null) throw new ArgumentNullException(nameof(level));
        if (level.AvailableCardIds == null || level.AvailableCardIds.Count == 0) return GetAll();

        var allowed = new HashSet<string>(level.AvailableCardIds, StringComparer.OrdinalIgnoreCase);
        return _cards.Where(c => allowed.Contains(c.Id)).ToList();
    }
}
