using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Effects;

public sealed class GaugeEffectRule
{
    public string GaugeId { get; }
    public BodyEffect Effect { get; }
    public EffectRange Range { get; }


    public GaugeEffectRule(string gaugeId, BodyEffect effect, EffectRange range)
    {
        GaugeId = Guard.NotBlank(gaugeId, nameof(gaugeId));
        Effect = effect;
        Range = Guard.NotNull(range, nameof(range));
    }
}
