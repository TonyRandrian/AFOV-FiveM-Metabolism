using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Damage;

public sealed class DamageApplier
{
    private const float DefaultMultiplier = 1f;

    private readonly Dictionary<string, float> _multipliers = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly string _healthGaugeId;


    public DamageApplier(IEnumerable<DamageSourceRule> rules, string healthGaugeId)
    {
        Guard.NotNull(rules, nameof(rules));
        _healthGaugeId = Guard.NotBlank(healthGaugeId, nameof(healthGaugeId));

        foreach (DamageSourceRule rule in rules)
        {
            Guard.NotNull(rule, nameof(rules));

            if (_multipliers.ContainsKey(rule.Source))
                throw new ArgumentException($"Damage source '{rule.Source}' is defined twice", nameof(rules));

            _multipliers.Add(rule.Source, rule.Multiplier);
        }
    }

    public void Apply(CharacterState state, string source, float amount)
    {
        Guard.NotNull(state, nameof(state));

        if (state.IsDead || !(amount > 0f) || float.IsInfinity(amount))
            return;

        float multiplier = _multipliers.TryGetValue(source ?? string.Empty, out float configured)
            ? configured
            : DefaultMultiplier;

        state.Gauges.Get(_healthGaugeId).Decrease(amount * multiplier);
    }
}
