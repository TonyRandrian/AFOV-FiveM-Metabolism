using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Environment;

public sealed class TemperatureEffectsSettings
{
    public string ThirstGaugeId { get; }
    public string HealthGaugeId { get; }
    public TemperatureEffectRange Shiver { get; }
    public TemperatureEffectRange Slowdown { get; }
    public TemperatureEffectRange ColdDamage { get; }
    public TemperatureEffectRange Thirst { get; }
    public TemperatureEffectRange Blur { get; }
    public TemperatureEffectRange HeatDamage { get; }


    public TemperatureEffectsSettings(
        string thirstGaugeId,
        string healthGaugeId,
        TemperatureEffectRange shiver,
        TemperatureEffectRange slowdown,
        TemperatureEffectRange coldDamage,
        TemperatureEffectRange thirst,
        TemperatureEffectRange blur,
        TemperatureEffectRange heatDamage)
    {
        ThirstGaugeId = Guard.NotBlank(thirstGaugeId, nameof(thirstGaugeId));
        HealthGaugeId = Guard.NotBlank(healthGaugeId, nameof(healthGaugeId));
        Shiver = Guard.NotNull(shiver, nameof(shiver));
        Slowdown = Guard.NotNull(slowdown, nameof(slowdown));
        ColdDamage = Guard.NotNull(coldDamage, nameof(coldDamage));
        Thirst = Guard.NotNull(thirst, nameof(thirst));
        Blur = Guard.NotNull(blur, nameof(blur));
        HeatDamage = Guard.NotNull(heatDamage, nameof(heatDamage));
    }
}
