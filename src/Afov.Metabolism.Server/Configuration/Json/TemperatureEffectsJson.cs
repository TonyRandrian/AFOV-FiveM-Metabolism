using Afov.Metabolism.Core.Environment;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class TemperatureEffectsJson
{
    [JsonProperty(Required = Required.Always)]
    public string ThirstGaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public string HealthGaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public EffectRangeJson Thirst { get; set; } = new();

    [JsonProperty(Required = Required.Always)]
    public EffectRangeJson ColdDamage { get; set; } = new();

    [JsonProperty(Required = Required.Always)]
    public EffectRangeJson HeatDamage { get; set; } = new();


    public TemperatureEffectsSettings ToSettings()
    {
        return new TemperatureEffectsSettings(
            ThirstGaugeId,
            HealthGaugeId,
            Thirst.ToRange(),
            ColdDamage.ToRange(),
            HeatDamage.ToRange());
    }
}