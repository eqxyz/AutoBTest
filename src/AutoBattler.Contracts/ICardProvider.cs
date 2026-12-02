namespace AutoBattler.Contracts;

/// <summary>Источник карт (cards.json).</summary>
public interface ICardProvider
{
    IReadOnlyList<Card> GetAll();

    /// <exception cref="KeyNotFoundException">Такой карты нет.</exception>
    Card GetById(string id);

    /// <summary>Карты, доступные на уровне.</summary>
    IReadOnlyList<Card> GetAvailableFor(LevelInfo level);
}
