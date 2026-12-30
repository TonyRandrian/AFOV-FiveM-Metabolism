using System;
using System.Collections.Generic;
using System.Linq;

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

        HashSet<string> knownIds = [with(StringComparer.OrdinalIgnoreCase)];

        foreach (GaugeDefinition gauge in Gauges)
        {
            if (!knownIds.Add(gauge.Id))
                throw new InvalidOperationException($"Gauge '{gauge.Id}' is defined twice");
        }

        EnsureGaugesExists(knownIds, "Death", [HealthGaugeId]);
        EnsureGaugesExists(knownIds, "Bladder accident", [BladderGaugeId, HygieneGaugeId]);
        EnsureGaugesExists(knownIds, "Player equipment", [LoadGaugeId]);
        EnsureGaugesExists(knownIds, "Body temperature", [BodyTemperature.GaugeId]);
        EnsureGaugesExists(knownIds, "Need", NeedRates.Select(rate => rate.GaugeId));
        EnsureGaugesExists(knownIds, "Activity gauge", ActivityGauges.Select(rule => rule.GaugeId));
        EnsureGaugesExists(knownIds, "Gauge influence",
            GaugeInfluences.SelectMany(rule => new[] { rule.SourceGaugeId, rule.TargetGaugeId }));
        EnsureGaugesExists(knownIds, "Body effect", BodyEffects.Select(rule => rule.GaugeId));
        EnsureGaugesExists(knownIds, "Gauge animation", GaugeAnimations.Select(rule => rule.GaugeId));
        EnsureGaugesExists(knownIds, "Gauge restriction",
            GaugeRestrictions.Select(rule => rule.GaugeId));
        EnsureGaugesExists(knownIds, "Body zone", BodyZones.Select(zone => zone.GaugeId));

        foreach (DamageSourceRule rule in DamageSources)
            EnsureKnownDamageSource(rule.Source);
    }

    private static void EnsureGaugesExists(
        HashSet<string> knownIds,
        string owner,
        IEnumerable<string> gaugeIds)
    {
        foreach (string gaugeId in gaugeIds)
        {
            if (!knownIds.Contains(gaugeId))
                throw new InvalidOperationException($"{owner} refers to gauge '{gaugeId}' that does not exist");
        }
    }

    private static void EnsureKnownDamageSource(string source)
    {
        if (Array.IndexOf(KnownDamageSources.All, source) < 0)
            throw new InvalidOperationException($"Damage source '{source}' is unknown, expected one of: {string.Join(", ", KnownDamageSources.All)}");
    }
}
