using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Effects;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class GaugeInfluenceRuleJson
{
    [JsonProperty(Required = Required.Always)]
    public string SourceGaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public string TargetGaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public float Start { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float Full { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float DrainPerSecond { get; set; }
    public PlayerActivity Activity { get; set; }


    public GaugeInfluenceRule ToRule()
    {
        return new GaugeInfluenceRule(
            SourceGaugeId, 
            TargetGaugeId, 
            new EffectRange(Start, Full, DrainPerSecond),
            Activity);
    }
}
