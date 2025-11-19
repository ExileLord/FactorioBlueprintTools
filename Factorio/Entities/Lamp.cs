using Factorio.Concepts;
using Factorio.Defines.Lamp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Factorio.Entities
{
    public class Lamp : BlueprintEntity
    {
        public Lamp()
        {
            Name = "small-lamp";
        }

        // [JsonPropertyName("control_behavior")]
        // [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public new LampControlBehavior? ControlBehavior { get => (LampControlBehavior?)base.ControlBehavior; init { base.ControlBehavior = value; } }

        // [JsonPropertyName("color")]
        // [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Color? Color { get; set; }

        /// <summary>
        /// Whether the lamp is always on.
        /// </summary>
        // [JsonPropertyName("always_on")]
        // [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? AlwaysOn { get; set; }
    }

    public class LampControlBehavior : ControlBehavior
    {
        [JsonPropertyName("use_colors")]
        public bool UseColors { get; init; }

        [JsonPropertyName("red_signal")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SignalID? RedSignal { get; init; }

        [JsonPropertyName("green_signal")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SignalID? GreenSignal { get; init; }

        [JsonPropertyName("blue_signal")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SignalID? BlueSignal { get; init; }

        [JsonPropertyName("rgb_signal")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SignalID? RgbSignal { get; init; }

        [JsonPropertyName("color")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Color? Color { get; init; }

        [JsonPropertyName("color_mode")]
        public ColorMode ColorMode { get; init; } = ColorMode.ColorMapping;
    }
}
