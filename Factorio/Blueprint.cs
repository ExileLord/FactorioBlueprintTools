using Factorio.Concepts;
using Factorio.Defines;
using Factorio.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Factorio
{
    public class BlueprintTile
    {
        [JsonPropertyName("name")]
        public required string Name { get; init; }

        [JsonPropertyName("position")]
        public required MapPosition Position { get; init; }

        [JsonPropertyName("quality")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Quality { get; init; }

        [JsonExtensionData]
        public Dictionary<string, JsonElement>? AdditionalData { get; set; }
    }

    public class Blueprint : VersionedPlannerItem
    {
        [JsonPropertyName("entities")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<BlueprintEntity> Entities { get; set; } = [];

        [JsonPropertyName("tiles")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<BlueprintTile> Tiles { get; set; } = [];

        [JsonPropertyName("item")]
        public string Item { get; set; } = "blueprint";

        [JsonPropertyName("wires")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<BlueprintWire> Wires { get; set; } = [];
    }
}
