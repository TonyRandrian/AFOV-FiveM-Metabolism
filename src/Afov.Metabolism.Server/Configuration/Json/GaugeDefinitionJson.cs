using Afov.Metabolism.Core.Vitals;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class GaugeDefinitionJson
{
    [JsonProperty(Required = Required.Always)]
    public string Id { get; set; } = string.Empty;


    [JsonProperty(Required = Required.Always)]
    public float Min { get; set; }


    [JsonProperty(Required = Required.Always)]
    public float Max { get; set; }


    [JsonProperty(Required = Required.Always)]
    public float InitialValue { get; set; }


    public float? LowerCriticalThreshold { get; set; }

    public float? UpperCriticalThreshold { get; set; }
    public float? LowThreshold { get; set; }
    public bool FillsUp { get; set; }


    public GaugeDefinition ToDefinition()
    {
        return new GaugeDefinition(
            Id, 
            Min, 
            Max, 
            InitialValue, 
            LowerCriticalThreshold, 
            UpperCriticalThreshold, 
            LowThreshold,
            FillsUp);
    }
}
