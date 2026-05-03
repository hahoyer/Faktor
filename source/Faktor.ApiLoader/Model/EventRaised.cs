namespace Faktor.ApiLoader.Model;

/// <summary>Describes when and how a method/attribute raises an event.</summary>
public sealed class EventRaised
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("timeframe")]
    public string Timeframe { get; init; } = ""; // "instantly" | "current_tick" | "future_tick"

    [JsonPropertyName("optional")]
    public bool Optional { get; init; }
}