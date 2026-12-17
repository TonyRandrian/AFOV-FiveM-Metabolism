using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Effects;

namespace Afov.Metabolism.Core.Environment;

public sealed class TemperatureEffectsSettings
{
    public string ThirstGaugeId { get; }
    public string HealthGaugeId { get; }
    public EffectRange Thirst { get; }
    public EffectRange ColdDamage { get; }
    public EffectRange HeatDamage { get; }


    public TemperatureEffectsSettings(
        string thirstGaugeId,
        string healthGaugeId,
        EffectRange thirst,
        EffectRange coldDamage,
        EffectRange heatDamage)
    {
        ThirstGaugeId = Guard.NotBlank(thirstGaugeId, nameof(thirstGaugeId));
        HealthGaugeId = Guard.NotBlank(healthGaugeId, nameof(healthGaugeId));
        Thirst = Guard.NotNull(thirst, nameof(thirst));
        ColdDamage = Guard.NotNull(coldDamage, nameof(coldDamage));
        HeatDamage = Guard.NotNull(heatDamage, nameof(heatDamage));
    }
}