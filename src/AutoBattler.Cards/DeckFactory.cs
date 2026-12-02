using AutoBattler.Contracts;

namespace AutoBattler.Cards;

/// <summary>Создаёт колоды, в том числе из списка id (для загрузки сохранения).</summary>
public sealed class DeckFactory : IDeckFactory
{
    private readonly ICardProvider _cards;
    private readonly UnitFactory _units;

    public DeckFactory(ICardProvider cards, UnitFactory? units = null)
    {
        if (cards == null) throw new ArgumentNullException(nameof(cards));
        _cards = cards;
        if (units == null)
            _units = new UnitFactory();
        else
            _units = units;
    }

    public IDeck Create(int capacity) => new Deck(capacity, _units);

    public IDeck Restore(int capacity, IEnumerable<string> cardIds)
    {
        if (cardIds == null) throw new ArgumentNullException(nameof(cardIds));
        var deck = new Deck(capacity, _units);
        foreach (string id in cardIds)
        {
            Card card;
            try
            {
                card = _cards.GetById(id);
            }
            catch (KeyNotFoundException)
            {
                throw new ArgumentException($"Неизвестная карта '{id}'.", nameof(cardIds));
            }

            if (deck.IsFull) throw new ArgumentException("Карт больше, чем вмещает колода.", nameof(cardIds));
            deck.Add(card);
        }

        return deck;
    }
}
