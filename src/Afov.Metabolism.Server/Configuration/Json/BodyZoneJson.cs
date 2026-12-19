using System.Collections.Generic;

using Afov.Metabolism.Core.Damage;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal class BodyZoneJson
{
    [JsonProperty(Required = Required.Always)]
    public string GaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public float DamageMultiplier { get; set; }

    public List<int> Bones { get; set; } = [];

    public bool Fallback { get; set; }


    public BodyZone ToZone()
    {
        return new BodyZone(GaugeId, DamageMultiplier, Bones, Fallback);
    }
}
