using Factorio.Concepts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Factorio.Entities
{
    /**
     *set_slot(slot_index, filter) 		

Sets logistic request and auto-trash slot to the given value. [...]
get_slot(slot_index) 	→ LogisticFilter	

Gets current settings of logistic request and auto-trash from the given slot.
clear_slot(slot_index) 		

Clears the logistic request and auto-trash from the given slot. [...]
owner 	:: R LuaEntity	

The LuaEntity owner of this LuaLogisticSection.
index 	:: R uint	

The section index of this section.
filters 	:: RW array[LogisticFilter] 	

The logistic filters for this section. [...]
filters_count 	:: R uint	

Amount of filters this section has
group 	:: RW string	

The group this section belongs to. [...]
type 	:: R defines.logistic_section_type	

The type of this logistic section. [...]
is_manual 	:: R boolean	

Shortcut to check whether LuaLogisticSection::type is equal to manual.
active 	:: RW boolean	

Whether this section is active. [...]
multiplier 	:: RW float	

Multiplier applied to all filters before they are used by game. [...]
valid 	:: R boolean	

Is this object valid? [...]
object_name 	:: R string	

The class name of this object. [...]
     */

    //A signal filter may be specified in two ways, either as a string which is a virtual signal name or item prototype name or as a table.
    public class SignalFilter
    {
        [JsonPropertyName("type")]
        public SignalIDType Type { get; init; }

        [JsonPropertyName("name")]
        public string Name { get; init; }

        [JsonPropertyName("quality")]
        public Quality? Quality { get; init; }

        [JsonPropertyName("comparator")]
        public ComparatorString? Comparator { get; init; }

        public int? Count { get; set; }
    }

    public class LogisticFilter
    {
        [JsonIgnore]
        public SignalFilter? Value { get; init; }

        // Discount flattening
        public SignalIDType? Type => Value?.Type;
        public string? Name => Value?.Name;
        public Quality? Quality => Value?.Quality;
        public ComparatorString? Comparator => Value?.Comparator;
        public int? Count => Value?.Count;
        //

        public int? Index { get; init; }

        [JsonPropertyName("min")]
        public int? Min { get; init; }

        [JsonPropertyName("max")]
        public int? Max { get; init; }

        [JsonPropertyName("minimum_delivery_count")]
        public int? MinimumDeliveryCount { get; init; }

        [JsonPropertyName("import_from")]
        public string? ImportFrom { get; init; } //SpaceLocationId

    }

    public class LogisticSection
    {
        [JsonPropertyName("index")]
        public uint Index { get; set; }

        [JsonPropertyName("filters")]
        public List<LogisticFilter> Filters { get; set; } = [];

        [JsonPropertyName("group")]
        public string? Group { get; set; } = null;

        [JsonPropertyName("active")]
        public TrueByDefault Active { get; set; }

        [JsonPropertyName("multiplier")]
        public float Multiplier { get; set; } = 1.0f;
    }
}
