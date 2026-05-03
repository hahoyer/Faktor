namespace Faktor.ApiLoader.Model;

public sealed class GlobalObject : ApiMemberBase
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = "";
}