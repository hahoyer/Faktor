namespace Faktor.ApiLoader.Model;

public sealed class Parameter : ApiMemberBase
{
    /// <summary>Type expression (discriminated union – use JsonElement).</summary>
    [JsonPropertyName("type")]
    public JsonElement Type { get; init; }

    [JsonPropertyName("optional")]
    public bool Optional { get; init; }
}