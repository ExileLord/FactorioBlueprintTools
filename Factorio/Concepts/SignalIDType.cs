using System.Text.Json.Serialization;

namespace Factorio.Concepts
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SignalIDType
    {
        [JsonStringEnumMemberName("item")]
        Item,
        [JsonStringEnumMemberName("fluid")]
        Fluid,
        [JsonStringEnumMemberName("virtual")]
        Virtual,
        [JsonStringEnumMemberName("entity")]
        Entity,
        [JsonStringEnumMemberName("recipe")]
        Recipe,
        [JsonStringEnumMemberName("space-location")]
        SpaceLocation,
        [JsonStringEnumMemberName("asteroid-chunk")]
        AsteroidChunk,
        [JsonStringEnumMemberName("quality")]
        Quality,
    }
}
