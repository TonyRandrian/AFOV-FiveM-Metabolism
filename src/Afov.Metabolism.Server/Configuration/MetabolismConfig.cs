using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Damage;
using Afov.Metabolism.Core.Effects;
using Afov.Metabolism.Core.Environment;
using Afov.Metabolism.Core.Exertion;
using Afov.Metabolism.Core.Needs;
using Afov.Metabolism.Core.Treatment;
using Afov.Metabolism.Core.Vitals;

using KnownDamageSources = Afov.Metabolism.Contracts.Enums.DamageSources;

namespace Afov.Metabolism.Server.Configuration;

public sealed class MetabolismConfig
{
    public IReadOnlyList<GaugeDefinition> Gauges { get; }
    public IReadOnlyList<NeedDrainRate> NeedRates { get; }
    public IReadOnlyList<ActivityGaugeRule> ActivityGauges { get; }
    public BodyTemperatureSettings BodyTemperature { get; }
    public IReadOnlyList<GaugeInfluenceRule> GaugeInfluences { get; }
    public IReadOnlyList<GaugeEffectRule> BodyEffects { get; }
    public IReadOnlyList<GaugeAnimationRule> GaugeAnimations { get; }
    public IReadOnlyList<GaugeRestrictionRule> GaugeRestrictions { get; }
    public IReadOnlyList<DamageSourceRule> DamageSources { get; }
    public IReadOnlyList<BodyZone> BodyZones { get; }
    public const string HealthGaugeId = "Health";
    public const string BladderGaugeId = "Bladder";
    public const string HygieneGaugeId = "Hygiene";
    public const string LoadGaugeId = "Load";
    public IReadOnlyList<Consumable> Consumables { get; }


    public MetabolismConfig(
        IEnumerable<GaugeDefinition> gauges,
        IEnumerable<NeedDrainRate> needRates,
        IEnumerable<ActivityGaugeRule> activityGauges,
        BodyTemperatureSettings bodyTemperature,
        IEnumerable<GaugeInfluenceRule> gaugeInfluences,
        IEnumerable<GaugeEffectRule> bodyEffects,
        IEnumerable<GaugeAnimationRule> gaugeAnimations,
        IEnumerable<GaugeRestrictionRule> gaugeRestrictions,
        IEnumerable<DamageSourceRule> damageSources,
        IEnumerable<BodyZone> bodyZones,
        IEnumerable<Consumable> consumables)
    {
        Gauges = [.. gauges ?? throw new ArgumentNullException(nameof(gauges))];
        NeedRates = [.. needRates ?? throw new ArgumentNullException(nameof(needRates))];
        ActivityGauges = [.. activityGauges ?? throw new ArgumentNullException(nameof(activityGauges))];
        BodyTemperature = bodyTemperature ?? throw new ArgumentNullException(nameof(bodyTemperature));
        GaugeInfluences = [.. gaugeInfluences ?? throw new ArgumentNullException(nameof(gaugeInfluences))];
        BodyEffects = [.. bodyEffects ?? throw new ArgumentNullException(nameof(bodyEffects))];
        GaugeAnimations = [.. gaugeAnimations ?? throw new ArgumentNullException(nameof(gaugeAnimations))];
        GaugeRestrictions = [.. gaugeRestrictions ?? throw new ArgumentNullException(nameof(gaugeRestrictions))];
        DamageSources = [.. damageSources ?? throw new ArgumentNullException(nameof(damageSources))];
        BodyZones = [.. bodyZones ?? throw new ArgumentNullException(nameof(bodyZones))];
        Consumables = [.. consumables ?? throw new ArgumentNullException(nameof(consumables))];

        HashSet<string> gaugeIds = [with(StringComparer.OrdinalIgnoreCase)];

        foreach (GaugeDefinition gauge in Gauges)
        {
            if (!gaugeIds.Add(gauge.Id))
                throw new InvalidOperationException($"Gauge '{gauge.Id}' is defined twice");
        }

        EnsureGaugeExists(gaugeIds, HealthGaugeId, "Death");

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

        foreach (GaugeAnimationRule rule in GaugeAnimations)
            EnsureGaugeExists(gaugeIds, rule.GaugeId, "Gauge animation");

        foreach (ActivityGaugeRule rule in ActivityGauges)
            EnsureGaugeExists(gaugeIds, rule.GaugeId, "Activity gauge");

        foreach (GaugeRestrictionRule rule in GaugeRestrictions)
            EnsureGaugeExists(gaugeIds, rule.GaugeId, "Gauge restriction");

        foreach (DamageSourceRule rule in DamageSources)
            EnsureKnownDamageSource(rule.Source);

        foreach (BodyZone zone in BodyZones)
            EnsureGaugeExists(gaugeIds, zone.GaugeId, "Body zone");

        EnsureGaugeExists(gaugeIds, BladderGaugeId, "Bladder accident");
        EnsureGaugeExists(gaugeIds, HygieneGaugeId, "Bladder accident");
        EnsureGaugeExists(gaugeIds, LoadGaugeId, "Player equipment");
    }

    private static void EnsureGaugeExists(HashSet<string> gaugeIds, string gaugeId, string owner)
    {
        if (!gaugeIds.Contains(gaugeId))
            throw new InvalidOperationException($"{owner} refers to gauge '{gaugeId}' that does not exist");
    }

    private static void EnsureKnownDamageSource(string source)
    {
        if (Array.IndexOf(KnownDamageSources.All, source) < 0)
            throw new InvalidOperationException($"Damage source '{source}' is unknown, expected one of: {string.Join(", ", KnownDamageSources.All)}");
    }
}
