using AutoBattler.Cards.Abilities;
using AutoBattler.Contracts;

namespace AutoBattler.Cards;

/// <summary>Делает бойцов из карт.</summary>
public sealed class UnitFactory
{
    private int _nextId = 1;

    /// <summary>Создаёт бойца из карты.</summary>
    public IUnit Create(Card card)
    {
        if (card == null) throw new ArgumentNullException(nameof(card));
        return new Unit(_nextId++, card, AbilityFactory.Create(card.Ability));
    }
}
