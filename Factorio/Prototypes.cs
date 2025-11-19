using ImageMagick;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO.Compression;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;

namespace Factorio
{

    public static partial class Prototypes
    {

        public class CombinatorControlBehavior
        {
            // [JsonPropertyName("filters")]
            // public List<CombinatorFilter> Filters { get; set; } = [];
        }

        // defines.control_behavior.lamp.color_mode.color_mapping
        // defines.control_behavior.lamp.color_mode.components
        // defines.control_behavior.lamp.color_mode.packed_rgb


        // A circuit network signal
        // public class Signal
        // {
        //     [JsonPropertyName("name")]
        //     public string Name { get; set; } = "";
        // 
        //     [JsonPropertyName("type")]
        //     [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        //     public SignalType Type { get; set; } = SignalType.Item;
        // 
        //     [JsonPropertyName("quality")]
        //     [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        //     public Quality Quality { get; set; } = Quality.Common;
        // }
    }
}
