using AutoBattler.Cards;
using AutoBattler.Contracts;
using Xunit;

namespace AutoBattler.Cards.Tests;

public class LevelProviderTests
{
    private static string Level(int id, int squad, string extra = "") =>
        "{ \"id\": " + id + ", \"name\": \"L" + id + "\", \"squadSize\": " + squad +
        ", \"startingHealth\": 30, \"damagePerSurvivor\": 5" + extra + " }";

    private static LevelProvider Load(params string[] levels) =>
        LevelProvider.FromJson("{ \"levels\": [ " + string.Join(", ", levels) + " ] }", TestData.Cards());

    [Fact]
    public void FromJson_LoadsLevelsSortedById()
    {
        LevelProvider provider = Load(Level(2, 3), Level(1, 2));

        Assert.Equal(new[] { 1, 2 }, provider.GetAll().Select(l => l.Id));
        Assert.Equal(1, provider.GetFirst().Id);
        Assert.Equal(30, provider.GetFirst().StartingHealth);
        Assert.Equal(5, provider.GetFirst().DamagePerSurvivor);
    }

    [Fact]
    public void GetNext_ReturnsFollowingLevelOrNullForLast()
    {
        LevelProvider provider = Load(Level(1, 2), Level(2, 3));

        Assert.Equal(2, provider.GetNext(1)!.Id);
        Assert.Null(provider.GetNext(2));
    }

    [Fact]
    public void GetById_Unknown_Throws()
    {
        Assert.Throws<KeyNotFoundException>(() => Load(Level(1, 2)).GetById(99));
        Assert.Throws<KeyNotFoundException>(() => Load(Level(1, 2)).GetNext(99));
    }

    [Fact]
    public void FromJson_AvailableCardIdsAreOptional()
    {
        LevelProvider provider = Load(
            Level(1, 2, ", \"availableCardIds\": [\"warrior\"]"),
            Level(2, 3));

        Assert.Equal(new[] { "warrior" }, provider.GetById(1).AvailableCardIds);
        Assert.Null(provider.GetById(2).AvailableCardIds);
    }

    [Fact]
    public void FromJson_SquadSizeCannotShrink()
    {
        var ex = Assert.Throws<ConfigurationException>(() => Load(Level(1, 3), Level(2, 2)));
        Assert.Contains("squadSize", ex.Message);
    }

    [Fact]
    public void FromJson_DuplicateIds_Throws()
    {
        Assert.Throws<ConfigurationException>(() => Load(Level(1, 2), Level(1, 3)));
    }

    [Fact]
    public void FromJson_UnknownCardInLevel_Throws()
    {
        var ex = Assert.Throws<ConfigurationException>(
            () => Load(Level(1, 2, ", \"availableCardIds\": [\"dragon\"]")));
        Assert.Contains("dragon", ex.Message);
    }

    [Fact]
    public void FromJson_SquadSizeMustBePositive()
    {
        Assert.Throws<ConfigurationException>(() => Load(Level(1, 0)));
    }

    [Fact]
    public void FromJson_DamagePerSurvivorMustBePositive()
    {
        string bad = "{ \"id\": 1, \"name\": \"L\", \"squadSize\": 2, \"startingHealth\": 30, \"damagePerSurvivor\": 0 }";
        Assert.Throws<ConfigurationException>(() => Load(bad));
    }

    [Fact]
    public void FromJson_BrokenJsonOrEmptyList_Throws()
    {
        Assert.Throws<ConfigurationException>(() => LevelProvider.FromJson("{ oops", TestData.Cards()));
        Assert.Throws<ConfigurationException>(() => LevelProvider.FromJson("{ \"levels\": [] }", TestData.Cards()));
    }

    [Fact]
    public void LoadFromFile_MissingFile_Throws()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        Assert.Throws<ConfigurationException>(() => LevelProvider.LoadFromFile(path, TestData.Cards()));
    }
}
