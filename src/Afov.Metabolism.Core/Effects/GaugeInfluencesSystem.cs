using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;

namespace Afov.Metabolism.Core.Effects;

public sealed class GaugeInfluencesSystem : ISimulationSystem
{
    private readonly GaugeInfluenceRule[] _rules;

    public SimulationPhase Phase => SimulationPhase.Consequences;


    public GaugeInfluencesSystem(IEnumerable<GaugeInfluenceRule> rules)
    {
        _rules = Guard.NoneNull(rules, nameof(rules));
    }

    public void Update(CharacterState state, TickContext context)
    {
        for (int i = 0; i < _rules.Length; i++)
        {
            GaugeInfluenceRule rule = _rules[i];

            if (!rule.AppliesTo(state))
                continue;

            float source = state.Gauges.Get(rule.SourceGaugeId).Value;
            float drain = rule.DrainPerSecond.Resolve(source) * context.DeltaSeconds;

            state.Gauges.Get(rule.TargetGaugeId).Decrease(drain);
        }
    }
}
