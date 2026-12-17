using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;

namespace Afov.Metabolism.Core.Effects;

public sealed class GaugeEffectsSystem : ISimulationSystem
{
    private readonly GaugeEffectRule[] _rules;

    public SimulationPhase Phase => SimulationPhase.Effects;


    public GaugeEffectsSystem(IEnumerable<GaugeEffectRule> rules)
    {
        Guard.NotNull(rules, nameof(rules));

        _rules = [.. rules.Select(rule => Guard.NotNull(rule, nameof(rules)))];
    }

    public void Update(CharacterState state, TickContext context)
    {
        for (int i = 0; i < _rules.Length; i++)
        {
            GaugeEffectRule rule = _rules[i];
            float value = state.Gauges.Get(rule.GaugeId).Value;

            state.Effects.Apply(rule.Effect, rule.Range.Resolve(value));
        }
    }
}
