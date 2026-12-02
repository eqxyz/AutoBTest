namespace AutoBattler.Contracts;

/// <summary>Колода игрока.</summary>
public interface IDeck
{
    int Capacity { get; }
    int Count { get; }
    bool IsFull { get; }
    IReadOnlyList<Card> Cards { get; }

    /// <summary>Id карт по порядку (нужно для сохранения).</summary>
    IReadOnlyList<string> CardIds { get; }

    /// <summary>Добавляет карту.</summary>
    /// <exception cref="InvalidOperationException">Колода заполнена.</exception>
    void Add(Card card);

    /// <summary>Убирает одну карту с таким id.</summary>
    /// <returns>true, если карта нашлась.</returns>
    bool Remove(string cardId);

    void Clear();

    /// <summary>Меняет вместимость.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Меньше 1 или меньше числа карт в колоде.</exception>
    void Resize(int newCapacity);

    /// <summary>Создаёт бойцов, по одному на карту.</summary>
    /// <exception cref="InvalidOperationException">Колода пустая.</exception>
    IReadOnlyList<IUnit> CreateSquad();
}
