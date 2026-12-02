using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

/// <summary>Всплеск: после атаки бьёт следующего живого врага на Value урона.</summary>
public sealed class SplashAbility : AbilityBase
{
    public SplashAbility(int value) : base(value) { }

    public override string Name => "Всплеск";
    public override string Description => $"После атаки наносит {Value} урона следующему живому врагу.";

    public override IReadOnlyList<AbilityStrike> OnAttack(IUnit owner, IUnit target, IReadOnlyList<IUnit> enemies)
    {
        foreach (IUnit enemy in enemies)
        {
            if (enemy.IsAlive && enemy.Id != target.Id)
                return new[] { new AbilityStrike(enemy, Value) };
        }

        return base.OnAttack(owner, target, enemies);
    }
}
