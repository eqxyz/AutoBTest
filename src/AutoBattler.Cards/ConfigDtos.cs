namespace AutoBattler.Cards;

// Классы только для чтения JSON. Дальше из них делаются Card и LevelInfo.

internal sealed class CardsFileDto
{
    public List<CardDto?>? Cards { get; set; }
}

internal sealed class CardDto
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public AbilityDto? Ability { get; set; }
}

internal sealed class AbilityDto
{
    public string? Type { get; set; }
    public int Value { get; set; }
}

internal sealed class LevelsFileDto
{
    public List<LevelDto?>? Levels { get; set; }
}

internal sealed class LevelDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int SquadSize { get; set; }
    public int StartingHealth { get; set; }
    public int DamagePerSurvivor { get; set; }
    public List<string>? AvailableCardIds { get; set; }
}
