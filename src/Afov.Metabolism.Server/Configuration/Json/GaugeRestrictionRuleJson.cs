using Afov.Metabolism.Core.Effects;
using Afov.Metabolism.Core.Vitals;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class GaugeRestrictionRuleJson
{
    [JsonProperty(Required = Required.Always)]
    public string GaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public GaugeState MinState { get; set; }

    [JsonProperty(Required = Required.Always)]
    public ActionRestriction Restrictions { get; set; }


    public GaugeRestrictionRule ToRule()
    {
        return new GaugeRestrictionRule(GaugeId, MinState, Restrictions);
    }
}