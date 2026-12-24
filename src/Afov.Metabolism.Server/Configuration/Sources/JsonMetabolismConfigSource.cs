using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Damage;
using Afov.Metabolism.Core.Effects;
using Afov.Metabolism.Core.Environment;
using Afov.Metabolism.Core.Exertion;
using Afov.Metabolism.Core.Needs;
using Afov.Metabolism.Core.Treatment;
using Afov.Metabolism.Core.Vitals;
using Afov.Metabolism.Server.Configuration.Json;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Sources;

public sealed class JsonMetabolismConfigSource : IMetabolismConfigSource
{
    private const string VitalsFile = "config/vitals.json";
    private const string NeedsFile = "config/needs.json";
    private const string BodyTemperatureFile = "config/body-temperature.json";
    private const string BodyEffectsFile = "config/body-effects.json";
    private const string GaugeInfluencesFile = "config/gauge-influences.json";
    private const string GaugeAnimationsFile = "config/gauge-animations.json";
    private const string ActivityGaugesFile = "config/activity-gauges.json";
    private const string GaugeRestrictionsFile = "config/gauge-restrictions.json";
    private const string DamageSourcesFile = "config/damage-sources.json";
    private const string BodyZonesFile = "config/body-zones.json";
    private const string ConsumablesFile = "config/consumables.json";


    private static readonly JsonSerializerSettings Settings = new()
    {
        MissingMemberHandling = MissingMemberHandling.Error
    };

    private readonly Func<string, string?> _readFile;


    public JsonMetabolismConfigSource(Func<string, string?> readFile)
    {
        _readFile = readFile ?? throw new ArgumentNullException(nameof(readFile));
    }

    public MetabolismConfig Load()
    {
        List<GaugeDefinition> gauges = ReadEntries<GaugeDefinitionJson, GaugeDefinition>
            (VitalsFile, entry => entry.ToDefinition());
        List<NeedDrainRate> needRates = ReadEntries<NeedDrainRateJson, NeedDrainRate>
            (NeedsFile, entry => entry.ToRate());
        BodyTemperatureSettings bodyTemperature = ReadObject<BodyTemperatureJson, BodyTemperatureSettings>
            (BodyTemperatureFile, entry => entry.ToSettings());
        List<GaugeInfluenceRule> gaugeInfluences = ReadEntries<GaugeInfluenceRuleJson, GaugeInfluenceRule>
            (GaugeInfluencesFile, entry => entry.ToRule());
        List<GaugeEffectRule> bodyEffects = ReadEntries<GaugeEffectRuleJson, GaugeEffectRule>
            (BodyEffectsFile, entry => entry.ToRule());
        List<GaugeAnimationRule> gaugeAnimations = ReadEntries<GaugeAnimationRuleJson, GaugeAnimationRule>
            (GaugeAnimationsFile, entry => entry.ToRule());
        List<ActivityGaugeRule> activityGauges = ReadEntries<ActivityGaugeRuleJson, ActivityGaugeRule>
            (ActivityGaugesFile, entry => entry.ToRule());
        List<GaugeRestrictionRule> gaugeRestrictions = ReadEntries<GaugeRestrictionRuleJson, GaugeRestrictionRule>
            (GaugeRestrictionsFile, entry => entry.ToRule());
        List<DamageSourceRule> damageSources = ReadEntries<DamageSourceRuleJson, DamageSourceRule>
            (DamageSourcesFile, entry => entry.ToRule());
        List<BodyZone> bodyZones = ReadEntries<BodyZoneJson, BodyZone>
            (BodyZonesFile, entry => entry.ToZone());
        List<Consumable> consumables = ReadEntries<ConsumableJson, Consumable>
            (ConsumablesFile, entry => entry.ToConsumable());

        return new MetabolismConfig(
            gauges, 
            needRates, 
            activityGauges, 
            bodyTemperature, 
            gaugeInfluences, 
            bodyEffects, 
            gaugeAnimations, 
            gaugeRestrictions,
            damageSources,
            bodyZones,
            consumables);
    }

    private TResult ReadObject<TJson, TResult>(string path, Func<TJson, TResult> convert)
    {
        TJson entry = Deserialize<TJson>(path);

        try
        {
            return convert(entry);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidOperationException($"{path}: {exception.Message}", exception);
        }
    }

    private List<TResult> ReadEntries<TJson, TResult>(string path, Func<TJson, TResult> convert)
    {
        List<TJson> entries = Deserialize<List<TJson>>(path);
        List<TResult> results = [with(entries.Count)];

        for (int i = 0; i < entries.Count; i++)
        {
            try
            {
                results.Add(convert(entries[i]));
            }
            catch (ArgumentException exception)
            {
                throw new InvalidOperationException($"{path}, entry #{i + 1}: {exception.Message}", exception);
            }
        }

        return results;
    }

    private T Deserialize<T>(string path)
    {
        string? json = _readFile(path);

        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidOperationException($"{path}: file is missing or empty.");

        try
        {
            return JsonConvert.DeserializeObject<T>(json!, Settings)
                ?? throw new InvalidOperationException($"{path}: file is empty");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"{path}: {exception.Message}", exception);
        }
    }
}
