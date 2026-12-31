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

    public string[]? AnimationClips { get; set; }

    public bool LoopLastClip { get; set; }

    public bool CanMove { get; set; }

    public float IntervalSeconds { get; set; }

    [JsonProperty(Required = Required.Always)]
    public int Priority { get; set; }


    public GaugeAnimationRule ToRule()
    {
        BodyAnimation? animation = AnimationClips is null
            ? null
            : new BodyAnimation(AnimationClips, LoopLastClip, CanMove, IntervalSeconds);

        return new GaugeAnimationRule(GaugeId, MinState, WalkStyle, animation, Priority);
    }
}