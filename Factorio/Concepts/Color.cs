using System.Text.Json.Serialization;

namespace Factorio.Concepts
{
    /// <summary>
    /// A color in Factorio. When represented as a 32-bit integer, the color is stored as BGRA (little-endian, Blue is least signficant).
    /// </summary>
    /// <param name="Red"></param>
    /// <param name="Green"></param>
    /// <param name="Blue"></param>
    /// <param name="Alpha"></param>
    public record Color(
        [property: JsonPropertyName("r")] double Red = 0.0f,
        [property: JsonPropertyName("g")] double Green = 0.0f,
        [property: JsonPropertyName("b")] double Blue = 0.0f,
        [property: JsonPropertyName("a")] double Alpha = 1.0f)
    {
        public Color(byte red = 0, byte green = 0, byte blue = 0, byte alpha = 255) : this(
            Blue: blue / 255.0,
            Green: green / 255.0,
            Red: red / 255.0,
            Alpha: alpha / 255.0)
        {
        }

        private Color(uint bgra) : this(
            Blue: (bgra & 0xFF) / 255.0,
            Green: (bgra >> 8 & 0xFF) / 255.0,
            Red: (bgra >> 16 & 0xFF) / 255.0,
            Alpha: (bgra >> 24 & 0xFF) / 255.0)
        {
        }

        public static Color FromBGRA(int bgra)
        {
            return new Color((uint)bgra);
        }

        [JsonIgnore]
        public int BGRA
        {
            get
            {
                return BitConverter.ToInt32([
                    (byte)(double.Clamp(Blue, 0.0, 1.0) * 255),
                        (byte)(double.Clamp(Green, 0.0, 1.0) * 255),
                        (byte)(double.Clamp(Red, 0.0, 1.0) * 255),
                        (byte)(double.Clamp(Alpha, 0.0, 1.0) * 255)
                ]);
            }
        }
    }
}
