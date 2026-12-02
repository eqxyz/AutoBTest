using AutoBattler.Cards;
using AutoBattler.Contracts;
using Xunit;

namespace AutoBattler.Cards.Tests;

public class DeckFactoryTests
{
    [Fact]
    public void Create_GivesEmptyDeckWithCapacity()
    {
        IDeck deck = new DeckFactory(TestData.Cards()).Create(4);

        Assert.Equal(4, deck.Capacity);
        Assert.Equal(0, deck.Count);
    }

    [Fact]
    public void Restore_BuildsDeckFromCardIdsInOrder()
    {
        IDeck deck = new DeckFactory(TestData.Cards()).Restore(3, new[] { "tank", "warrior", "tank" });

        Assert.Equal(new[] { "tank", "warrior", "tank" }, deck.CardIds);
        Assert.Equal(180, deck.Cards[0].Health);
        Assert.Equal(3, deck.Capacity);
    }

    [Fact]
    public void Restore_UnknownCardId_ThrowsArgumentException()
    {
        var factory = new DeckFactory(TestData.Cards());

        var ex = Assert.Throws<ArgumentException>(() => factory.Restore(2, new[] { "warrior", "ghost" }));
        Assert.Contains("ghost", ex.Message);
    }

    [Fact]
    public void Restore_MoreCardsThanCapacity_ThrowsArgumentException()
    {
        var factory = new DeckFactory(TestData.Cards());

        Assert.Throws<ArgumentException>(() => factory.Restore(1, new[] { "warrior", "tank" }));
    }

    [Fact]
    public void Restore_InvalidCapacity_ThrowsArgumentException()
    {
        var factory = new DeckFactory(TestData.Cards());

        Assert.Throws<ArgumentOutOfRangeException>(() => factory.Restore(0, Array.Empty<string>()));
    }

    [Fact]
    public void DecksFromOneFactory_ProduceUnitsWithDifferentIds()
    {
        var factory = new DeckFactory(TestData.Cards());
        IDeck first = factory.Restore(1, new[] { "warrior" });
        IDeck second = factory.Restore(1, new[] { "warrior" });

        Assert.NotEqual(first.CreateSquad()[0].Id, second.CreateSquad()[0].Id);
    }
}
