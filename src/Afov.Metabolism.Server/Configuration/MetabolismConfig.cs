using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Effects;
using Afov.Metabolism.Core.Environment;
using Afov.Metabolism.Core.Needs;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Server.Configuration;

public sealed class MetabolismConfig
{
    public IReadOnlyList<GaugeDefinition> Gauges { get; }
    public IReadOnlyList<NeedDrainRate> NeedRates { get; }
    public BodyTemperatureSettings BodyTemperature { get; }
    public IReadOnlyList<GaugeInfluenceRule> GaugeInfluences { get; }
    public IReadOnlyList<GaugeEffectRule> BodyEffects { get; }


    public MetabolismConfig(
        IEnumerable<GaugeDefinition> gauges,
        IEnumerable<NeedDrainRate> needRates,
        BodyTemperatureSettings bodyTemperature,
        IEnumerable<GaugeInfluenceRule> gaugeInfluences,
        IEnumerable<GaugeEffectRule> bodyEffects)
    {
        Gauges = [.. gauges ?? throw new ArgumentNullException(nameof(gauges))];
        NeedRates = [.. needRates ?? throw new ArgumentNullException(nameof(needRates))];
        BodyTemperature = bodyTemperature ?? throw new ArgumentNullException(nameof(bodyTemperature));
        GaugeInfluences = [.. gaugeInfluences ?? throw new ArgumentNullException(nameof(gaugeInfluences))];
        BodyEffects = [.. bodyEffects ?? throw new ArgumentNullException(nameof(bodyEffects))];

        HashSet<string> gaugeIds = [with(StringComparer.OrdinalIgnoreCase)];

        foreach (GaugeDefinition gauge in Gauges)
        {
            if (!gaugeIds.Add(gauge.Id))
                throw new InvalidOperationException($"Gauge '{gauge.Id}' is defined twice");
        }

        foreach (NeedDrainRate rate in NeedRates)
            EnsureGaugeExists(gaugeIds, rate.GaugeId, "Need");

        EnsureGaugeExists(gaugeIds, BodyTemperature.GaugeId, "Body temperature");
        foreach (GaugeInfluenceRule rule in GaugeInfluences)
        {
            EnsureGaugeExists(gaugeIds, rule.SourceGaugeId, "Gauge influence");
            EnsureGaugeExists(gaugeIds, rule.TargetGaugeId, "Gauge influence");
        }

        foreach (GaugeEffectRule rule in BodyEffects)
            EnsureGaugeExists(gaugeIds, rule.GaugeId, "Body effect");
    }

    private static void EnsureGaugeExists(HashSet<string> gaugeIds, string gaugeId, string owner)
    {
        if (!gaugeIds.Contains(gaugeId))
            throw new InvalidOperationException($"{owner} refers to gauge '{gaugeId}' that does not exist");
    }
}
