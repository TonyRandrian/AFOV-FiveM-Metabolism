using Afov.Metabolism.Core.Effects;
using Afov.Metabolism.Core.Vitals;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class GaugeAnimationRuleJson
{
    [JsonProperty(Required = Required.Always)]
    public string GaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public GaugeState MinState { get; set; }

    public string? WalkStyle { get; set; }

    public string? AnimationDictionary { get; set; }

    public string? AnimationClip { get; set; }

    public float IntervalSeconds { get; set; }

    [JsonProperty(Required = Required.Always)]
    public int Priority { get; set; }


    public GaugeAnimationRule ToRule()
    {
        BodyAnimation? animation = AnimationDictionary is null && AnimationClip is null
            ? null
            : new BodyAnimation(AnimationDictionary!, AnimationClip!, IntervalSeconds);

        return new GaugeAnimationRule(GaugeId, MinState, WalkStyle, animation, Priority);
    }
}