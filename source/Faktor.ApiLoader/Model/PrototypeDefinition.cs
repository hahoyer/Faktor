namespace Faktor.ApiLoader.Model;

public sealed class PrototypeDefinition
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("order")]
    public int Order { get; init; }

    [JsonPropertyName("description")]
    public string Description { get; init; } = "";

    [JsonPropertyName("examples")]
    public List<string>? Examples { get; init; }

    [JsonPropertyName("parent")]
    public string? Parent { get; init; }

    [JsonPropertyName("abstract")]
    public bool Abstract { get; init; }

    [JsonPropertyName("typename")]
    public string? Typename { get; init; }

    [JsonPropertyName("deprecated")]
    public bool Deprecated { get; init; }

    [JsonPropertyName("visibility")]
    public List<string>? Visibility { get; init; }

    [JsonPropertyName("instance_limit")]
    public int? InstanceLimit { get; init; }

    [JsonPropertyName("properties")]
    public List<PrototypeProperty> Properties { get; init; } = [];

    public override string ToString() => $"{Name}";
}
