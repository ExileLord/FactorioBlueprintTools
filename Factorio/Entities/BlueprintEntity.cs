using Factorio.Concepts;
using Factorio.Defines;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Factorio.Entities
{
    public class UnknownBlueprintEntity : BlueprintEntity
    {
    }

    [JsonConverter(typeof(BlueprintEntityConverter))]
    public class BlueprintEntity
    {
        /// <summary>
        /// The number of the entity in the blueprint. This is supposed to start at 1 but 0 is accepted.
        /// </summary>
        //[JsonPropertyName("entity_number")]
        [JsonPropertyOrder(-20)]
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public required ulong EntityNumber { get; init; }

        //[JsonPropertyName("name")]
        [JsonPropertyOrder(-19)]
        public required string Name { get; init; }

        //[JsonPropertyName("position")]
        [JsonPropertyOrder(-18)]
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public required MapPosition Position { get; init; }

        //[JsonPropertyName("direction")]
        [JsonPropertyOrder(-17)]
        //[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Direction? Direction { get; init; }

        [JsonPropertyName("mirror")]
        [JsonPropertyOrder(-16)]
        //[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IsMirrored { get; init; }

        //[JsonPropertyName("quality")]
        [JsonPropertyOrder(-15)]
        //[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Quality { get; init; }

        //[JsonPropertyName("control_behavior")]
        [JsonPropertyOrder(-14)]
        //[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ControlBehavior? ControlBehavior { get; init; }

        //[JsonPropertyName("tags")]
        [JsonPropertyOrder(-12)]
        //[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, JsonElement>? Tags { get; init; }


        // [JsonPropertyName("control_behavior")]
        // [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        // public ControlBehavior? ControlBehavior { get; set; }

        [JsonExtensionData]
        public Dictionary<string, JsonElement>? AdditionalData { get; set; }
    }
}
