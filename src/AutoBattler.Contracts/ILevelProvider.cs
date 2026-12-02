namespace AutoBattler.Contracts;

/// <summary>Источник уровней (levels.json).</summary>
public interface ILevelProvider
{
    /// <summary>Все уровни по порядку.</summary>
    IReadOnlyList<LevelInfo> GetAll();

    LevelInfo GetFirst();

    /// <exception cref="KeyNotFoundException">Такого уровня нет.</exception>
    LevelInfo GetById(int id);

    /// <summary>Следующий уровень или null, если этот последний.</summary>
    /// <exception cref="KeyNotFoundException">Такого уровня нет.</exception>
    LevelInfo? GetNext(int currentLevelId);
}
