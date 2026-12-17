using Afov.Metabolism.Core.Effects;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class GaugeEffectRuleJson
{
    [JsonProperty(Required = Required.Always)]
    public string GaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public BodyEffect Effect { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float Start { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float Full { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float Strength { get; set; }


    public GaugeEffectRule ToRule()
    {
        return new GaugeEffectRule(GaugeId, Effect, new EffectRange(Start, Full, Strength));
    }
}