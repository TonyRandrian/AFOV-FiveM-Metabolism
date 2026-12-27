using System;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Effects;

public sealed class BodyEffects
{
    public float Shiver { get; set; }
    public float Blur { get; private set; }
    public float SpeedMultiplier { get; private set; } = 1f;
    public float Flies { get; private set; }
    public string? WalkStyle { get; private set; }
    public BodyAnimation? Animation { get; private set; }
    public ActionRestriction Restrictions { get; private set; }
    public bool BladderAccident { get; set; }
    public float Drowsiness { get; private set; }


    public void Reset()
    {
        Shiver = 0f;
        Blur = 0f;
        SpeedMultiplier = 1;
        Flies = 0f;
        WalkStyle = null;
        Animation = null;
        Restrictions = ActionRestriction.None;
        BladderAccident = false;
        Drowsiness = 0f;
    }

    public void SetAnimations(string? walkStyle, BodyAnimation? animation)
    {
        WalkStyle = walkStyle;
        Animation = animation;
    }

    public void Apply(BodyEffect effect, float intensity)
    {
        float value = Math.Max(0f, Math.Min(1f,
            Guard.Finite(intensity, nameof(intensity))));

        switch (effect)
        {
            case BodyEffect.Shiver:
                Shiver = Math.Max(Shiver, value);
                break;
            case BodyEffect.Blur:
                Blur = Math.Max(Blur, value);
                break;
            case BodyEffect.Slowdown:
                SpeedMultiplier *= 1f - value;
                break;
            case BodyEffect.Flies:
                Flies = Math.Max(Flies, value);
                break;
            case BodyEffect.Drowsiness:
                Drowsiness = Math.Max(Drowsiness, value);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(effect), effect, "Unknown body effect");
        }
    }

    public void Restrict(ActionRestriction restrictions)
    {
        Restrictions |= restrictions;
    }
}
