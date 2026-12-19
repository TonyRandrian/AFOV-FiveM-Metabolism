using System.Collections.Generic;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Damage;

public sealed class BodyZone
{
    public string GaugeId { get; }
    public float DamageMultiplier { get; }
    public IReadOnlyList<int> Bones { get; }
    public bool IsFallback { get; }


    public BodyZone(string gaugeId, float damageMultiplier, IEnumerable<int> bones, bool isFallback)
    {
        GaugeId = Guard.NotBlank(gaugeId, nameof(gaugeId));
        DamageMultiplier = Guard.NotNegative(damageMultiplier, nameof(damageMultiplier));
        Bones = [.. Guard.NotNull(bones, nameof(bones))];
        IsFallback = isFallback;
    }
}
