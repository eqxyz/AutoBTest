using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

/// <summary>Базовый класс для способностей. По умолчанию ничего не меняет, каждая способность переопределяет нужный метод.</summary>
public abstract class AbilityBase : IAbility
{
    private static readonly IReadOnlyList<AbilityStrike> NoStrikes = Array.Empty<AbilityStrike>();

    protected AbilityBase(int value)
    {
        if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Ability value must be greater than 0.");
        Value = value;
    }

    public abstract string Name { get; }
    public abstract string Description { get; }

    /// <summary>Число способности из cards.json.</summary>
    protected int Value { get; }

    public virtual int ModifyOutgoingDamage(IUnit owner, IUnit target, int damage) => damage;

    public virtual int ModifyIncomingDamage(IUnit owner, IUnit attacker, int damage) => damage;

    public virtual IReadOnlyList<AbilityStrike> OnAttack(IUnit owner, IUnit target, IReadOnlyList<IUnit> enemies) =>
        NoStrikes;

    public virtual IReadOnlyList<AbilityStrike> OnDamaged(IUnit owner, IUnit attacker) => NoStrikes;
}
