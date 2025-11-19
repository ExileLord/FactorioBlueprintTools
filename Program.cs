using Collections;
using Factorio;
using Factorio.Concepts;
using Factorio.Defines;
using Factorio.Entities;
using ImageMagick;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using static Factorio.Prototypes;

namespace BlueprintTest
{

    internal class IndexedSet<T> : IEnumerable<T>, IReadOnlyList<T>
    {
        // Mapping from element to index
        private readonly Dictionary<T, int> _set;

        // List of unique elements in the order they were added along with the number of times they were added to the collection 
        private readonly List<(T item, int count)> _list;

        public IndexedSet()
        {
            _set = [];
            _list = [];
        }

        public int Count => _list.Count;

        public T this[int index] => _list[index].item;

        public bool Add(T item)
        {
            if (_set.TryGetValue(item, out int index))
            {
                _list[index] = (item, _list[index].count + 1);
                return false;
            }
            else
            {
                _set[item] = _list.Count;
                _list.Add((item, 1));
                return true;
            }
        }

        public bool Remove(T item)
        {
            if (_set.TryGetValue(item, out int index))
            {
                if (_list[index].count > 1)
                {
                    _list[index] = (item, _list[index].count - 1);
                }
                else
                {
                    _set.Remove(item);
                    _list.RemoveAt(index);
                    // Update indices in the dictionary
                    for (int i = index; i < _list.Count; i++)
                    {
                        _set[_list[i].item] = i;
                    }
                }
                return true;
            }
            return false;
        }

        public int GetCount(T item)
        {
            if (_set.TryGetValue(item, out int index))
            {
                return _list[index].count;
            }
            return 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _list.Select(x => x.item).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    internal partial class Program
    {

        /// <summary>
        /// Compresses a blueprint JSON into a blueprint string. Zlib compression info is generated
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private static string Compress(string rawJson)
        {

            byte[] jsonByteArray = Encoding.ASCII.GetBytes(rawJson);

            using (MemoryStream jsonStream = new MemoryStream(jsonByteArray))
            using (MemoryStream compressedStream = new MemoryStream())
            {
                //compressedStream.WriteByte(0x78); //zlib stuff
                //compressedStream.WriteByte(0xDA); //zlib stuff
                using (ZLibStream compressor = new ZLibStream(compressedStream, CompressionMode.Compress))
                {
                    jsonStream.CopyTo(compressor);
                }
                return "0" + Convert.ToBase64String(compressedStream.ToArray());
            }
        }

        private static int[] GetColorSequence(MagickImageCollection image, int x, int y)
        {
            return image.Select(frame => frame.GetPixels()[x, y].ToColor()).Select(color => BitConverter.ToInt32([color.B, color.G, color.R, color.A])).ToArray();
        }

        private class CombinatorColorBuilder
        {

        }

        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Please provide a file path as a command-line argument.");
                return;
            }

            string filePath = args[0];

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"The file '{filePath}' does not exist.");
                return;
            }

