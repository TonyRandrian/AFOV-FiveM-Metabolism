using System;

using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Effects;

public sealed class GaugeAnimationRule
{
    public string GaugeId { get; }
    public GaugeState MinState { get; }
    public string? WalkStyle { get; }
    public BodyAnimation? Animation { get; }
    public int Priority { get; }


    public GaugeAnimationRule(string gaugeId, GaugeState minState, string? walkStyle, BodyAnimation? animation, int priority)
    {
        GaugeId = Guard.NotBlank(gaugeId, nameof(gaugeId));
        MinState = minState;
        WalkStyle = string.IsNullOrWhiteSpace(walkStyle) ? null : walkStyle;
        Animation = animation;
        Priority = priority;

        if (WalkStyle is null && Animation is null)
            throw new ArgumentException("A rule needs a walk style, an animation or both", nameof(walkStyle));
    }
}
