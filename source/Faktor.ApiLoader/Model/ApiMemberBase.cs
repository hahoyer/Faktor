using hw.Helper;

namespace Faktor.ApiLoader.Model;

/// <summary>Common fields present on every top-level API member.</summary>
public abstract class ApiMemberBase
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("order")]
    public int Order { get; init; }

    [JsonPropertyName("description")]
    public string Description { get; init; } = "";

    [JsonPropertyName("lists")]
    public string[]? Lists { get; init; }

    [JsonPropertyName("examples")]
    public string[]? Examples { get; init; }

    [JsonPropertyName("images")]
    public ApiImage[]? Images { get; init; }

    public override string ToString() => $"{Name}";
}