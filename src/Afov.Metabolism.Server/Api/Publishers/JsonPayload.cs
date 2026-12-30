using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Afov.Metabolism.Server.Api.Publishers;

/// The interface reads camelCase names: Quantity becomes "quantity"
internal static class JsonPayload
{
    private static readonly JsonSerializerSettings Settings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
    };


    public static string From(object content)
    {
        return JsonConvert.SerializeObject(content, Settings);
    }
}
