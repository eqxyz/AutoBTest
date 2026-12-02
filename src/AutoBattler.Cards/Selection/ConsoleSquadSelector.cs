using AutoBattler.Cards.Abilities;
using AutoBattler.Contracts;

namespace AutoBattler.Cards.Selection;

/// <summary>Выбор отряда в консоли. Команды: номер карты, r1 (убрать), d (готово). Русские у и г тоже работают.</summary>
public sealed class ConsoleSquadSelector : ISquadSelector
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ConsoleSquadSelector(TextReader input, TextWriter output)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));
        _input = input;
        if (output == null) throw new ArgumentNullException(nameof(output));
        _output = output;
    }

    /// <exception cref="EndOfStreamException">Ввод закончился раньше, чем игрок подтвердил отряд.</exception>
    public void EditDeck(string playerName, IDeck deck, IReadOnlyList<Card> availableCards)
    {
        if (playerName == null) throw new ArgumentNullException(nameof(playerName));
        if (deck == null) throw new ArgumentNullException(nameof(deck));
        if (availableCards == null) throw new ArgumentNullException(nameof(availableCards));
        if (availableCards.Count == 0) throw new ArgumentException("Нет карт для выбора.", nameof(availableCards));

        while (true)
        {
            PrintState(playerName, deck, availableCards);

            string? line = _input.ReadLine();
            if (line == null) throw new EndOfStreamException("Ввод закончился, а отряд не подтверждён.");
            string command = line.Trim().ToLowerInvariant();

            if (command is "d" or "done" or "г" or "готово")
            {
                if (deck.IsFull) return;
                _output.WriteLine($"Отряд ещё не заполнен ({deck.Count}/{deck.Capacity}).");
            }
            else if (command.StartsWith('r') || command.StartsWith('у'))
            {
                RemoveCard(deck, command);
            }
            else
            {
                AddCard(deck, availableCards, command);
            }
        }
    }

    private void AddCard(IDeck deck, IReadOnlyList<Card> availableCards, string command)
    {
        if (!int.TryParse(command, out int number))
        {
            _output.WriteLine("Неизвестная команда. Введите номер карты, r<номер> или d.");
            return;
        }

        if (number < 1 || number > availableCards.Count)
        {
            _output.WriteLine($"Карты с номером {number} нет.");
            return;
        }

        if (deck.IsFull)
        {
            _output.WriteLine("Отряд заполнен. Уберите карту командой r<номер> или введите d.");
            return;
        }

        deck.Add(availableCards[number - 1]);
    }

    private void RemoveCard(IDeck deck, string command)
    {
        if (!int.TryParse(command[1..].Trim(), out int number))
        {
            _output.WriteLine("Формат: r<номер>, например r1.");
            return;
        }

        if (number < 1 || number > deck.Count)
        {
            _output.WriteLine($"В отряде нет места с номером {number}.");
            return;
        }

        deck.Remove(deck.Cards[number - 1].Id);
    }

    private void PrintState(string playerName, IDeck deck, IReadOnlyList<Card> availableCards)
    {
        _output.WriteLine();
        _output.WriteLine("----------------------------------------");
        _output.WriteLine($"{playerName.ToUpperInvariant()}: соберите отряд ({deck.Count}/{deck.Capacity})");
        _output.WriteLine("Доступные карты:");
        for (int i = 0; i < availableCards.Count; i++)
        {
            Card card = availableCards[i];
            IAbility ability = AbilityFactory.Create(card.Ability);
            _output.WriteLine(
                $"  {i + 1}) {card.Name,-10} здоровье {card.Health,-4} урон {card.Damage,-3} [{ability.Name}]");
            _output.WriteLine($"       {ability.Description}");
        }

        _output.WriteLine("Ваш отряд:");
        if (deck.Count == 0) _output.WriteLine("  (пусто)");
        for (int i = 0; i < deck.Count; i++)
            _output.WriteLine($"  {i + 1}) {deck.Cards[i].Name}");

        _output.WriteLine("Команды: номер карты: добавить | r<номер> (или у<номер>): убрать | d (или г): готово");
        _output.Write("> ");
    }
}