            try
            {
                // Example of opening an image file using ImageMagick
                using (var image = new MagickImageCollection(filePath))
                {
                    image.Coalesce();
                    foreach (var frame in image)
                    {
                        frame.Interpolate = PixelInterpolateMethod.Nearest;
                        frame.Scale(frame.Width / 4, frame.Height / 4);
                        // frame.Resize(frame.Width / 2, frame.Height / 2);
                    }
                    Console.WriteLine($"Successfully opened the file: {filePath}");

                    var info = AnimatedChunkInfo.GetAnimationInfo(image);

                    var origPixels = image[0].GetPixels();

                    JsonDocument doc = JsonDocument.Parse(File.ReadAllText("da-prototypes.json"));
                    Bag<SignalID> signals = GenerateCompleteSignalBag(doc);

                    Dictionary<int[], SignalID> colorToSignalMap = new(PixelSequence.Comparer);
                    Random rng = new();

                    SignalID AcquireRandomSignal()
                    {
                        var signal = signals[rng.Next(signals.Count)];
                        signals.RemoveAll(signal);
                        return signal;
                    }

                    List<LogisticFilter>[] frameColorDefinitionFilters = new List<LogisticFilter>[image.Count];


                    for (int i = 0; i < image.Count; i++)
                    {
                        frameColorDefinitionFilters[i] = new();

                        // frameColorDefinitionCombinators[i] = new ConstantCombinator
                        // {
                        //     EntityNumber = (ulong)i,
                        //     Name = "constant-combinator",
                        //     Position = new MapPosition(0, i),
                        //     Direction = Direction.East,
                        //     ControlBehavior = new()
                        //     {
                        //         Enabled = true,
                        //         Sections = new SectionsNested( [ new LogisticSection { Active = true, Multiplier = 1.0f, Filters = frameColorDefinitionFilters[i], Index = 1 } ] )
                        //     }
                        // };
                        // 
                        // combinatorWrapper.Blueprint.Entities.Add(frameColorDefinitionCombinators[i]);
                    }

                    BlueprintWrapper BuildCombinatorBlueprint()
                    {
                        BlueprintWrapper combinatorWrapper = new() { Blueprint = new() };

                        ulong currentCombinatorCount = 0;

                        ConstantCombinator AddNewCombinator(double x, double y)
                        {
                            var filters = new List<LogisticFilter>();

                            var combinator = new ConstantCombinator
                            {
                                EntityNumber = ++currentCombinatorCount,
                                Name = "constant-combinator",
                                Position = new MapPosition(x, y),
                                Direction = Direction.East,
                                ControlBehavior = new()
                                {
                                    Enabled = true,
                                    Sections = new SectionsNested([new LogisticSection { Active = true, Multiplier = 1.0f, Filters = filters, Index = 1 }])
                                }
                            };

                            combinatorWrapper.Blueprint.Entities.Add(combinator);

                            return combinator;
                        }

                        for (int frame = 0; frame < frameColorDefinitionFilters.Length; frame++)
                        {
                            List<LogisticFilter>? signalList = frameColorDefinitionFilters[frame];
                            var arr = signalList.ToArray();

                            int i = 0;

                            while (i < arr.Length - 1000)
                            {
                                var slice = arr.AsSpan()[i..(i + 1000)];
                                var combinator = AddNewCombinator(i / 1000, frame);
                                combinator.ControlBehavior.Sections.Sections[0].Filters = slice.ToArray().ToList(); // behold the power of spans
                                i += 1000;
                            }
                            {
                                var slice = arr.AsSpan()[i..];
                                var combinator = AddNewCombinator(i / 1000, frame);
                                combinator.ControlBehavior.Sections.Sections[0].Filters = slice.ToArray().ToList(); // behold the power of spans
                            }
                        }

                        return combinatorWrapper;
                    }

                    SignalID GetSignalForColorSequence(int[] colorSequence)
                    {
                        if (colorToSignalMap.TryGetValue(colorSequence, out var signal))
                        {
                            return signal;
                        }

                        signal = AcquireRandomSignal();
                        colorToSignalMap[colorSequence] = signal;

                        // Add the new color sequences to the constant combinators
                        for (int i = 0; i < image.Count; i++)
                        {
                            if (colorSequence[i] == 0)
                            {
                                // We can skip pure black signals to save a little combinator space!
                                continue;
                            }

                            int count = frameColorDefinitionFilters[i].Count;

                            frameColorDefinitionFilters[i].Add(new LogisticFilter
                            {
                                Index = (count % 1000) + 1,
                                Value = new SignalFilter
                                {
                                    Type = signal.Type,
                                    Name = signal.Name,
                                    Quality = signal.Quality,
                                    Comparator = ComparatorString.EqualTo,
                                    Count = colorSequence[i]
                                },
                            });
                        }

                        return signal;
                    }

                    BlueprintWrapper wrapper = new() { Blueprint = new() };

                    for (int y = 0; y < image[0].Height; y++)
                    {
                        for (int x = 0; x < image[0].Width; x++)
                        {
                            ulong entityNumber = (ulong)(x + y * image[0].Width);

                            var color = origPixels[x, y]?.ToColor() ?? throw new Exception();

                            var colorSequence = GetColorSequence(image, x, y);

                            var signal = GetSignalForColorSequence(colorSequence);

                            wrapper.Blueprint.Entities.Add(new Lamp
                            {
                                EntityNumber = entityNumber,
                                Name = "small-lamp",
                                Position = new MapPosition(x, y),
                                AlwaysOn = true,
                                Color = new(color.R / 255.0, color.G / 255.0, color.B / 255.0, (color.R + color.G + color.B) / (255.0 * 3)),
                                ControlBehavior = new()
                                {
                                    UseColors = true,
                                    ColorMode = Factorio.Defines.Lamp.ColorMode.PackedRGB,
                                    RgbSignal = signal,
                                },
                            });

                            if (x > 0)
                            {
                                wrapper.Blueprint.Wires.Add(new(
                                    SourceEntityNumber: entityNumber - 1,
                                    SourceWireConnectorId: WireConnectorId.CircuitGreen,
                                    TargetEntityNumber: entityNumber,
                                    TargetWireConnectorId: WireConnectorId.CircuitGreen));
                            }
                            else if (y > 0)
                            {
                                wrapper.Blueprint.Wires.Add(new(
                                    SourceEntityNumber: entityNumber - image[0].Width,
                                    SourceWireConnectorId: WireConnectorId.CircuitGreen,
                                    TargetEntityNumber: entityNumber,
                                    TargetWireConnectorId: WireConnectorId.CircuitGreen));
                            }
                        }
                    }

                    var combinatorWrapper = BuildCombinatorBlueprint();

                    BlueprintWrapper lmaoBook = new() { BlueprintBook = new() { Quality = Quality.Legendary, Description = "I am the law." } };
                    lmaoBook.BlueprintBook.Blueprints = new()
                    {
                        new BlueprintWrapper()
                        {
                            Blueprint = new Blueprint()
                            {
                                Quality = Quality.Legendary,
                                Description = "???"
                            }
                        }
                    };
                    File.WriteAllText("testbook.json", lmaoBook.ToJson());
                    File.WriteAllText("testbook.txt", lmaoBook.ToBlueprintString());

                    //string s = JsonSerializer.Serialize(wrapper);
                    File.WriteAllText("blueprint.json", wrapper.ToJson());

                    //string compressed = Compress(s);
                    File.WriteAllText("blueprintString.txt", wrapper.ToBlueprintString());

                    //string s = JsonSerializer.Serialize(wrapper);
                    File.WriteAllText("combinator_blueprint.json", combinatorWrapper.ToJson());

                    //string compressed = Compress(s);
                    File.WriteAllText("combinator_blueprint_string.txt", combinatorWrapper.ToBlueprintString());

                    MagickImage mask = new MagickImage(MagickColors.Magenta, image[0].Width, image[0].Height);

                    using (var pixels = mask.GetPixels())
                    {
                        for (int y = 0; y < mask.Height; y++)
                        {
                            for (int x = 0; x < mask.Width; x++)
                            {
                                // Example manipulation: set each pixel to black
                                if (!info.isPixelAnimated[x, y])
                                {
                                    pixels.SetPixel(origPixels[x, y]);
                                }
                            }
                        }

                    }

                    mask.Write("dose_mask.png");


                    Console.WriteLine("Yay!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while opening the file: {ex.Message}");
            }
        }

