namespace Faktor.ApiLoader.Model;

public sealed class ApiImage
{
    [JsonPropertyName("filename")]
    public string Filename { get; init; } = "";

    [JsonPropertyName("caption")]
    public string? Caption { get; init; }
}