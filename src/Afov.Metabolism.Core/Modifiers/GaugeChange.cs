using System;

using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Modifiers;

public sealed class GaugeChange
{
    private const float EndlessDuration = 0f;

    public string Id { get; }
    public Gauge Gauge { get; }
    public float AmountPerSecond { get; }
    public float RemainingSeconds { get; private set; }
    public bool IsEndless => float.IsPositiveInfinity(RemainingSeconds);
    public bool IsOver => RemainingSeconds <= 0f;


    public GaugeChange(string id, Gauge gauge, float amountPerSecond, float durationSeconds)
    {
        Id = Guard.NotBlank(id, nameof(id));
        Gauge = Guard.NotNull(gauge, nameof(gauge));
        AmountPerSecond = Guard.Finite(amountPerSecond, nameof(amountPerSecond));
        RemainingSeconds = Guard.NotNegative(durationSeconds, nameof(durationSeconds)) == EndlessDuration
            ? float.PositiveInfinity
            : durationSeconds;
    }

    public void Advance(float deltaSeconds)
    {
        float elapsed = Math.Min(deltaSeconds, RemainingSeconds);

        Gauge.Add(AmountPerSecond * elapsed);
        RemainingSeconds -= elapsed;
    }
}
