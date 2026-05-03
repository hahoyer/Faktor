namespace Faktor.ApiLoader.Model;

public sealed class ParameterGroup : ApiMemberBase
{
    [JsonPropertyName("parameters")]
    public Parameter[] Parameters { get; init; } = [];
}