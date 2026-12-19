using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Damage;

public sealed class DamageApplier
{
    private const float DefaultMultiplier = 1f;
    private readonly Dictionary<string, DamageSourceRule> _sources = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly BodyZoneMap _zones;
    private readonly string _healthGaugeId;


    public DamageApplier(IEnumerable<DamageSourceRule> sources, BodyZoneMap zones, string healthGaugeId)
    {
        Guard.NotNull(sources, nameof(sources));
        _zones = Guard.NotNull(zones, nameof(zones));
        _healthGaugeId = Guard.NotBlank(healthGaugeId, nameof(healthGaugeId));

        foreach (DamageSourceRule rule in sources)
        {
            Guard.NotNull(rule, nameof(sources));

            if (_sources.ContainsKey(rule.Source))
                throw new ArgumentException($"Damage source '{rule.Source}' is defined twice", nameof(sources));

            foreach (ZoneShare share in rule.Zones)
            {
                if (_zones.Find(share.GaugeId) is null)
                    throw new ArgumentException($"Damage source '{rule.Source}' refers to unknown body zone '{share.GaugeId}'", nameof(sources));
            }

            _sources.Add(rule.Source, rule);
        }
    }

    public void Apply(CharacterState state, string source, float amount, int bone)
    {
        Guard.NotNull(state, nameof(state));

        if (state.IsDead || !(amount > 0f) || float.IsInfinity(amount))
            return;

        _sources.TryGetValue(source ?? string.Empty, out DamageSourceRule? rule);
        float damage = amount * (rule?.Multiplier ?? DefaultMultiplier);

        state.Gauges.Get(_healthGaugeId).Decrease(damage);

        if (rule is null)
            return;

        if (rule.UseBone)
            DamageZone(state, _zones.FindByBone(bone), damage);

        foreach (ZoneShare share in rule.Zones)
            DamageZone(state, _zones.Find(share.GaugeId), damage * share.Share);
            
    }

    private static void DamageZone(CharacterState state, BodyZone? zone, float damage)
    {
        if (zone is null)
            return;

        state.Gauges.Get(zone.GaugeId).Decrease(damage * zone.DamageMultiplier);
    }
}
