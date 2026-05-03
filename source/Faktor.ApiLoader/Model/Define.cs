namespace Faktor.ApiLoader.Model;

/// <summary>Recursive: a Define can contain subkeys (sub-Defines) or values.</summary>
public sealed class Define : ApiMemberBase
{
    [JsonPropertyName("values")]
    public DefineValue[]? Values { get; init; }

    [JsonPropertyName("subkeys")]
    public Define[]? Subkeys { get; init; }
}