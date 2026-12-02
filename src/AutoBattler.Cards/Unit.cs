using AutoBattler.Contracts;

namespace AutoBattler.Cards;

/// <summary>Боец в бою. Здоровье меняется только через <see cref="TakeDamage"/>.</summary>
public sealed class Unit : IUnit
{
    private readonly Card _card;

    public Unit(int id, Card card, IAbility ability)
    {
        if (card == null) throw new ArgumentNullException(nameof(card));
        _card = card;
        if (ability == null) throw new ArgumentNullException(nameof(ability));
        Ability = ability;
        Id = id;
        CurrentHealth = card.Health;
    }

    public int Id { get; }
    public string Name => _card.Name;
    public int MaxHealth => _card.Health;
    public int CurrentHealth { get; private set; }
    public int Damage => _card.Damage;
    public bool IsAlive => CurrentHealth > 0;
    public IAbility Ability { get; }

    /// <inheritdoc />
    public int TakeDamage(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "Damage cannot be negative.");
        int dealt = Math.Min(amount, CurrentHealth);
        CurrentHealth -= dealt;
        return dealt;
    }

    /// <inheritdoc />
    public UnitSnapshot ToSnapshot() =>
        new(Id, Name, CurrentHealth, MaxHealth, Damage, Ability.Name);
}
