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

    public void Revive()
    {
        foreach (Gauge gauge in Gauges.All)
            gauge.Reset();

        GaugeChanges.Clear();

        Activity.Set(PlayerActivity.None);
        IsDead = false;
    }
}
