using System;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Environment;

public sealed class TemperatureEffectRange
{
    public float StartCelsius { get; }
    public float FullCelsius { get; }
    public float Strength { get; }


    public TemperatureEffectRange(float startCelsius, float fullCelsius, float strength)
    {
        StartCelsius = Guard.Finite(startCelsius, nameof(startCelsius));
        FullCelsius = Guard.Finite(fullCelsius, nameof(fullCelsius));
        Strength = Guard.NotNegative(strength, nameof(strength));

        if (StartCelsius == FullCelsius)
            throw new ArgumentException("Start and full temperatures must be different", nameof(fullCelsius));
    }

    public float Resolve(float bodyCelsius)
    {
        float progress = (bodyCelsius - StartCelsius) / (FullCelsius - StartCelsius);

        return Math.Max(0f, Math.Min(1f, progress)) * Strength;
    }
}
