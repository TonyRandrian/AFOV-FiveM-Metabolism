using Afov.Metabolism.Core.Needs;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class NeedDrainRateJson
{
    [JsonProperty(Required = Required.Always)]
    public string GaugeId { get; set; } = string.Empty;


    [JsonProperty(Required = Required.Always)]
    public float DrainPerSecond { get; set; }


    public NeedDrainRate ToRate()
    {
        return new NeedDrainRate(GaugeId, DrainPerSecond);
    }
}
