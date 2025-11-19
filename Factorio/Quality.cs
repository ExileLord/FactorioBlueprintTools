using System.Text.Json.Serialization;

namespace Factorio
{
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum Quality
        {
            [JsonStringEnumMemberName("normal")]
            Normal,
            [JsonStringEnumMemberName("uncommon")]
            Uncommon,
            [JsonStringEnumMemberName("rare")]
            Rare,
            [JsonStringEnumMemberName("epic")]
            Epic,
            [JsonStringEnumMemberName("legendary")]
            Legendary,
            [JsonStringEnumMemberName("quality-unknown")]
            Unknown
    }
}
