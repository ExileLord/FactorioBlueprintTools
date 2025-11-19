using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Factorio.Concepts
{
    /// <summary>
    /// A signal ID, that is a "type" of signal that could be sent on a red or green wire in factorio.
    /// </summary>
    /// <param name="Name">The name of the instance of type <see cref="Type"/>. If <see cref="Type"/> is omitted, <see cref="SignalIDType.Item"/> is assumed.</param>
    /// <param name="Type">The type of instance of the signal such as item, entity, or fluid. See <see cref="SignalIDType"/> for complete information about possible signal types.</param>
    /// <param name="Quality">The quality of the signal. Signals of the same name and type but differing quality are cosndiered unique.</param>
    public record SignalID(
        [property: JsonPropertyName("name")]
            string Name,
        [property: JsonPropertyName("type")]
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
            SignalIDType Type = SignalIDType.Item,
        [property: JsonPropertyName("quality")]
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
            Quality Quality = Quality.Normal);
}
