using PodScribeX.WatermarkEngine;

namespace PodScribeX.WatermarkEditor.Windows.Configuration
{
    public static class AppSettings
    {
        public const string APPLICATION_NAME = "PodScribeX Watermark Editor";
        public const string APPLICATION_VERSION = "v1.0";
        
        // Default file and folder settings
        public const string DEFAULT_INPUT_FOLDER = "input_images";
        public const string DEFAULT_OUTPUT_FOLDER = "output_images";
        public const string DEFAULT_WATERMARK_PATH = "watermark_images/watermark.png";
        
        // Default watermark settings
        public const WatermarkPosition DEFAULT_POSITION = WatermarkPosition.BottomRight;
        public const float DEFAULT_OPACITY = 0.5f;
        public const float DEFAULT_SCALE = 0.1f;
        public const bool DEFAULT_TILED = true;
        public const int DEFAULT_TILE_SPACING = 200;
        
        // UI settings
        public const int DEFAULT_FORM_WIDTH = 900;
        public const int DEFAULT_FORM_HEIGHT = 500;
        public const int DEFAULT_PREVIEW_SIZE = 200;
    }
}
