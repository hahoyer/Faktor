namespace Faktor.ApiLoader.Model;

public sealed class Concept : ApiMemberBase
{
    [JsonPropertyName("notes")]
    public string[]? Notes { get; init; }

    [JsonPropertyName("see_also")]
    public string[]? SeeAlso { get; init; }

    [JsonPropertyName("deprecated")]
    public bool Deprecated { get; init; }

    /// <summary>
    ///     The concept's type expression. Can be a simple string (builtin,
    ///     "LuaStruct", etc.) or a complex_type object. Kept as JsonElement
    ///     because of the discriminated-union nature of the type field.
    /// </summary>
    [JsonPropertyName("type")]
    public JsonElement Type { get; init; }
}