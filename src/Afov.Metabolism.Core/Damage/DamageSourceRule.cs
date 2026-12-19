using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Damage;

public sealed class DamageSourceRule
{
    public string Source { get; }
    public float Multiplier { get; }
    public bool UseBone { get; }
    public IReadOnlyList<ZoneShare> Zones { get; }


    public DamageSourceRule(
        string source, 
        float multiplier,
        bool useBone,
        IEnumerable<ZoneShare> zones)
    {
        Source = Guard.NotBlank(source, nameof(source));
        Multiplier = Guard.NotNegative(multiplier, nameof(multiplier));
        UseBone = useBone;
        Zones = [..Guard.NotNull(zones, nameof(zones)).Select(zone => Guard.NotNull(zone, nameof(zones)))];

        if (UseBone && Zones.Count > 0)
            throw new ArgumentException($"Damage source '{Source}' uses the bone hit, it cannot also share zones", nameof(zones));
    }
}
