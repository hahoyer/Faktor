namespace Faktor.ApiLoader.Model;

public sealed class PrototypeProperty
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("order")]
    public int Order { get; init; }

    [JsonPropertyName("description")]
    public string Description { get; init; } = "";

    [JsonPropertyName("override")]
    public bool Override { get; init; }

    [JsonPropertyName("type")]
    public JsonElement Type { get; init; }

    [JsonPropertyName("optional")]
    public bool Optional { get; init; }

    [JsonPropertyName("default")]
    public JsonElement? Default { get; init; }

    [JsonPropertyName("examples")]
    public List<string>? Examples { get; init; }

    [JsonPropertyName("visibility")]
    public List<string>? Visibility { get; init; }
}
