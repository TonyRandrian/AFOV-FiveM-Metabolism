using Afov.Metabolism.Core.Treatment;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class ConsumableJson
{
    [JsonProperty(Required = Required.Always)]
    public string Id { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public float HealthHeal { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float ZoneHeal { get; set; }


    public Consumable ToConsumable()
    {
        return new Consumable(Id, HealthHeal, ZoneHeal);
    }
}