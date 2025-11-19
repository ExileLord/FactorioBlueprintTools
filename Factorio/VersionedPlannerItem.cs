using Factorio.Concepts;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Factorio
{
    /// <summary>
    /// The base class of anything that can appear in a blueprint book and be serialized to and from a blueprint string.
    /// </summary>
    public abstract class VersionedPlannerItem
    {
        public List<BlueprintSignalIcon>? Icons { get; set; } = [];

        public string? Label { get; init; }

        public string? Description { get; init; }

        [JsonPropertyName("version")]
        [JsonRequired]
        public ulong Version { get; init; } = 562949955518464;

        [JsonPropertyName("quality")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public Quality Quality { get; set; }

        [JsonIgnore]
        public static JsonSerializerOptions FactorioSerializerOptions => new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            WriteIndented = false,
            UnknownTypeHandling = JsonUnknownTypeHandling.JsonElement,
        };

        internal static string CompressJsonToBlueprintString(string rawJson, CompressionLevel compressionLevel = CompressionLevel.SmallestSize)
        {
            byte[] jsonByteArray = Encoding.ASCII.GetBytes(rawJson);

            using MemoryStream jsonStream = new(jsonByteArray);
            using MemoryStream compressedStream = new();
            using (ZLibStream compressor = new(compressedStream, compressionLevel))
            {
                jsonStream.CopyTo(compressor);
            }
            return "0" + Convert.ToBase64String(compressedStream.ToArray());
        }

        internal static string DecompressJsonFromBlueprintString(string blueprintString)
        {
            if (blueprintString[0] != '0')
            {
                throw new ArgumentException("Invalid blueprint string");
            }

            byte[] compressedByteArray = new byte[(blueprintString.Length - 1) * 3 / 4];
            int bytesWritten;

            if (!Convert.TryFromBase64Chars(blueprintString.AsSpan(1), compressedByteArray.AsSpan(), out bytesWritten))
            {
                throw new ArgumentException("Invalid blueprint string");
            }

            using MemoryStream compressedStream = new(compressedByteArray);
            using MemoryStream decompressedStream = new();
            using (ZLibStream decompressor = new(compressedStream, CompressionMode.Decompress))
            {
                decompressor.CopyTo(decompressedStream);
            }

            return Encoding.ASCII.GetString(decompressedStream.ToArray());
        }

        public string ToJson()
        {
            return JsonSerializer.Serialize(this, GetType(), FactorioSerializerOptions);
        }

        public static T FromJson<T>(string json)
            where T : VersionedPlannerItem
        {
            return JsonSerializer.Deserialize<T>(json, FactorioSerializerOptions) ?? throw new JsonException();
        }

        public string ToBlueprintString()
        {
            return CompressJsonToBlueprintString(ToJson());
        }

        public static T FromBlueprintString<T>(string blueprintString)
            where T : VersionedPlannerItem
        {
            return FromJson<T>(DecompressJsonFromBlueprintString(blueprintString));
        }
    }
}
