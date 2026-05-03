namespace Faktor.ApiLoader.Model;

public sealed class RuntimeClass : ApiMemberBase
{
    [JsonPropertyName("notes")]
    public string[]? Notes { get; init; }

    [JsonPropertyName("see_also")]
    public string[]? SeeAlso { get; init; }

    /// <summary>Single parent class name (null for root classes).</summary>
    [JsonPropertyName("parent")]
    public string? Parent { get; init; }

    [JsonPropertyName("abstract")]
    public bool Abstract { get; init; }

    [JsonPropertyName("deprecated")]
    public bool Deprecated { get; init; }

    [JsonPropertyName("methods")]
    public Method[] Methods { get; init; } = [];

    [JsonPropertyName("attributes")]
    public Attribute[] Attributes { get; init; } = [];

    [JsonPropertyName("operators")]
    public Operator[] Operators { get; init; } = [];
}