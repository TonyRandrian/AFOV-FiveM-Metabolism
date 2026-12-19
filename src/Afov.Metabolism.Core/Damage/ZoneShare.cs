using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Damage;

public sealed class ZoneShare
{
    public string GaugeId { get; }
    public float Share { get; }


    public ZoneShare(string gaugeId, float share)
    {
        GaugeId = Guard.NotBlank(gaugeId, nameof(gaugeId));
        Share = Guard.NotNegative(share, nameof(share));
    }
}
