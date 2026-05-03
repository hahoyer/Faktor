namespace Faktor.ApiLoader.Model;

public sealed class RuntimeApiRoot
{
    [JsonPropertyName("application")]
    public string Application { get; init; } = "";

    [JsonPropertyName("stage")]
    public string Stage { get; init; } = ""; // always "runtime"

    [JsonPropertyName("application_version")]
    public string ApplicationVersion { get; init; } = "";

    [JsonPropertyName("api_version")]
    public int ApiVersion { get; init; }

    [JsonPropertyName("classes")]
    public RuntimeClass[] Classes { get; init; } = [];

    [JsonPropertyName("events")]
    public RuntimeEvent[] Events { get; init; } = [];

    [JsonPropertyName("defines")]
    public Define[] Defines { get; init; } = [];

    [JsonPropertyName("concepts")]
    public Concept[] Concepts { get; init; } = [];

    [JsonPropertyName("global_objects")]
    public GlobalObject[] GlobalObjects { get; init; } = [];

    [JsonPropertyName("global_functions")]
    public Method[] GlobalFunctions { get; init; } = [];
}
