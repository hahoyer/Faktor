namespace Faktor.ApiLoader.Model;

/// <summary>
///     Operators share the Method/Attribute shape but carry an operator name
///     ("call", "index", "length") instead of a regular identifier.
///     They are emitted as a separate array on Class to keep them distinct.
/// </summary>
public sealed class Operator : ApiMemberBase
{
    // "call"  → method-like  (has parameters / return_values)
    // "index" → attribute-like (has type / read / write)
    // "length"→ attribute-like

    [JsonPropertyName("parameters")]
    public Parameter[]? Parameters { get; init; }

    [JsonPropertyName("return_values")]
    public Parameter[]? ReturnValues { get; init; }

    [JsonPropertyName("type")]
    public JsonElement? Type { get; init; }

    [JsonPropertyName("read")]
    public bool Read { get; init; }

    [JsonPropertyName("write")]
    public bool Write { get; init; }

    [JsonPropertyName("optional")]
    public bool Optional { get; init; }
}