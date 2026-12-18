using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Effects;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Characters;

public sealed class CharacterState
{
    public GaugeSet Gauges { get; }
    public BodyEffects Effects { get; } = new();
    public ActivityState Activity { get; } = new();


    public CharacterState(GaugeSet gauges)
    {
        Gauges = Guard.NotNull(gauges, nameof(gauges));
    }
}
