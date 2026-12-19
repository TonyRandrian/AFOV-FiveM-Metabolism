using Afov.Metabolism.Core.Damage;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class ZoneShareJson
{
    [JsonProperty(Required = Required.Always)]
    public string GaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public float Share { get; set; }


    public ZoneShare ToShare()
    {
        return new ZoneShare(GaugeId, Share);
    }
}
