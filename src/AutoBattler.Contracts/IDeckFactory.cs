namespace AutoBattler.Contracts;

/// <summary>Создаёт колоды.</summary>
public interface IDeckFactory
{
    /// <summary>Пустая колода.</summary>
    IDeck Create(int capacity);

    /// <summary>Собирает колоду по списку id карт (для загрузки сохранения).</summary>
    /// <exception cref="ArgumentException">Неизвестная карта или карт больше вместимости.</exception>
    IDeck Restore(int capacity, IEnumerable<string> cardIds);
}
