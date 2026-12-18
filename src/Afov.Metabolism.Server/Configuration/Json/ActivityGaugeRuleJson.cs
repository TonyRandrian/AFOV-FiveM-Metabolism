using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Exertion;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class ActivityGaugeRuleJson
{
    [JsonProperty(Required = Required.Always)]
    public string GaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public PlayerActivity Activity { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float DrainPerSecond { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float RegenPerSecond { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float RegenDelaySeconds { get; set; }


    public ActivityGaugeRule ToRule()
    {
        return new ActivityGaugeRule(GaugeId, Activity, DrainPerSecond, RegenPerSecond, RegenDelaySeconds);
    }
}
