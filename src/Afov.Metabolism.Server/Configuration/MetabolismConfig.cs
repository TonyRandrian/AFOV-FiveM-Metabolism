using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Environment;
using Afov.Metabolism.Core.Needs;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Server.Configuration;

public sealed class MetabolismConfig
{
    public IReadOnlyList<GaugeDefinition> Gauges { get; }
    public IReadOnlyList<NeedDrainRate> NeedRates { get; }
    public BodyTemperatureSettings BodyTemperature { get; }


    public MetabolismConfig(
        IEnumerable<GaugeDefinition> gauges, 
        IEnumerable<NeedDrainRate> needRates,
        BodyTemperatureSettings bodyTemperature)
    {
        Gauges = [.. gauges ?? throw new ArgumentNullException(nameof(gauges))];
        NeedRates = [.. needRates ?? throw new ArgumentNullException(nameof(needRates))];
        BodyTemperature = bodyTemperature ?? throw new ArgumentNullException(nameof(bodyTemperature));

        HashSet<string> gaugeIds = [with(StringComparer.OrdinalIgnoreCase)];

        foreach (GaugeDefinition gauge in Gauges)
        {
            if (!gaugeIds.Add(gauge.Id))
                throw new InvalidOperationException($"Gauge '{gauge.Id}' is defined twice");
        }

        foreach (NeedDrainRate rate in NeedRates)
        {
            if (!gaugeIds.Contains(rate.GaugeId))
                throw new InvalidOperationException($"Need '{rate.GaugeId}' refers to a gauge that does not exist.");
        }

        if (!gaugeIds.Contains(BodyTemperature.GaugeId))
            throw new InvalidOperationException($"Body temperature refers to gauge '{BodyTemperature.GaugeId}' that does not exist");
    }

}
