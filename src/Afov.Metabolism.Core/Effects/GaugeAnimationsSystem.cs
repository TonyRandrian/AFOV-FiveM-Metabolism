using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;

namespace Afov.Metabolism.Core.Effects;

public sealed class GaugeAnimationsSystem : ISimulationSystem
{
    private readonly GaugeAnimationRule[] _rules;

    public SimulationPhase Phase => SimulationPhase.Effects;


    public GaugeAnimationsSystem(IEnumerable<GaugeAnimationRule> rules)
    {
        Guard.NotNull(rules, nameof(rules));

        _rules = [.. rules.Select(rule => Guard.NotNull(rule, nameof(rules)))];
    }

    public void Update(CharacterState state, TickContext context)
    {
        GaugeAnimationRule? bestWalkStyle = null;
        GaugeAnimationRule? bestAnimation = null;

        for (int i = 0; i < _rules.Length; i++)
        {
            GaugeAnimationRule rule = _rules[i];

            if (state.Gauges.Get(rule.GaugeId).State < rule.MinState)
                continue;

            if (rule.WalkStyle is not null && (bestWalkStyle is null || rule.Priority > bestWalkStyle.Priority))
                bestWalkStyle = rule;

            if (rule.Animation is not null && (bestAnimation is null || rule.Priority > bestAnimation.Priority))
                bestAnimation = rule;
        }

        state.Effects.SetAnimations(bestWalkStyle?.WalkStyle, bestAnimation?.Animation);
    }
}
