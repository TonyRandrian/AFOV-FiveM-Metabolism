using System.Collections;
using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;

namespace Afov.Metabolism.Core.Effects;

public sealed class GaugeRestrictionsSystem : ISimulationSystem
{
    private readonly GaugeRestrictionRule[] _rules;

    public SimulationPhase Phase => SimulationPhase.Effects;


    public GaugeRestrictionsSystem(IEnumerable<GaugeRestrictionRule> rules)
    {
        Guard.NotNull(rules, nameof(rules));

        _rules = [.. rules.Select(rule => Guard.NotNull(rule, nameof(rules)))];
    }

    public void Update(CharacterState state, TickContext context)
    {
        for (int i = 0; i < _rules.Length; i++)
        {
            GaugeRestrictionRule rule = _rules[i];

            if (state.Gauges.Get(rule.GaugeId).State >= rule.MinState)
                state.Effects.Restrict(rule.Restrictions);
        }
    }
}
