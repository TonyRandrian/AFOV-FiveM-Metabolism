using Afov.Metabolism.Core.Environment;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class BodyTemperatureJson
{
    [JsonProperty(Required = Required.Always)]
    public string GaugeId { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public float NormalCelsius { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float ComfortMinCelsius { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float ComfortMaxCelsius { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float ColdSensitivity { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float HeatSensitivity { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float ClothingHeatShare { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float ResponseSeconds { get; set; }


    public BodyTemperatureSettings ToSettings()
    {
        return new BodyTemperatureSettings(
            GaugeId, 
            NormalCelsius, 
            ComfortMinCelsius, 
            ComfortMaxCelsius, 
            ColdSensitivity, 
            HeatSensitivity,
            ClothingHeatShare,
            ResponseSeconds);
    }
}
