using AutoBattler.Cards;
using AutoBattler.Contracts;
using Xunit;

namespace AutoBattler.Cards.Tests;

public class UnitTests
{
    [Fact]
    public void NewUnit_HasFullHealthAndCardStats()
    {
        Unit unit = TestData.MakeUnit(1, health: 80, damage: 12);

        Assert.Equal(80, unit.CurrentHealth);
        Assert.Equal(80, unit.MaxHealth);
        Assert.Equal(12, unit.Damage);
        Assert.True(unit.IsAlive);
        Assert.Equal("Card c1", unit.Name);
    }

    [Fact]
    public void TakeDamage_ReducesHealthAndReturnsDealtDamage()
    {
        Unit unit = TestData.MakeUnit(1, health: 100);

        int dealt = unit.TakeDamage(30);

        Assert.Equal(30, dealt);
        Assert.Equal(70, unit.CurrentHealth);
    }

    [Fact]
    public void TakeDamage_Overkill_StopsAtZeroAndUnitDies()
    {
        Unit unit = TestData.MakeUnit(1, health: 20);

        int dealt = unit.TakeDamage(50);

        Assert.Equal(20, dealt);
        Assert.Equal(0, unit.CurrentHealth);
        Assert.False(unit.IsAlive);
    }

    [Fact]
    public void TakeDamage_NegativeAmount_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TestData.MakeUnit(1).TakeDamage(-1));
    }

    [Fact]
    public void ToSnapshot_CopiesCurrentStateAndDoesNotChangeLater()
    {
        Unit unit = TestData.MakeUnit(7, health: 100, damage: 15, type: "thorns");
        unit.TakeDamage(40);

        UnitSnapshot snapshot = unit.ToSnapshot();
        unit.TakeDamage(10);

        Assert.Equal(7, snapshot.UnitId);
        Assert.Equal(60, snapshot.CurrentHealth);
        Assert.Equal(100, snapshot.MaxHealth);
        Assert.Equal(15, snapshot.Damage);
        Assert.Equal("Шипы", snapshot.AbilityName);
        Assert.True(snapshot.IsAlive);
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new Unit(1, null!, new Abilities.ArmorAbility(1)));
        Assert.Throws<ArgumentNullException>(() => new Unit(1, TestData.MakeCard(), null!));
    }
}
