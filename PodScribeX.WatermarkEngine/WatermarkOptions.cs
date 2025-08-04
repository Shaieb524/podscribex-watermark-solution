namespace PodScribeX.WatermarkEngine
{
    public enum WatermarkPosition
    {
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight,
        Center
    }

    public class WatermarkOptions
    {
        public WatermarkPosition Position { get; set; } = WatermarkPosition.BottomRight;
        public float Opacity { get; set; } = 0.7f;
        public float Scale { get; set; } = 0.1f;
        public bool Tiled { get; set; } = false;
        public int TileSpacing { get; set; } = 50;
        public int Margin { get; set; } = 20;
        public int JpegQuality { get; set; } = 95;

        public WatermarkOptions()
        {
        }

        public WatermarkOptions(WatermarkPosition position, float opacity, float scale, bool tiled, int tileSpacing)
        {
            Position = position;
            Opacity = opacity;
            Scale = scale;
            Tiled = tiled;
            TileSpacing = tileSpacing;
        }

        public void Validate()
        {
            if (Opacity < 0.0f || Opacity > 1.0f)
                throw new ArgumentException("Opacity must be between 0.0 and 1.0");

            if (Scale <= 0.0f || Scale > 1.0f)
                throw new ArgumentException("Scale must be between 0.0 and 1.0");

            if (TileSpacing < 0)
                throw new ArgumentException("Tile spacing cannot be negative");

            if (Margin < 0)
                throw new ArgumentException("Margin cannot be negative");

            if (JpegQuality < 1 || JpegQuality > 100)
                throw new ArgumentException("JPEG quality must be between 1 and 100");

            if (!Enum.IsDefined(typeof(WatermarkPosition), Position))
                throw new ArgumentException($"Invalid position: {Position}");
        }

        // Helper method to parse string to enum (useful for console/web apps)
        public static WatermarkPosition ParsePosition(string position)
        {
            return position.ToLower() switch
            {
                "top-left" or "topleft" => WatermarkPosition.TopLeft,
                "top-right" or "topright" => WatermarkPosition.TopRight,
                "bottom-left" or "bottomleft" => WatermarkPosition.BottomLeft,
                "bottom-right" or "bottomright" => WatermarkPosition.BottomRight,
                "center" => WatermarkPosition.Center,
                _ => throw new ArgumentException($"Invalid position string: {position}")
            };
        }
    }
}