namespace AutoBattler.Contracts;

/// <summary>Боец в бою.</summary>
public interface IUnit
{
    /// <summary>Номер бойца.</summary>
    int Id { get; }
    string Name { get; }
    int MaxHealth { get; }
    int CurrentHealth { get; }
    int Damage { get; }
    bool IsAlive { get; }

    /// <summary>Способность бойца.</summary>
    IAbility Ability { get; }

    /// <summary>Получает урон, здоровье не ниже 0.</summary>
    /// <returns>Сколько урона реально получено.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Урон меньше 0.</exception>
    int TakeDamage(int amount);

    /// <summary>Копия состояния бойца.</summary>
    UnitSnapshot ToSnapshot();
}
