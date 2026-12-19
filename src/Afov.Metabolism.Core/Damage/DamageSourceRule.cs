using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Damage;

public sealed class DamageSourceRule
{
    public string Source { get; }
    public float Multiplier { get; }


    public DamageSourceRule(string source, float multiplier)
    {
        Source = Guard.NotBlank(source, nameof(source));
        Multiplier = Guard.NotNegative(multiplier, nameof(multiplier));
    }
}
