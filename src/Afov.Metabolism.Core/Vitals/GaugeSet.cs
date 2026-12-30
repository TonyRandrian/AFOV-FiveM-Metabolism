using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Vitals;

public sealed class GaugeSet
{
    private readonly Gauge[] _gauges;
    private readonly Dictionary<string, Gauge> _gaugesById;

    public IReadOnlyList<Gauge> All => _gauges;


    public GaugeSet(IEnumerable<Gauge> gauges)
    {
        _gauges = Guard.UniqueBy(gauges, gauge => gauge.Id, nameof(gauges));
        _gaugesById = _gauges.ToDictionary(gauge => gauge.Id, StringComparer.OrdinalIgnoreCase);
    }

    public static GaugeSet CreateNew(IEnumerable<GaugeDefinition> definitions)
    {
        return new GaugeSet(Guard.NotNull(definitions, 
            nameof(definitions)).Select(definition => new Gauge(definition)));
    }

    public Gauge? Find(string id)
    {
        Guard.NotNull(id, nameof(id));
        return _gaugesById.TryGetValue(id, out Gauge? gauge) ? gauge : null;
    }

    public Gauge Get(string id)
    {
        return Find(id) ?? throw new KeyNotFoundException($"Unknown gauge '{id}'.");
    }
}
