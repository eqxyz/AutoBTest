using AutoBattler.Cards;
using AutoBattler.Cards.Selection;
using AutoBattler.Contracts;
using Xunit;

namespace AutoBattler.Cards.Tests;

public class ConsoleSquadSelectorTests
{
    private static readonly IReadOnlyList<Card> Available = TestData.Cards().GetAll();

    private static (IDeck Deck, string Output) Run(string input, int capacity, Action<IDeck>? prepare = null)
    {
        IDeck deck = new DeckFactory(TestData.Cards()).Create(capacity);
        prepare?.Invoke(deck);
        var output = new StringWriter();
        new ConsoleSquadSelector(new StringReader(input), output).EditDeck("Alice", deck, Available);
        return (deck, output.ToString());
    }

    [Fact]
    public void ChoosingCardsByNumber_FillsDeckAndDoneFinishes()
    {
        var (deck, output) = Run("1\n2\nd\n", capacity: 2);

        Assert.Equal(new[] { "warrior", "archer" }, deck.CardIds);
        Assert.Contains("ALICE: соберите отряд", output);
    }

    [Fact]
    public void Done_WhenSquadNotFull_AsksToContinue()
    {
        var (deck, output) = Run("d\n1\nd\n", capacity: 1);

        Assert.Contains("не заполнен", output);
        Assert.Single(deck.Cards);
    }

    [Fact]
    public void InvalidInput_IsReportedAndIgnored()
    {
        var (deck, output) = Run("9\nabc\n1\nd\n", capacity: 1);

        Assert.Contains("Карты с номером 9 нет", output);
        Assert.Contains("Неизвестная команда", output);
        Assert.Equal(new[] { "warrior" }, deck.CardIds);
    }

    [Fact]
    public void AddingToFullSquad_IsRejected()
    {
        var (deck, output) = Run("1\n2\nd\n", capacity: 1);

        Assert.Contains("Отряд заполнен", output);
        Assert.Equal(new[] { "warrior" }, deck.CardIds);
    }

    [Fact]
    public void RemoveCommand_RemovesCardFromSquad()
    {
        var (deck, _) = Run("1\n2\nr1\n2\nd\n", capacity: 2);

        Assert.Equal(new[] { "archer", "archer" }, deck.CardIds);
    }

    [Fact]
    public void RemoveWithBadNumber_IsReported()
    {
        var (deck, output) = Run("1\nr5\nrx\nd\n", capacity: 1);

        Assert.Contains("нет места с номером 5", output);
        Assert.Contains("Формат", output);
        Assert.Single(deck.Cards);
    }

    [Fact]
    public void ExistingCardsInDeck_AreKeptAndShown()
    {
        var (deck, output) = Run("3\nd\n", capacity: 2, prepare: d => d.Add(Available[0]));

        Assert.Equal(new[] { "warrior", "tank" }, deck.CardIds);
        Assert.Contains("1) Warrior", output);
    }

    [Fact]
    public void InputEndsBeforeConfirmation_Throws()
    {
        Assert.Throws<EndOfStreamException>(() => Run("1\n", capacity: 2));
    }

    [Fact]
    public void RussianLetters_WorkAsCommands()
    {
        var (deck, _) = Run("1\n2\nу1\n2\nг\n", capacity: 2);

        Assert.Equal(new[] { "archer", "archer" }, deck.CardIds);
    }

    [Fact]
    public void RussianWordDone_FinishesWhenSquadIsFull()
    {
        var (deck, _) = Run("1\nготово\n", capacity: 1);

        Assert.Equal(new[] { "warrior" }, deck.CardIds);
    }

    [Fact]
    public void CardList_ShowsAbilityNameAndDescription()
    {
        var (_, output) = Run("1\nd\n", capacity: 1);

        Assert.Contains("[Броня]", output);
        Assert.Contains("[Снайпер]", output);
        Assert.Contains("Получает на 5 урона меньше", output);
    }
}