        /// <summary>
        /// Given a prototypes JSON document, generates a bag of all possible signals
        /// </summary>
        private static Bag<SignalID> GenerateCompleteSignalBag(JsonDocument doc)
        {
            Bag<SignalID> signals = new();

            static SignalID[] GetAllQualities(SignalID signal)
            {
                return
                [
                    signal with { Quality = Quality.Normal },
                    signal with { Quality = Quality.Uncommon },
                    signal with { Quality = Quality.Rare },
                    signal with { Quality = Quality.Epic },
                    signal with { Quality = Quality.Legendary },
                    signal with { Quality = Quality.Unknown}
                ];
            }

            static bool IsParameter(JsonElement element)
            {
                return element.ValueKind == JsonValueKind.Object
                    && element.TryGetProperty("parameter", out var parameter)
                    && parameter.ValueKind == JsonValueKind.True;
            }

            void AddSignalsFor(string prototypeTableName, SignalIDType signalIDType, IEnumerable<(string propertyName, JsonValueKind forbiddenValue)>? forbiddenSignalConditions = null)
            {
                foreach (var prototype in doc.RootElement.GetProperty(prototypeTableName).EnumerateObject())
                {
                    AddPrototypeToSignalBag(prototype, signals, signalIDType, forbiddenSignalConditions);
                }

                static void AddPrototypeToSignalBag(JsonProperty prototype, Bag<SignalID> signals, SignalIDType signalIDType, IEnumerable<(string propertyName, JsonValueKind forbiddenValue)>? ignoredProperties)
                {
                    // Skip parameters as they can't be used as real signals
                    if (IsParameter(prototype.Value))
                    {
                        return;
                    }

                    // Skip any specifically forbidden prototypes
                    if (ignoredProperties != null)
                    {
                        foreach (var (propertyName, forbiddenValue) in ignoredProperties)
                        {
                            if (prototype.Value.TryGetProperty(propertyName, out var propertyValue) && propertyValue.ValueKind == forbiddenValue)
                            {
                                return;
                            }
                        }
                    }

                    signals.AddRange(GetAllQualities(new SignalID(prototype.Name, signalIDType)));
                }
            }

            AddSignalsFor("item", SignalIDType.Item);
            AddSignalsFor("fluid", SignalIDType.Fluid);
            AddSignalsFor("entity", SignalIDType.Entity);
            AddSignalsFor("virtual_signal", SignalIDType.Virtual, [("special", JsonValueKind.True)]);
            AddSignalsFor("space_location", SignalIDType.SpaceLocation);
            AddSignalsFor("asteroid_chunk", SignalIDType.AsteroidChunk);
            AddSignalsFor("recipe", SignalIDType.Recipe);
            AddSignalsFor("quality", SignalIDType.Quality);

            // foreach (var item in doc.RootElement.GetProperty("item").EnumerateObject())
            // {
            //     if (IsParameter(item.Value))
            //     {
            //         continue;
            //     }
            //     signals.AddRange(GetAllQualities(new SignalID(item.Name, SignalIDType.Item)));
            // }
            // 
            // 
            // foreach (var fluid in doc.RootElement.GetProperty("fluid").EnumerateObject())
            // {
            //     if (IsParameter(fluid.Value))
            //     {
            //         continue;
            //     }
            //     signals.AddRange(GetAllQualities(new SignalID(fluid.Name, SignalIDType.Fluid)));
            // }
            // 
            // foreach (var entity in doc.RootElement.GetProperty("entity").EnumerateObject())
            // {
            //     if (IsParameter(entity.Value))
            //     {
            //         continue;
            //     }
            //     signals.AddRange(GetAllQualities(new SignalID(entity.Name, SignalIDType.Entity)));
            // }
            // 
            // foreach (var virtualSignal in doc.RootElement.GetProperty("virtual_signal").EnumerateObject())
            // {
            //     if (IsParameter(virtualSignal.Value))
            //     {
            //         continue;
            //     }
            //     if (virtualSignal.Value.TryGetProperty("special", out JsonElement specialValue) && specialValue.ValueKind == JsonValueKind.True)
            //     {
            //         // Can't use these!
            //         continue;
            //     }
            // 
            //     signals.AddRange(GetAllQualities(new SignalID(virtualSignal.Name, SignalIDType.Virtual)));
            // }
            // 
            // foreach (var spaceLocation in doc.RootElement.GetProperty("space_location").EnumerateObject())
            // {
            //     if (IsParameter(spaceLocation.Value))
            //     {
            //         continue;
            //     }
            //     signals.AddRange(GetAllQualities(new SignalID(spaceLocation.Name, SignalIDType.SpaceLocation)));
            // }
            // 
            // foreach (var asteroidChunk in doc.RootElement.GetProperty("asteroid_chunk").EnumerateObject())
            // {
            //     if (IsParameter(asteroidChunk.Value))
            //     {
            //         continue;
            //     }
            //     signals.AddRange(GetAllQualities(new SignalID(asteroidChunk.Name, SignalIDType.AsteroidChunk)));
            // }
            // 
            // foreach (var recipe in doc.RootElement.GetProperty("recipe").EnumerateObject())
            // {
            //     if (IsParameter(recipe.Value))
            //     {
            //         continue;
            //     }
            //     signals.AddRange(GetAllQualities(new SignalID(recipe.Name, SignalIDType.Recipe)));
            // }
            // 
            // foreach (var quality in doc.RootElement.GetProperty("quality").EnumerateObject())
            // {
            //     if (IsParameter(quality.Value))
            //     {
            //         continue;
            //     }
            //     signals.AddRange(GetAllQualities(new SignalID(quality.Name, SignalIDType.Quality)));
            // }

            return signals;
        }
    }
}