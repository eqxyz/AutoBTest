namespace AutoBattler.Contracts;

/// <summary>Способность бойца. Сама ничего не меняет, только возвращает значения, применяет их <see cref="IBattleService"/>.</summary>
public interface IAbility
{
    /// <summary>Название способности.</summary>
    string Name { get; }

    /// <summary>Описание для игрока.</summary>
    string Description { get; }

    /// <summary>Меняет урон, который наносит владелец.</summary>
    int ModifyOutgoingDamage(IUnit owner, IUnit target, int damage);

    /// <summary>Меняет урон, который получает владелец.</summary>
    int ModifyIncomingDamage(IUnit owner, IUnit attacker, int damage);

    /// <summary>Дополнительные удары после атаки владельца. В enemies живые враги.</summary>
    IReadOnlyList<AbilityStrike> OnAttack(IUnit owner, IUnit target, IReadOnlyList<IUnit> enemies);

    /// <summary>Дополнительные удары, когда владельца ударили и он выжил.</summary>
    IReadOnlyList<AbilityStrike> OnDamaged(IUnit owner, IUnit attacker);
}
