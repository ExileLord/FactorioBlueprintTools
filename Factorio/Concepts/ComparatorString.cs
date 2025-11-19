using System.Text.Json;
using System.Text.Json.Serialization;

namespace Factorio
{
    public class ComparatorStringConverter : JsonConverter<ComparatorString>
    {
        public override ComparatorString Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string value = reader.GetString() ?? throw new JsonException("Oopsie whoopsie!");

            return value switch
            {
                "<" => ComparatorString.LessThan,
                "=" => ComparatorString.EqualTo,
                ">" => ComparatorString.GreaterThan,
                "≥" => ComparatorString.GreaterThanOrEqualTo,
                ">=" => ComparatorString.GreaterThanOrEqualTo, // Legacy value. Modern blueprints use "≥".
                "≤" => ComparatorString.LessThanOrEqualTo,
                "<=" => ComparatorString.LessThanOrEqualTo, // Legacy value. Modern blueprints use "≤".
                "≠" => ComparatorString.NotEqualTo,
                "!=" => ComparatorString.NotEqualTo, // Legacy value. Modern blueprints use "≠".
                _ => throw new JsonException($"Unknown comparator string: {value}")
            };
        }

        public override void Write(Utf8JsonWriter writer, ComparatorString value, JsonSerializerOptions options)
        {
            string stringValue = value switch
            {
                ComparatorString.LessThan => "<",
                ComparatorString.EqualTo => "=",
                ComparatorString.GreaterThan => ">",
                ComparatorString.GreaterThanOrEqualTo => "≥",
                ComparatorString.LessThanOrEqualTo => "≤",
                ComparatorString.NotEqualTo => "≠",
                _ => throw new JsonException($"Unknown comparator string: {value}")
            };
            writer.WriteStringValue(stringValue);
        }
    }
    // Defaults to "<" if not specified
    [JsonConverter(typeof(ComparatorStringConverter))]
    public enum ComparatorString
    {
        [JsonStringEnumMemberName("<")]
        LessThan = 0,

        [JsonStringEnumMemberName(">")]
        GreaterThan = 1,

        [JsonStringEnumMemberName("=")]
        EqualTo = 2,

        [JsonStringEnumMemberName("≥")] // and >=
        GreaterThanOrEqualTo = 3,

        [JsonStringEnumMemberName("≤")] // and <=
        LessThanOrEqualTo = 4,

        [JsonStringEnumMemberName("≠")] // and !=
        NotEqualTo = 5,
    }
}
