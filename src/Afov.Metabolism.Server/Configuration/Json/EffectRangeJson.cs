using Afov.Metabolism.Core.Effects;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Json;

internal sealed class EffectRangeJson
{
    [JsonProperty(Required = Required.Always)]
    public float Start { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float Full { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float Strength { get; set; }


    public EffectRange ToRange()
    {
        return new EffectRange(Start, Full, Strength);
    }
}
