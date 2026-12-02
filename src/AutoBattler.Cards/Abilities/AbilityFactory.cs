using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

/// <summary>Создаёт способность по строке из JSON (armor, thorns и т. д.).</summary>
public static class AbilityFactory
{
    private static readonly Dictionary<string, Func<int, IAbility>> Creators =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["armor"] = value => new ArmorAbility(value),
            ["sniper"] = value => new SniperAbility(value),
            ["ambush"] = value => new AmbushAbility(value),
            ["splash"] = value => new SplashAbility(value),
            ["thorns"] = value => new ThornsAbility(value),
        };

    /// <summary>Есть ли такая способность.</summary>
    public static bool IsKnown(string? type) =>
        !string.IsNullOrWhiteSpace(type) && Creators.ContainsKey(type.Trim());

    /// <summary>Создаёт способность по данным карты.</summary>
    /// <exception cref="ConfigurationException">Неизвестный тип или неверное число.</exception>
    public static IAbility Create(AbilityData data)
    {
        if (data == null) throw new ArgumentNullException(nameof(data));
        if (!IsKnown(data.Type)) throw new ConfigurationException($"Неизвестный тип способности '{data.Type}'.");

        try
        {
            return Creators[data.Type.Trim()](data.Value);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            throw new ConfigurationException($"Неверное значение способности '{data.Type}': {data.Value}.", ex);
        }
    }
}
