using AutoBattler.Cards;
using AutoBattler.Contracts;
using Xunit;

namespace AutoBattler.Cards.Tests;

public class DeckTests
{
    private static Deck NewDeck(int capacity = 3) => new(capacity, new UnitFactory());

    [Fact]
    public void Add_PutsCardsInOrder_AndTracksCountAndIsFull()
    {
        Deck deck = NewDeck(2);

        deck.Add(TestData.MakeCard("a"));
        Assert.False(deck.IsFull);
        deck.Add(TestData.MakeCard("b"));

        Assert.Equal(2, deck.Count);
        Assert.True(deck.IsFull);
        Assert.Equal(new[] { "a", "b" }, deck.CardIds);
    }

    [Fact]
    public void Add_WhenFull_Throws()
    {
        Deck deck = NewDeck(1);
        deck.Add(TestData.MakeCard("a"));

        Assert.Throws<InvalidOperationException>(() => deck.Add(TestData.MakeCard("b")));
        Assert.Equal(1, deck.Count);
    }

    [Fact]
    public void Add_AllowsDuplicates()
    {
        Deck deck = NewDeck(2);
        deck.Add(TestData.MakeCard("a"));
        deck.Add(TestData.MakeCard("a"));

        Assert.Equal(new[] { "a", "a" }, deck.CardIds);
    }

    [Fact]
    public void Remove_RemovesOnlyOneMatchingCard()
    {
        Deck deck = NewDeck(3);
        deck.Add(TestData.MakeCard("a"));
        deck.Add(TestData.MakeCard("b"));
        deck.Add(TestData.MakeCard("a"));

        Assert.True(deck.Remove("a"));

        Assert.Equal(new[] { "b", "a" }, deck.CardIds);
    }

    [Fact]
    public void Remove_UnknownId_ReturnsFalse()
    {
        Deck deck = NewDeck();
        deck.Add(TestData.MakeCard("a"));

        Assert.False(deck.Remove("zzz"));
        Assert.Equal(1, deck.Count);
    }

    [Fact]
    public void Clear_RemovesAllCards()
    {
        Deck deck = NewDeck();
        deck.Add(TestData.MakeCard("a"));

        deck.Clear();

        Assert.Equal(0, deck.Count);
    }

    [Fact]
    public void Resize_Bigger_AllowsMoreCards()
    {
        Deck deck = NewDeck(1);
        deck.Add(TestData.MakeCard("a"));

        deck.Resize(3);

        Assert.Equal(3, deck.Capacity);
        Assert.False(deck.IsFull);
        deck.Add(TestData.MakeCard("b"));
    }

    [Fact]
    public void Resize_SmallerThanCardCount_Throws()
    {
        Deck deck = NewDeck(3);
        deck.Add(TestData.MakeCard("a"));
        deck.Add(TestData.MakeCard("b"));

        Assert.Throws<ArgumentOutOfRangeException>(() => deck.Resize(1));
        Assert.Equal(3, deck.Capacity);
    }

    [Fact]
    public void Constructor_RejectsNonPositiveCapacity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NewDeck(0));
    }

    [Fact]
    public void Cards_IsReadOnlyView_NotTheInternalList()
    {
        Deck deck = NewDeck();
        deck.Add(TestData.MakeCard("a"));

        Assert.False(deck.Cards is List<Card>);
        Assert.Single(deck.Cards);
    }

    [Fact]
    public void CreateSquad_MakesOneFreshUnitPerCard_WithCardStatsAndAbility()
    {
        Deck deck = NewDeck();
        deck.Add(TestData.MakeCard("a", health: 80, damage: 12, type: "thorns"));
        deck.Add(TestData.MakeCard("b", health: 50, damage: 7, type: "armor"));

        IReadOnlyList<IUnit> squad = deck.CreateSquad();

        Assert.Equal(2, squad.Count);
        Assert.Equal(80, squad[0].CurrentHealth);
        Assert.Equal(12, squad[0].Damage);
        Assert.Equal("Шипы", squad[0].Ability.Name);
        Assert.Equal("Броня", squad[1].Ability.Name);
    }

    [Fact]
    public void CreateSquad_UnitsOfTheSameCardAreIndependent_AndHaveUniqueIds()
    {
        Deck deck = NewDeck(2);
        Card card = TestData.MakeCard("a", health: 100);
        deck.Add(card);
        deck.Add(card);

        IReadOnlyList<IUnit> squad = deck.CreateSquad();
        squad[0].TakeDamage(60);

        Assert.Equal(40, squad[0].CurrentHealth);
        Assert.Equal(100, squad[1].CurrentHealth);
        Assert.NotEqual(squad[0].Id, squad[1].Id);
    }

    [Fact]
    public void CreateSquad_CalledTwice_GivesFullHealthAgain()
    {
        Deck deck = NewDeck();
        deck.Add(TestData.MakeCard("a", health: 100));

        deck.CreateSquad()[0].TakeDamage(100);

        Assert.Equal(100, deck.CreateSquad()[0].CurrentHealth);
    }

    [Fact]
    public void CreateSquad_EmptyDeck_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => NewDeck().CreateSquad());
    }
}
