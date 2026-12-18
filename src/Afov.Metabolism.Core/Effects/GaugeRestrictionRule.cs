using System;

using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Effects;

public sealed class GaugeRestrictionRule
{
    public string GaugeId { get; }
    public GaugeState MinState { get; }
    public ActionRestriction Restrictions { get; }


    public GaugeRestrictionRule(string gaugeId, GaugeState minState, ActionRestriction restrictions)
    {
        GaugeId = Guard.NotBlank(gaugeId, nameof(gaugeId));
        MinState = minState;
        Restrictions = restrictions != ActionRestriction.None
            ? restrictions
            : throw new ArgumentException($"Restriction rule for '{gaugeId}' needs a restriction", nameof(restrictions));
    }
}
