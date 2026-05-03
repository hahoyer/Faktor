namespace Faktor.ApiLoader.Model;

public sealed class RuntimeEvent : ApiMemberBase
{
    [JsonPropertyName("notes")]
    public string[]? Notes { get; init; }

    [JsonPropertyName("see_also")]
    public string[]? SeeAlso { get; init; }

    [JsonPropertyName("deprecated")]
    public bool Deprecated { get; init; }

    [JsonPropertyName("data")]
    public Parameter[] Data { get; init; } = [];

    [JsonPropertyName("filter")]
    public string? Filter { get; init; }
}