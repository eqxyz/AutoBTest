using AutoBattler.Contracts;

namespace AutoBattler.Game;

/// <summary>Игрок: имя, здоровье и колода.</summary>
public sealed class Player
{
    public Player(string name, int health, IDeck deck)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Player name is required.", nameof(name));
        if (health < 0) throw new ArgumentOutOfRangeException(nameof(health), "Health cannot be negative.");
        Name = name.Trim();
        Health = health;
        if (deck == null) throw new ArgumentNullException(nameof(deck));
        Deck = deck;
    }

    public string Name { get; }
    public int Health { get; private set; }
    public IDeck Deck { get; }
    public bool IsAlive => Health > 0;

    /// <summary>Отнимает здоровье, не ниже 0.</summary>
    /// <returns>Сколько реально потеряно.</returns>
    public int TakeDamage(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "Damage cannot be negative.");
        int lost = Math.Min(amount, Health);
        Health -= lost;
        return lost;
    }

    /// <summary>Имя и здоровье для экрана.</summary>
    public PlayerStatus ToStatus() => new(Name, Health);
}
