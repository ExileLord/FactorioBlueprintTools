using System.Diagnostics;
using System.Text.Json.Serialization;

namespace Factorio.Concepts
{
    [DebuggerDisplay("{ToString()}")]
    public record MapPosition(
            [property: JsonRequired]
            [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)]
            double X,
            [property: JsonRequired]
            [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)]
            double Y)
    {
        public MapPosition(int x, int y) : this((double)x, (double)y)
        {
        }

        public MapPosition(long x, long y) : this((double)x, (double)y)
        {
        }

        // Implicit conversion from (int, int) to MapPosition
        public static implicit operator MapPosition((int x, int y) tuple) => new(tuple.x, tuple.y);

        // Implicit conversion from (long, long) to MapPosition
        public static implicit operator MapPosition((long x, long y) tuple) => new(tuple.x, tuple.y);

        // Implicit conversion from (double, double) to MapPosition
        public static implicit operator MapPosition((double x, double y) tuple) => new(tuple.x, tuple.y);

        // Implicit conversion from MapPosition to (int, int)
        public static implicit operator (int x, int y)(MapPosition position) => ((int)position.X, (int)position.Y);

        // Implicit conversion from MapPosition to (long, long)
        public static implicit operator (long x, long y)(MapPosition position) => ((long)position.X, (long)position.Y);

        // Implicit conversion from MapPosition to (double, double)
        public static implicit operator (double x, double y)(MapPosition position) => (position.X, position.Y);

        public override string ToString() => $"{{X={X}, Y={Y}}}";
    }
}
