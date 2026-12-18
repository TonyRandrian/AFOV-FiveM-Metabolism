using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Effects;

public sealed class BodyAnimation
{
    public string Dictionary { get; }
    public string Clip { get; }
    public float IntervalSeconds { get; }


    public BodyAnimation(string dictionary, string clip, float intervalSeconds)
    {
        Dictionary = Guard.NotBlank(dictionary, nameof(dictionary));
        Clip = Guard.NotBlank(clip, nameof(clip));
        IntervalSeconds = Guard.NotNegative(intervalSeconds, nameof(intervalSeconds));
    }
}
