using Factorio.Concepts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Factorio.Entities
{
    /**
     * enabled 	:: RW boolean	

Turns this constant combinator on and off.
sections new	:: R array[LuaLogisticSection] 	

All logistic sections of this constant combinator.
     */
    public class ConstantCombinator : BlueprintEntity
    {
        public ConstantCombinator()
        {
            Name = "constant-combinator";
        }

        public new ConstantCombinatorControlBehavior ControlBehavior { get => (ConstantCombinatorControlBehavior?)base.ControlBehavior; init { base.ControlBehavior = value; } }
    }

    public class DeciderCombinator : BlueprintEntity
    {
        public DeciderCombinator()
        {
            Name = "decider-combinator";
        }

        public new DeciderCombinatorControlBehavior ControlBehavior { get => (DeciderCombinatorControlBehavior?)base.ControlBehavior; init { base.ControlBehavior = value; } }
    }

    public class ArithmeticCombinator : BlueprintEntity
    {
        public ArithmeticCombinator()
        {
            Name = "arithmetic-combinator";
        }

        public new ArithmeticCombinatorControlBehavior ControlBehavior { get => (ArithmeticCombinatorControlBehavior?)base.ControlBehavior; init { base.ControlBehavior = value; } }
    }

    public class SelectorCombinator : BlueprintEntity
    {
        public SelectorCombinator()
        {
            Name = "selector-combinator";
        }

        public new SelectorCombinatorControlBehavior ControlBehavior { get => (SelectorCombinatorControlBehavior?)base.ControlBehavior; init { base.ControlBehavior = value; } }
    }

    // Goofy structure because of the undocumented nesting in the constant combinator
    public class SectionsNested {
        public SectionsNested(List<LogisticSection> sections) { Sections = sections; }
        public List<LogisticSection> Sections { get; init; }
    }

    public class ConstantCombinatorControlBehavior : ControlBehavior
    {
        public TrueByDefault Enabled { get; set; }

        public SectionsNested Sections { get; init; } = new([]);
    }

    public class DeciderCombinatorControlBehavior : ControlBehavior
    {
        public DeciderCombinatorParameters Parameters { get; init; } = new();
    }

    public class ArithmeticCombinatorControlBehavior : ControlBehavior
    {
    }

    public class SelectorCombinatorControlBehavior : ControlBehavior
    {
    }

    public class DeciderCombinatorParameters
    {
        public List<CircuitCondition> Conditions { get; init; } = [];
        public List<DeciderCombinatorOutput> Outputs { get; init; } = [];
    }

    public class CircuitCondition
    {
        public SignalID? FirstSignal { get; init; }

        public SignalID? SecondSignal { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public ComparatorString Comparator { get; init; }


        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public CircuitNetworkFilter FirstSignalNetworks { get; set; }


        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public CircuitNetworkFilter SecondSignalNetworks { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Constant { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public CircuitConditionConjunction CompareType { get; set; }
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CircuitConditionConjunction
    {
        Or,
        And,
    }

    public readonly struct CircuitNetworkFilter
    {
        public CircuitNetworkFilter()
        {
            Red = true;
            Green = true;
        }

        private CircuitNetworkFilter(bool red, bool green)
        {
            Red = red;
            Green = green;
        }

        public static readonly CircuitNetworkFilter All = new CircuitNetworkFilter();
        public static readonly CircuitNetworkFilter RedOnly = new CircuitNetworkFilter(red: true, green: false);
        public static readonly CircuitNetworkFilter GreenOnly = new CircuitNetworkFilter(red: false, green: true);
        public static readonly CircuitNetworkFilter None = new CircuitNetworkFilter(red: false, green: false);

        [JsonPropertyOrder(0)]
        [JsonRequired]
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public readonly bool Red { get; init; }

        [JsonPropertyOrder(1)]
        [JsonRequired]
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public bool Green { get; init; }
    }

    public class DeciderCombinatorOutput
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SignalID? Signal { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public CircuitNetworkFilter Networks { get; set; }

        /// <summary>
        /// If false, 1 will be used instead of the count of the input signal.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public TrueByDefault CopyCountFromInput { get; set; }
    }

    [JsonConverter(typeof(TrueByDefaultConverter))]
    public readonly struct TrueByDefault(bool value)
    {
        private readonly bool _invertedValue = !value;

        public static implicit operator bool(TrueByDefault trueByDefault) => !trueByDefault._invertedValue;

        public static implicit operator TrueByDefault(bool value) => new TrueByDefault(value);

        public override readonly string ToString() => (!_invertedValue).ToString();
    }

    public class TrueByDefaultConverter : JsonConverter<TrueByDefault>
    {
        public override TrueByDefault Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return new TrueByDefault(reader.GetBoolean());
        }

        public override void Write(Utf8JsonWriter writer, TrueByDefault value, JsonSerializerOptions options)
        {
            if (!value)
            {
                writer.WriteBooleanValue(value);
            }
        }
    }
}