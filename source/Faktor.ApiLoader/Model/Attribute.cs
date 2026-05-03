namespace Faktor.ApiLoader.Model;

public sealed class Attribute : ApiMemberBase
{
    [JsonPropertyName("notes")]
    public string[]? Notes { get; init; }

    [JsonPropertyName("see_also")]
    public string[]? SeeAlso { get; init; }

    [JsonPropertyName("raises")]
    public EventRaised[]? Raises { get; init; }

    [JsonPropertyName("subclasses")]
    public string[]? Subclasses { get; init; }

    [JsonPropertyName("visibility")]
    public string[]? Visibility { get; init; }

    [JsonPropertyName("deprecated")]
    public bool Deprecated { get; init; }

    /// <summary>Type expression (discriminated union – use JsonElement).</summary>
    [JsonPropertyName("type")]
    public JsonElement Type { get; init; }

    [JsonPropertyName("optional")]
    public bool Optional { get; init; }

    [JsonPropertyName("read")]
    public bool Read { get; init; }

    [JsonPropertyName("write")]
    public bool Write { get; init; }
}