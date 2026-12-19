using Afov.Metabolism.Core.Damage;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class DamageSourceRuleJson
{
    [JsonProperty(Required = Required.Always)]
    public string Source { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public float Multiplier { get; set; }


    public DamageSourceRule ToRule()
    {
        return new DamageSourceRule(Source, Multiplier);
    }
}
