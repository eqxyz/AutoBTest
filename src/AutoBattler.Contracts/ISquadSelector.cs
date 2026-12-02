namespace AutoBattler.Contracts;

/// <summary>Выбор отряда игроком.</summary>
public interface ISquadSelector
{
    /// <summary>Игрок собирает отряд. Метод заканчивается, когда отряд полный и игрок подтвердил.</summary>
    void EditDeck(string playerName, IDeck deck, IReadOnlyList<Card> availableCards);
}
