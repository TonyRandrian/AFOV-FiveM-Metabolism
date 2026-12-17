using Afov.Metabolism.Core.Environment;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class TemperatureEffectRangeJson
{
    [JsonProperty(Required = Required.Always)]
    public float StartCelsius { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float FullCelsius { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float Strength { get; set; }


    public TemperatureEffectRange ToRange()
    {
        return new TemperatureEffectRange(StartCelsius, FullCelsius, Strength);
    }
}