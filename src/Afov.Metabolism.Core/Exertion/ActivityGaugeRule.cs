using System;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Exertion;

public sealed class ActivityGaugeRule
{
    public string GaugeId { get; }
    public PlayerActivity Activity { get; }
    public float DrainPerSecond { get; }
    public float RegenPerSecond { get; }
    public float RegenDelaySeconds { get; }


    public ActivityGaugeRule(string gaugeId, PlayerActivity activity, float drainPerSecond, float regenPerSecond, float regenDelaySeconds)
    {
        GaugeId = Guard.NotBlank(gaugeId, nameof(gaugeId));
        Activity = activity != PlayerActivity.None
            ? activity
            : throw new ArgumentException($"Activity rule for '{gaugeId}' needs an activity", nameof(activity));
        DrainPerSecond = Guard.NotNegative(drainPerSecond, nameof(drainPerSecond));
        RegenPerSecond = Guard.NotNegative(regenPerSecond, nameof(regenPerSecond));
        RegenDelaySeconds = Guard.NotNegative(regenDelaySeconds, nameof(regenDelaySeconds));
    }
}
