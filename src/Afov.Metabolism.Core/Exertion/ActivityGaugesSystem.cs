using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Exertion;

public sealed class ActivityGaugesSystem : ISimulationSystem
{
    private readonly ActivityGaugeRule[] _rules;
    public SimulationPhase Phase => SimulationPhase.Variation;


    public ActivityGaugesSystem(IEnumerable<ActivityGaugeRule> rules)
    {
        Guard.NotNull(rules, nameof(rules));

        HashSet<string> seenGaugeIds = [with(StringComparer.OrdinalIgnoreCase)];
        List<ActivityGaugeRule> ordered = [];

        foreach (ActivityGaugeRule rule in rules)
        {
            Guard.NotNull(rule, nameof(rules));

            if (!seenGaugeIds.Add(rule.GaugeId))
                throw new ArgumentException($"Gauge '{rule.GaugeId}' has two activity rules", nameof(rules));

            ordered.Add(rule);
        }

        _rules = [.. ordered];
    }

    public void Update(CharacterState state, TickContext context)
    {
        for (int i = 0; i < _rules.Length; i++)
        {
            ActivityGaugeRule rule = _rules[i];
            Gauge gauge = state.Gauges.Get(rule.GaugeId);

            if (state.Activity.IsActive(rule.Activity))
            {
                gauge.Decrease(rule.DrainPerSecond * context.DeltaSeconds);
                state.Activity.ResetRest(rule.GaugeId);
            }
            else if (state.Activity.AddRest(rule.GaugeId, context.DeltaSeconds) >= rule.RegenDelaySeconds)
            {
                gauge.Increase(rule.RegenPerSecond * context.DeltaSeconds);
            }
        }
    }
}
