namespace Faktor.ApiLoader.Model;

public sealed class MethodFormat
{
    /// <summary>
    ///     When true, all parameters are passed as a single table instead of
    ///     positional arguments.
    /// </summary>
    [JsonPropertyName("takes_table")]
    public bool TakesTable { get; init; }

    /// <summary>
    ///     Only present (and meaningful) when <see cref="TakesTable" /> is true.
    ///     When true, the table argument itself is optional.
    /// </summary>
    [JsonPropertyName("table_optional")]
    public bool? TableOptional { get; init; }
}