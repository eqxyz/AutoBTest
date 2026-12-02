using AutoBattler.Contracts;

namespace AutoBattler.Cards;

/// <summary>Колода игрока. Карт не больше, чем вместимость.</summary>
public sealed class Deck : IDeck
{
    private readonly List<Card> _cards = new();
    private readonly UnitFactory _unitFactory;

    public Deck(int capacity, UnitFactory unitFactory)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
        if (unitFactory == null) throw new ArgumentNullException(nameof(unitFactory));
        _unitFactory = unitFactory;
        Capacity = capacity;
    }

    public int Capacity { get; private set; }
    public int Count => _cards.Count;
    public bool IsFull => _cards.Count >= Capacity;
    public IReadOnlyList<Card> Cards => _cards.AsReadOnly();
    public IReadOnlyList<string> CardIds => _cards.Select(c => c.Id).ToList();

    public void Add(Card card)
    {
        if (card == null) throw new ArgumentNullException(nameof(card));
        if (IsFull) throw new InvalidOperationException("The deck is full.");
        _cards.Add(card);
    }

    public bool Remove(string cardId)
    {
        int index = _cards.FindIndex(c => c.Id == cardId);
        if (index < 0) return false;
        _cards.RemoveAt(index);
        return true;
    }

    public void Clear() => _cards.Clear();

    public void Resize(int newCapacity)
    {
        if (newCapacity < 1)
            throw new ArgumentOutOfRangeException(nameof(newCapacity), "Capacity must be at least 1.");
        if (newCapacity < _cards.Count)
            throw new ArgumentOutOfRangeException(nameof(newCapacity), "New capacity is smaller than the number of cards.");
        Capacity = newCapacity;
    }

    public IReadOnlyList<IUnit> CreateSquad()
    {
        if (_cards.Count == 0) throw new InvalidOperationException("Cannot create a squad from an empty deck.");
        return _cards.Select(card => _unitFactory.Create(card)).ToList();
    }
}
