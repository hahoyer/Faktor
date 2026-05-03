using System.Net.Http.Json;

namespace Faktor.ApiLoader.Model;

public sealed class PrototypeApiRoot
{
    [JsonPropertyName("application")]
    public string Application { get; init; } = "";

    [JsonPropertyName("application_version")]
    public string ApplicationVersion { get; init; } = "";

    [JsonPropertyName("api_version")]
    public int ApiVersion { get; init; }

    [JsonPropertyName("stage")]
    public string Stage { get; init; } = "";

    [JsonPropertyName("prototypes")]
    public List<PrototypeDefinition> Prototypes { get; init; } = [];
}