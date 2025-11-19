using ImageMagick;

namespace BlueprintTest
{

    internal partial class Program
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="isPixelAnimated"></param>
        /// <param name="colorToCoordinateMap"></param>
        /// <param name="uniqueColors"></param>
        internal readonly record struct AnimatedChunkInfo(bool[,] isPixelAnimated,
            Dictionary<int, List<(int frame, int x, int y)>> colorToCoordinateMap,
            Dictionary<int[], List<(int x, int y)>> colorSequenceToCoordinateMap,
            HashSet<int> uniqueColors)
        {
            public static implicit operator (bool[,] isPixelAnimated, Dictionary<int, List<(int frame, int x, int y)>> colorToCoordinateMap, Dictionary<int[], List<(int x, int y)>> colorSequenceToCoordinateMap, HashSet<int> uniqueColors)(AnimatedChunkInfo value)
            {
                return (value.isPixelAnimated, value.colorToCoordinateMap, value.colorSequenceToCoordinateMap, value.uniqueColors);
            }

            public static implicit operator AnimatedChunkInfo((bool[,] isPixelAnimated, Dictionary<int, List<(int frame, int x, int y)>> colorToCoordinateMap, Dictionary<int[], List<(int x, int y)>> colorSequenceToCoordinateMap, HashSet<int> uniqueColors) value)
            {
                return new AnimatedChunkInfo(value.isPixelAnimated, value.colorToCoordinateMap, value.colorSequenceToCoordinateMap, value.uniqueColors);
            }

            internal static AnimatedChunkInfo GetAnimationInfo(MagickImageCollection animatedGif)
            {
                var frames = animatedGif.Select(frame => frame.GetPixels()).ToArray();

                static bool IsPixelAnimated(in IPixelCollection<byte>[] frames, int x, int y)
                {
                    if (frames.Length <= 1)
                    {
                        return false;
                    }

                    var pixelColor = frames[0][x, y].ToColor();

                    for (int i = 1; i < frames.Length; ++i)
                    {
                        if (!pixelColor.Equals(frames[i][x, y].ToColor()))
                        {
                            return true;
                        }
                    }

                    return false;
                }

                static int ColorToInt(IPixel<byte> pixel)
                {
                    var color = pixel.ToColor();
                    return BitConverter.ToInt32([color.B, color.G, color.R, color.A]);
                }

                //
                Dictionary<int, List<(int frame, int x, int y)>> pixelMap = new();
                Dictionary<int[], List<(int x, int y)>> animatedPixelMap = new(PixelSequence.Comparer);
                HashSet<int> uniqueColors = new();

                // 2D boolean array checking whether a pixel is animated, that is, it changes in at least one frame
                bool[,] isPixelAnimated = new bool[animatedGif[0].Width, animatedGif[0].Height];

                for (int y = 0; y < animatedGif[0].Height; y++)
                {
                    for (int x = 0; x < animatedGif[0].Width; x++)
                    {
                        bool isAnimated = IsPixelAnimated(in frames, x, y);
                        isPixelAnimated[x, y] = isAnimated;

                        if (isAnimated)
                        {
                            for (int i = 0; i < frames.Length; i++)
                            {
                                var rawColor = ColorToInt(frames[i][x, y]);
                                uniqueColors.Add(rawColor);

                                if (!pixelMap.TryGetValue(rawColor, out var colorInstances))
                                {
                                    colorInstances = new List<(int frame, int x, int y)>();
                                    pixelMap[rawColor] = colorInstances;
                                }

                                colorInstances.Add((i, x, y));
                            }

                            int[] rawColorSequence = frames.Select(frame => ColorToInt(frame[x, y])).ToArray();
                            if (!animatedPixelMap.TryGetValue(rawColorSequence, out var colorSequenceInstances))
                            {
                                colorSequenceInstances = new List<(int x, int y)>();
                                animatedPixelMap[rawColorSequence] = colorSequenceInstances;
                            }

                            colorSequenceInstances.Add((x, y));
                        }
                    } //x
                } //y
                Console.WriteLine("Yo!");

                return new AnimatedChunkInfo(isPixelAnimated, pixelMap, animatedPixelMap, uniqueColors);


            }

        }
    }
}