using System;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Vitals;

public sealed class Gauge
{
    public GaugeDefinition Definition { get; }
    public string Id => Definition.Id;
    public float Value { get; private set; }
    public GaugeState State => Definition.ResolveState(Value);
    public bool IsFull => Value >= Definition.Max;


    public Gauge(GaugeDefinition definition)
        : this(definition, Guard.NotNull(definition, nameof(definition)).InitialValue)
    {
    }

    public Gauge(GaugeDefinition definition, float value)
    {
        Definition = Guard.NotNull(definition, nameof(definition));
        Value = Clamp(Guard.Finite(value, nameof(value)));
    }

    public void Decrease(float amount)
    {
        Guard.NotNegative(amount, nameof(amount));
        Value = Clamp(Value - amount);
    }

    public void Increase(float amount)
    {
        Guard.NotNegative(amount, nameof(amount));
        Value = Clamp(Value + amount);
    }

    public void Add(float amount)
    {
        SetValue(Value + amount);
    }

    public void SetValue(float value)
    {
        Guard.Finite(value, nameof(value));
        Value = Clamp(value);
    }

    public void Reset()
    {
        Value = Definition.InitialValue;
    }

    private float Clamp(float value)
    {
        return Math.Max(Definition.Min, Math.Min(Definition.Max, value));
    }
}
