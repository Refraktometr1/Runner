namespace CodeBase.Logic
{
    internal static class RoadDimensions
    {
        // The original 10 m tile has 3 m lanes and half a metre of shoulder on each side.
        public const float WidthScale = 1.1f;
        public const float LaneWidth = 3f * WidthScale;
        public const float EdgeOffset = 5f * (WidthScale - 1f);
    }
}
