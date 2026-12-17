using System;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Effects;

public sealed class EffectRange
{
    public float Start { get; }
    public float Full { get; }
    public float Strength { get; }


    public EffectRange(float start, float full, float strength)
    {
        Start = Guard.Finite(start, nameof(start));
        Full = Guard.Finite(full, nameof(full));
        Strength = Guard.NotNegative(strength, nameof(strength));

        if (Start == Full)
            throw new ArgumentException("Start and full values must be different", nameof(full));
    }

    public float Resolve(float value)
    {
        float progress = (value - Start) / (Full - Start);

        return Math.Max(0f, Math.Min(1f, progress)) * Strength;
    }
}
