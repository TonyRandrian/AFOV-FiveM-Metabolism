using System;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Effects;

public sealed class BodyEffects
{
    public float Shiver { get; set; }
    public float Blur { get; private set; }
    public float SpeedMultiplier { get; private set; } = 1f;


    public void Set(float shiver, float blur, float speedMultiplier)
    {
        Shiver = Clamp01(Guard.Finite(shiver, nameof(shiver)));
        Blur = Clamp01(Guard.Finite(blur, nameof(blur)));
        SpeedMultiplier = Clamp01(Guard.Finite(speedMultiplier, nameof(speedMultiplier)));
    }

    private static float Clamp01(float value)
    {
        return Math.Max(0f, Math.Min(1f, value));
    }
}
