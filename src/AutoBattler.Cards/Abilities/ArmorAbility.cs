using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

/// <summary>Броня: урон по владельцу меньше на Value (минимум 1).</summary>
public sealed class ArmorAbility : AbilityBase
{
    public ArmorAbility(int value) : base(value) { }

    public override string Name => "Броня";
    public override string Description => $"Получает на {Value} урона меньше от каждого удара (но не меньше 1).";

    public override int ModifyIncomingDamage(IUnit owner, IUnit attacker, int damage) =>
        Math.Max(1, damage - Value);
}
