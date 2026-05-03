namespace Faktor.ApiLoader.Model;

public sealed class Method : ApiMemberBase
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

    [JsonPropertyName("format")]
    public MethodFormat Format { get; init; } = new();

    [JsonPropertyName("parameters")]
    public Parameter[] Parameters { get; init; } = [];

    [JsonPropertyName("variant_parameter_groups")]
    public ParameterGroup[]? VariantParameterGroups { get; init; }

    [JsonPropertyName("variant_parameter_description")]
    public string? VariantParameterDescription { get; init; }

    [JsonPropertyName("return_values")]
    public Parameter[] ReturnValues { get; init; } = [];
}