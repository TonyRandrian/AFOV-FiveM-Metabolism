using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Damage;

public sealed class BodyZoneMap
{
    private readonly Dictionary<string, BodyZone> _byGaugeId = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly Dictionary<int, BodyZone> _byBone = [];
    private readonly BodyZone? _fallback;


    public BodyZoneMap(IEnumerable<BodyZone> zones)
    {
        Guard.NotNull(zones, nameof(zones));

        foreach (BodyZone zone in zones)
        {
            Guard.NotNull(zone, nameof(zones));

            if (_byGaugeId.ContainsKey(zone.GaugeId))
                throw new ArgumentException($"Body zone '{zone.GaugeId}' is defined twice", nameof(zones));

            _byGaugeId.Add(zone.GaugeId, zone);

            foreach (int bone in zone.Bones)
            {
                if (_byBone.TryGetValue(bone, out BodyZone? owner))
                    throw new ArgumentException($"Bone {bone} belongs to '{owner.GaugeId}' and '{zone.GaugeId}'", nameof(zones));

                _byBone.Add(bone, zone);
            }

            if (!zone.IsFallback)
                continue;

            if (_fallback is not null)
                throw new ArgumentException($"Body zones '{_fallback.GaugeId}' and '{zone.GaugeId}' are both fallback", nameof(zones));

            _fallback = zone;
        }

        if (_byGaugeId.Count > 0 && _fallback is null)
            throw new ArgumentException("One body zone must be the fallback for unknown bones", nameof(zones));
    }

    public BodyZone? Find(string gaugeId)
    {
        return _byGaugeId.TryGetValue(gaugeId, out BodyZone? zone) ? zone : null;
    }

    public BodyZone? FindByBone(int bone)
    {
        return _byBone.TryGetValue(bone, out BodyZone? zone) ? zone : _fallback;
    }
}
