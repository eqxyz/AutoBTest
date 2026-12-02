using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

/// <summary>Засада: +Value урона по цели с полным здоровьем.</summary>
public sealed class AmbushAbility : AbilityBase
{
    public AmbushAbility(int value) : base(value) { }

    public override string Name => "Засада";
    public override string Description => $"+{Value} урона по цели с полным здоровьем.";

    public override int ModifyOutgoingDamage(IUnit owner, IUnit target, int damage) =>
        target.CurrentHealth == target.MaxHealth ? damage + Value : damage;
}
