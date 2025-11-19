using System.Text.Json.Serialization;

namespace Factorio.Concepts
{
    /// <summary>
    /// An icon in a blueprint
    /// </summary>
    /// <param name="Signal">The icon to use.</param>
    /// <param name="Index">Index of the icon in the blueprint icons slots. An integer in the range [1, 4].</param>
    public record BlueprintSignalIcon(
        [property: JsonPropertyName("signal")] SignalID Signal,
        [property: JsonPropertyName("index")] int Index);
}
