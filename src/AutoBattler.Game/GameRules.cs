using AutoBattler.Contracts;

namespace AutoBattler.Game;

/// <summary>Правила игры: штраф проигравшему, конец игры, победитель.</summary>
public static class GameRules
{
    /// <summary>Штраф проигравшему: выжившие победителя × урон за бойца.</summary>
    public static int CalculatePenalty(BattleResult result, LevelInfo level)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));
        if (level == null) throw new ArgumentNullException(nameof(level));
        return result.WinnerSurvivors.Count * level.DamagePerSurvivor;
    }

    /// <summary>Игра закончена, если кто-то погиб или уровни кончились.</summary>
    public static bool IsGameOver(Player first, Player second, LevelInfo? nextLevel) =>
        !first.IsAlive || !second.IsAlive || nextLevel == null;

    /// <summary>Определяет победителя. При равном здоровье ничья.</summary>
    public static GameOutcome DetermineOutcome(Player first, Player second)
    {
        string? winner;
        if (!first.IsAlive && !second.IsAlive) winner = null;
        else if (!first.IsAlive) winner = second.Name;
        else if (!second.IsAlive) winner = first.Name;
        else if (first.Health > second.Health) winner = first.Name;
        else if (second.Health > first.Health) winner = second.Name;
        else winner = null;

        return new GameOutcome(first.ToStatus(), second.ToStatus(), winner);
    }
}
