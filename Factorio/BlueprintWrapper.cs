using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Factorio
{
    public class BlueprintBook : VersionedPlannerItem
    {
        [JsonPropertyName("blueprints")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<BlueprintWrapper>? Blueprints { get; set; }

        [JsonPropertyName("item")]
        public string Item { get; set; } = "blueprint-book";
    }

    public class BlueprintWrapper
    {
        [JsonIgnore]
        [MemberNotNullWhen(true, nameof(Blueprint))]
        public bool IsBlueprint => Blueprint != null;

        [JsonIgnore]
        [MemberNotNullWhen(true, nameof(BlueprintBook))]
        public bool IsBlueprintBook => BlueprintBook != null;

        [JsonPropertyName("blueprint")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Blueprint? Blueprint { get; set; }

        [JsonPropertyName("blueprint_book")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public BlueprintBook? BlueprintBook { get; set; }

        [JsonPropertyName("index")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Index { get; set; }

        public readonly static JsonSerializerOptions SerializerOptions = new JsonSerializerOptions()
        {
        };

        public string ToJson()
        {
            return JsonSerializer.Serialize(this, GetType(), VersionedPlannerItem.FactorioSerializerOptions);
        }

        public string ToBlueprintString()
        {
            return VersionedPlannerItem.CompressJsonToBlueprintString(ToJson());
        }
    }
}
