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
    public TemperatureEffectRangeJson Shiver { get; set; } = new();

    [JsonProperty(Required = Required.Always)]
    public TemperatureEffectRangeJson Slowdown { get; set; } = new();

    [JsonProperty(Required = Required.Always)]
    public TemperatureEffectRangeJson ColdDamage { get; set; } = new();

    [JsonProperty(Required = Required.Always)]
    public TemperatureEffectRangeJson Thirst { get; set; } = new();

    [JsonProperty(Required = Required.Always)]
    public TemperatureEffectRangeJson Blur { get; set; } = new();

    [JsonProperty(Required = Required.Always)]
    public TemperatureEffectRangeJson HeatDamage { get; set; } = new();


    public TemperatureEffectsSettings ToSettings()
    {
        return new TemperatureEffectsSettings(
            ThirstGaugeId,
            HealthGaugeId,
            Shiver.ToRange(),
            Slowdown.ToRange(),
            ColdDamage.ToRange(),
            Thirst.ToRange(),
            Blur.ToRange(),
            HeatDamage.ToRange());
    }
}
