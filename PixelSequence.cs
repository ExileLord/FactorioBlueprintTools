namespace BlueprintTest
{
    internal static class PixelSequence
    {
        private class PixelSequenceComparer : IEqualityComparer<int[]>
        {
            public bool Equals(int[] x, int[] y)
            {
                return x.SequenceEqual(y);
            }
            public int GetHashCode(int[] obj)
            {
                return obj.Aggregate(0, (current, t) => current ^ t);
            }
        }

        private static readonly PixelSequenceComparer _comparer = new();

        public static IEqualityComparer<int[]> Comparer => _comparer;
    }
}