namespace AutoBattler.Contracts;

/// <summary>Сторона в бою.</summary>
public enum BattleSide { First, Second }

/// <summary>Тип атаки.</summary>
public enum AttackKind
{
    /// <summary>Обычная атака.</summary>
    Normal,
    /// <summary>Удар от способности (Всплеск, Шипы).</summary>
    AbilityStrike
}

/// <summary>Карта из cards.json.</summary>
public sealed record Card(string Id, string Name, int Health, int Damage, AbilityData Ability);

/// <summary>Способность карты: тип и сила.</summary>
public sealed record AbilityData(string Type, int Value);

/// <summary>Удар от способности: кого и на сколько.</summary>
public sealed record AbilityStrike(IUnit Target, int Damage);

/// <summary>Уровень из levels.json. Пустой AvailableCardIds значит, что разрешены все карты.</summary>
public sealed record LevelInfo(
    int Id,
    string Name,
    int SquadSize,
    int StartingHealth,
    int DamagePerSurvivor,
    IReadOnlyList<string>? AvailableCardIds = null);

/// <summary>Копия состояния бойца в момент боя.</summary>
public sealed record UnitSnapshot(
    int UnitId, string Name, int CurrentHealth, int MaxHealth, int Damage, string AbilityName)
{
    /// <summary>Жив ли боец.</summary>
    public bool IsAlive => CurrentHealth > 0;
}

/// <summary>Одна атака в журнале боя. Target показан после удара.</summary>
public sealed record AttackEvent(
    int Turn,
    BattleSide AttackerSide,
    UnitSnapshot Attacker,
    UnitSnapshot Target,
    int DamageDealt,
    AttackKind Kind = AttackKind.Normal,
    IReadOnlyList<string>? AbilitiesTriggered = null)
{
    /// <summary>Кого ударили.</summary>
    public BattleSide TargetSide => AttackerSide == BattleSide.First ? BattleSide.Second : BattleSide.First;

    /// <summary>Погибла ли цель.</summary>
    public bool TargetDied => !Target.IsAlive;

    /// <summary>Какие способности сработали.</summary>
    public IReadOnlyList<string> Triggered => AbilitiesTriggered ?? Array.Empty<string>();
}

/// <summary>Результат боя.</summary>
public sealed record BattleResult(
    BattleSide Winner,
    IReadOnlyList<UnitSnapshot> FirstSurvivors,
    IReadOnlyList<UnitSnapshot> SecondSurvivors,
    IReadOnlyList<AttackEvent> Events)
{
    /// <summary>Проигравшая сторона.</summary>
    public BattleSide Loser => Winner == BattleSide.First ? BattleSide.Second : BattleSide.First;

    /// <summary>Выжившие победителя.</summary>
    public IReadOnlyList<UnitSnapshot> WinnerSurvivors =>
        Winner == BattleSide.First ? FirstSurvivors : SecondSurvivors;
}

/// <summary>Имя и здоровье игрока для экрана.</summary>
public sealed record PlayerStatus(string Name, int Health);

/// <summary>Итог игры. Если WinnerName равен null, то ничья.</summary>
public sealed record GameOutcome(PlayerStatus First, PlayerStatus Second, string? WinnerName)
{
    /// <summary>Ничья ли.</summary>
    public bool IsDraw => WinnerName == null;
}
