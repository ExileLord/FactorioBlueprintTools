using Factorio.Defines;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Factorio.Concepts
{
    /// <summary>
    /// Describes a single wire in a blueprint.
    /// </summary>
    /// <param name="SourceEntityNumber">The entity number of the first entity of the pair of connected entities. See <see cref="Entities.BlueprintEntity.EntityNumber"/>.</param>
    /// <param name="SourceWireConnectorId">The way the wire is connected to the first entity. Describes both the color of the wire and connection point. If <see cref="TargetWireConnectorId"/> is a different color than this, the wire will be considered invalid and won't work.</param>
    /// <param name="TargetEntityNumber">The entity number of the second entity of pair of connected entities. See <see cref="Entities.BlueprintEntity.EntityNumber"/>.</param>
    /// <param name="TargetWireConnectorId">The way the wire is connected to the second entity. Describes both the color of the wire and connection point. If <see cref="SourceWireConnectorId"/> is a different color than this, the wire will be considered invalid and won't work.</param>
    [JsonConverter(typeof(BlueprintWireConverter))]
    public record BlueprintWire(ulong SourceEntityNumber, WireConnectorId SourceWireConnectorId, ulong TargetEntityNumber, WireConnectorId TargetWireConnectorId);

    public class BlueprintWireConverter : JsonConverter<BlueprintWire>
    {
        public override BlueprintWire Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException();

            reader.Read();
            ulong firstEntityId = reader.GetUInt64();

            reader.Read();
            WireConnectorId firstConnectionType = (WireConnectorId)reader.GetInt32();

            reader.Read();
            ulong secondEntityId = reader.GetUInt64();

            reader.Read();
            WireConnectorId secondConnectionType = (WireConnectorId)reader.GetInt32();

            reader.Read();
            if (reader.TokenType != JsonTokenType.EndArray)
                throw new JsonException();

            return new BlueprintWire(firstEntityId, firstConnectionType, secondEntityId, secondConnectionType);
        }

        public override void Write(Utf8JsonWriter writer, BlueprintWire value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            writer.WriteNumberValue(value.SourceEntityNumber);
            writer.WriteNumberValue((int)value.SourceWireConnectorId);
            writer.WriteNumberValue(value.TargetEntityNumber);
            writer.WriteNumberValue((int)value.TargetWireConnectorId);
            writer.WriteEndArray();
        }
    }
}
