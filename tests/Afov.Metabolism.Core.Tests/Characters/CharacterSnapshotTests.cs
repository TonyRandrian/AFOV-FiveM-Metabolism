using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Characters.Snapshot;
using Afov.Metabolism.Core.Modifiers;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Tests.Characters;

public class CharacterSnapshotTests
{
    private static readonly GaugeDefinition Health = new("Health", 0f, 100f, 100f);
    private static readonly GaugeDefinition Hunger = new("Hunger", 0f, 100f, 100f);

    private readonly CharacterFactory _factory = new([Health, Hunger], "Health");

    [Fact]
    public void A_restored_character_has_the_same_gauges()
    {
        CharacterState character = _factory.CreateNew();
        character.Gauges.Get("Hunger").SetValue(30f);

        CharacterState restored = _factory.Restore(character.TakeSnapshot());

        Assert.Equal(30f, restored.Gauges.Get("Hunger").Value);
        Assert.Equal(100f, restored.Gauges.Get("Health").Value);
        Assert.False(restored.IsDead);
    }

    [Fact]
    public void A_snapshot_stays_the_same_when_the_character_changes()
    {
        CharacterState character = _factory.CreateNew();
        character.GaugeChanges.Start(new GaugeChange("poison", character.Gauges.Get("Health"), -1f, 60f));

        CharacterSnapshot snapshot = character.TakeSnapshot();
        character.GaugeChanges.Advance(10f);

        Assert.Equal(100f, snapshot.GaugeValues["Health"]);
        Assert.Equal(60f, Assert.Single(snapshot.GaugeChanges).RemainingSeconds);
    }

    [Fact]
    public void A_gradual_change_continues_where_it_stopped()
    {
        CharacterState character = _factory.CreateNew();
        character.GaugeChanges.Start(new GaugeChange("poison", character.Gauges.Get("Health"), -1f, 60f));
        character.GaugeChanges.Advance(10f);

        CharacterState restored = _factory.Restore(character.TakeSnapshot());
        restored.GaugeChanges.Advance(1000f);

        Assert.Equal(40f, restored.Gauges.Get("Health").Value);
        Assert.Empty(restored.GaugeChanges.Active);
    }

    [Fact]
    public void An_endless_change_is_not_saved()
    {
        CharacterState character = _factory.CreateNew();
        character.GaugeChanges.Start(new GaugeChange("bleeding", character.Gauges.Get("Health"), -1f, 0f));

        Assert.Empty(character.TakeSnapshot().GaugeChanges);
    }

    [Fact]
    public void A_dead_character_stays_dead_even_with_a_healing_change()
    {
        CharacterState character = _factory.CreateNew();
        character.Gauges.Get("Health").SetValue(0f);
        character.GaugeChanges.Start(new GaugeChange("healing", character.Gauges.Get("Health"), 5f, 60f));

        Assert.True(_factory.Restore(character.TakeSnapshot()).IsDead);
    }

    [Fact]
    public void A_gauge_added_since_the_snapshot_gets_its_initial_value()
    {
        CharacterSnapshot snapshot = _factory.CreateNew().TakeSnapshot();
        CharacterFactory newFactory = new([Health, Hunger, new GaugeDefinition("Stress", 0f, 100f, 25f)], "Health");

        Assert.Equal(25f, newFactory.Restore(snapshot).Gauges.Get("Stress").Value);
    }

    [Fact]
    public void A_gauge_removed_since_the_snapshot_is_ignored()
    {
        CharacterState character = _factory.CreateNew();
        character.GaugeChanges.Start(new GaugeChange("digestion", character.Gauges.Get("Hunger"), 1f, 60f));
        CharacterFactory newFactory = new([Health], "Health");

        CharacterState restored = newFactory.Restore(character.TakeSnapshot());

        Assert.Null(restored.Gauges.Find("Hunger"));
        Assert.Empty(restored.GaugeChanges.Active);
    }

    [Fact]
    public void A_value_above_the_new_maximum_is_lowered_to_it()
    {
        CharacterSnapshot snapshot = _factory.CreateNew().TakeSnapshot();
        CharacterFactory newFactory = new([Health, new GaugeDefinition("Hunger", 0f, 50f, 50f)], "Health");

        Assert.Equal(50f, newFactory.Restore(snapshot).Gauges.Get("Hunger").Value);
    }
}