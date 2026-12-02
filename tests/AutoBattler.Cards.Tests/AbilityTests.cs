using AutoBattler.Cards;
using AutoBattler.Cards.Abilities;
using AutoBattler.Contracts;
using Xunit;

namespace AutoBattler.Cards.Tests;

public class AbilityTests
{
    [Fact]
    public void Armor_ReducesIncomingDamage_ButNeverBelowOne()
    {
        IAbility armor = new ArmorAbility(5);
        Unit owner = TestData.MakeUnit(1);
        Unit attacker = TestData.MakeUnit(2);

        Assert.Equal(25, armor.ModifyIncomingDamage(owner, attacker, 30));
        Assert.Equal(1, armor.ModifyIncomingDamage(owner, attacker, 3));
        Assert.Equal(30, armor.ModifyOutgoingDamage(owner, attacker, 30));
        Assert.Empty(armor.OnDamaged(owner, attacker));
    }

    [Fact]
    public void Sniper_AddsDamage_OnlyWhenTargetHasHalfHealthOrLess()
    {
        IAbility sniper = new SniperAbility(15);
        Unit owner = TestData.MakeUnit(1);
        Unit target = TestData.MakeUnit(2, health: 60);

        Assert.Equal(30, sniper.ModifyOutgoingDamage(owner, target, 30));

        target.TakeDamage(29);
        Assert.Equal(31, target.CurrentHealth);
        Assert.Equal(30, sniper.ModifyOutgoingDamage(owner, target, 30));

        target.TakeDamage(1);
        Assert.Equal(30, target.CurrentHealth);
        Assert.Equal(45, sniper.ModifyOutgoingDamage(owner, target, 30));
    }

    [Fact]
    public void Ambush_AddsDamage_OnlyWhenTargetHasFullHealth()
    {
        IAbility ambush = new AmbushAbility(20);
        Unit owner = TestData.MakeUnit(1);
        Unit target = TestData.MakeUnit(2, health: 60);

        Assert.Equal(55, ambush.ModifyOutgoingDamage(owner, target, 35));

        target.TakeDamage(1);
        Assert.Equal(35, ambush.ModifyOutgoingDamage(owner, target, 35));
    }

    [Fact]
    public void Splash_HitsNextLivingEnemy_NotTheTarget()
    {
        IAbility splash = new SplashAbility(10);
        Unit owner = TestData.MakeUnit(1);
        Unit first = TestData.MakeUnit(2);
        Unit second = TestData.MakeUnit(3);
        Unit third = TestData.MakeUnit(4);

        var strikes = splash.OnAttack(owner, first, new IUnit[] { first, second, third });

        var strike = Assert.Single(strikes);
        Assert.Same(second, strike.Target);
        Assert.Equal(10, strike.Damage);
    }

    [Fact]
    public void Splash_SkipsDeadEnemies()
    {
        IAbility splash = new SplashAbility(10);
        Unit owner = TestData.MakeUnit(1);
        Unit first = TestData.MakeUnit(2);
        Unit dead = TestData.MakeUnit(3);
        Unit third = TestData.MakeUnit(4);
        dead.TakeDamage(1000);

        var strike = Assert.Single(splash.OnAttack(owner, first, new IUnit[] { first, dead, third }));

        Assert.Same(third, strike.Target);
    }

    [Fact]
    public void Splash_NoOtherEnemy_DoesNothing()
    {
        IAbility splash = new SplashAbility(10);
        Unit owner = TestData.MakeUnit(1);
        Unit only = TestData.MakeUnit(2);

        Assert.Empty(splash.OnAttack(owner, only, new IUnit[] { only }));
    }

    [Fact]
    public void Thorns_ReturnsStrikeAgainstAttacker()
    {
        IAbility thorns = new ThornsAbility(5);
        Unit owner = TestData.MakeUnit(1);
        Unit attacker = TestData.MakeUnit(2);

        var strike = Assert.Single(thorns.OnDamaged(owner, attacker));

        Assert.Same(attacker, strike.Target);
        Assert.Equal(5, strike.Damage);
        Assert.Equal(30, thorns.ModifyIncomingDamage(owner, attacker, 30));
    }

    [Fact]
    public void ZeroValue_IsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ArmorAbility(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ThornsAbility(-1));
    }

    [Theory]
    [InlineData("armor", "Броня")]
    [InlineData("SNIPER", "Снайпер")]
    [InlineData("Ambush", "Засада")]
    [InlineData("splash", "Всплеск")]
    [InlineData("thorns", "Шипы")]
    public void Factory_CreatesAbilityByType_IgnoringCase(string type, string expectedName)
    {
        IAbility ability = AbilityFactory.Create(new AbilityData(type, 5));

        Assert.Equal(expectedName, ability.Name);
        Assert.False(string.IsNullOrWhiteSpace(ability.Description));
        Assert.True(AbilityFactory.IsKnown(type));
    }

    [Fact]
    public void Factory_UnknownType_ThrowsConfigurationException()
    {
        Assert.False(AbilityFactory.IsKnown("fireball"));
        Assert.False(AbilityFactory.IsKnown(null));
        Assert.Throws<ConfigurationException>(() => AbilityFactory.Create(new AbilityData("fireball", 5)));
    }

    [Fact]
    public void Factory_InvalidValue_ThrowsConfigurationException()
    {
        Assert.Throws<ConfigurationException>(() => AbilityFactory.Create(new AbilityData("armor", 0)));
    }
}
