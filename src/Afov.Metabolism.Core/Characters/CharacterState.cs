using System.Linq;

using Afov.Metabolism.Core.Characters.Snapshot;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Effects;
using Afov.Metabolism.Core.Modifiers;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Characters;

public sealed class CharacterState
{
    public GaugeSet Gauges { get; }
    public BodyEffects Effects { get; } = new();
    public ActivityState Activity { get; } = new();
    public GaugeChanges GaugeChanges { get; } = new();
    public float ClothingCelsius { get; private set; }
    public bool IsDead { get; private set; }


    public CharacterState(GaugeSet gauges)
    {
        Gauges = Guard.NotNull(gauges, nameof(gauges));
    }

    public void Wear(float clothingCelsius)
    {
        ClothingCelsius = Guard.NotNegative(clothingCelsius, nameof(clothingCelsius));
    }

    public void Die()
    {
        IsDead = true;
    }

    /// The endless changes are left out: 
    /// only the resource that started them knows when to stop them
    public CharacterSnapshot TakeSnapshot()
    {
        return new CharacterSnapshot(
            Gauges.All.ToDictionary(gauge => gauge.Id, gauge => gauge.Value),
            [
                .. GaugeChanges.Active
                    .Where(change => !change.IsEndless)
                    .Select(change => new GaugeChangeSnapshot(
                        change.Id, change.Gauge.Id, change.AmountPerSecond, change.RemainingSeconds))
            ]);
    }

    public void Revive()
    {
        foreach (Gauge gauge in Gauges.All)
            gauge.Reset();

        GaugeChanges.Clear();

        Activity.Set(PlayerActivity.None);
        IsDead = false;
    }
}
