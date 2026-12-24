using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Treatment;

public sealed class Consumable
{
    public string Id { get; }
    public float HealthHeal { get; }
    public float ZoneHeal { get; }


    public Consumable(string id, float healthHeal, float zoneHeal)
    {
        Id = Guard.NotBlank(id, nameof(id));
        HealthHeal = Guard.NotNegative(healthHeal, nameof(healthHeal));
        ZoneHeal = Guard.NotNegative(zoneHeal, nameof(zoneHeal));
    }
}
