using PodScribeX.WatermarkEngine;

namespace PodScribeX.WatermarkEditor.Console
{
    class Program
    {
        // Default settings
        private const string DEFAULT_INPUT_FOLDER = "input_images";
        private const string DEFAULT_OUTPUT_FOLDER = "output_images";
        private const string DEFAULT_WATERMARK_PATH = "watermark_images/watermark.png";
        private const WatermarkPosition DEFAULT_POSITION = WatermarkPosition.BottomRight;
        private const float DEFAULT_OPACITY = 0.5f;
        private const float DEFAULT_SCALE = 0.1f;
        private const bool DEFAULT_TILED = true;
        private const int DEFAULT_TILE_SPACING = 200;

        static async Task Main(string[] args)
        {
            System.Console.WriteLine("PodScribeX Watermark Editor - Console v1.0");
            System.Console.WriteLine("==========================================");
            System.Console.WriteLine();

            try
            {
                var options = ParseArguments(args);
                await ProcessImages(options);
            }
            catch (Exception ex)
            {
                WriteError($"Error: {ex.Message}");
                Environment.Exit(1);
            }
        }

        private static ConsoleOptions ParseArguments(string[] args)
        {
            var options = new ConsoleOptions();

            if (args.Length >= 3)
            {
                // Command line arguments provided
                options.InputFolder = args[0];
                options.OutputFolder = args[1];
                options.WatermarkPath = args[2];

                // Optional arguments
                if (args.Length > 3) options.WatermarkOptions.Position = WatermarkOptions.ParsePosition(args[3]);
                if (args.Length > 4) options.WatermarkOptions.Opacity = float.Parse(args[4]);
                if (args.Length > 5) options.WatermarkOptions.Scale = float.Parse(args[5]);
                if (args.Length > 6) options.WatermarkOptions.Tiled = bool.Parse(args[6]);
                if (args.Length > 7) options.WatermarkOptions.TileSpacing = int.Parse(args[7]);
            }
            else
            {
                // Use default settings
                options.InputFolder = DEFAULT_INPUT_FOLDER;
                options.OutputFolder = DEFAULT_OUTPUT_FOLDER;
                options.WatermarkPath = DEFAULT_WATERMARK_PATH;
                options.WatermarkOptions.Position = DEFAULT_POSITION;
                options.WatermarkOptions.Opacity = DEFAULT_OPACITY;
                options.WatermarkOptions.Scale = DEFAULT_SCALE;
                options.WatermarkOptions.Tiled = DEFAULT_TILED;
                options.WatermarkOptions.TileSpacing = DEFAULT_TILE_SPACING;

                System.Console.WriteLine("Using default settings. You can also run with command line arguments:");
                System.Console.WriteLine("Usage: dotnet run -- <input_folder> <output_folder> <watermark_image> [position] [opacity] [scale] [tiled] [tile_spacing]");
                System.Console.WriteLine("Example: dotnet run -- input_images output_images watermark.png center 0.3 0.1 false 100");
                System.Console.WriteLine();
                System.Console.WriteLine("Valid positions: top-left, top-right, bottom-left, bottom-right, center");
                System.Console.WriteLine();
            }

            return options;
        }

        private static async Task ProcessImages(ConsoleOptions options)
        {
            try
            {
                // Validate options
                options.WatermarkOptions.Validate();

                // Display settings
                DisplaySettings(options);

                // Process images
                var processor = new WatermarkProcessor();
                var result = await processor.ProcessFolderAsync(
                    options.InputFolder,
                    options.OutputFolder,
                    options.WatermarkPath,
                    options.WatermarkOptions
                );

                // Display results
                DisplayResults(result);
            }
            catch (ArgumentException ex)
            {
                WriteError($"Invalid arguments: {ex.Message}");
                DisplayUsage();
            }
            catch (Exception ex)
            {
                WriteError($"Unexpected error: {ex.Message}");
            }
        }

        private static void DisplaySettings(ConsoleOptions options)
        {
            System.Console.WriteLine($"Input folder: {options.InputFolder}");
            System.Console.WriteLine($"Output folder: {options.OutputFolder}");
            System.Console.WriteLine($"Watermark: {options.WatermarkPath}");
            System.Console.WriteLine($"Position: {options.WatermarkOptions.Position}");
            System.Console.WriteLine($"Opacity: {options.WatermarkOptions.Opacity:F2}");
            System.Console.WriteLine($"Scale: {options.WatermarkOptions.Scale:F2}");
            System.Console.WriteLine($"Tiled: {options.WatermarkOptions.Tiled}");
            if (options.WatermarkOptions.Tiled)
            {
                System.Console.WriteLine($"Tile spacing: {options.WatermarkOptions.TileSpacing}px");
            }
            System.Console.WriteLine(new string('-', 50));
        }

        private static void DisplayResults(BatchWatermarkResult result)
        {
            System.Console.WriteLine();

            // Print individual results
            result.PrintResults(WriteSuccess, WriteError);

            // Print summary
            System.Console.WriteLine(new string('-', 50));
            if (result.IsCompleteSuccess)
            {
                WriteSuccess($"✓ {result.GetSummary()}");
                WriteSuccess($"✓ Watermarked images saved to: {result.ProcessedFilePaths.FirstOrDefault()?.Replace(Path.GetFileName(result.ProcessedFilePaths.FirstOrDefault() ?? ""), "")}");
            }
            else if (result.HasErrors)
            {
                WriteError($"⚠ {result.GetSummary()}");
            }
            else
            {
                WriteError("✗ No files were processed successfully");
            }
        }

        private static void DisplayUsage()
        {
            System.Console.WriteLine();
            System.Console.WriteLine("Usage:");
            System.Console.WriteLine("  dotnet run -- <input_folder> <output_folder> <watermark_image> [options]");
            System.Console.WriteLine();
            System.Console.WriteLine("Options:");
            System.Console.WriteLine("  position     Position: top-left, top-right, bottom-left, bottom-right, center");
            System.Console.WriteLine("  opacity      Opacity: 0.0 (transparent) to 1.0 (opaque)");
            System.Console.WriteLine("  scale        Scale: 0.0 to 1.0 (fraction of image width)");
            System.Console.WriteLine("  tiled        Tiled: true or false");
            System.Console.WriteLine("  tile_spacing Spacing between tiles in pixels");
            System.Console.WriteLine();
            System.Console.WriteLine("Examples:");
            System.Console.WriteLine("  dotnet run -- input_images output_images logo.png");
            System.Console.WriteLine("  dotnet run -- input_images output_images logo.png center 0.3 0.15 false 0");
            System.Console.WriteLine("  dotnet run -- input_images output_images logo.png bottom-right 0.7 0.1 true 150");
        }

        private static void WriteSuccess(string message)
        {
            var originalColor = System.Console.ForegroundColor;
            System.Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine(message);
            System.Console.ForegroundColor = originalColor;
        }

        private static void WriteError(string message)
        {
            var originalColor = System.Console.ForegroundColor;
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine(message);
            System.Console.ForegroundColor = originalColor;
        }
    }

    internal class ConsoleOptions
    {
        public string InputFolder { get; set; } = "";
        public string OutputFolder { get; set; } = "";
        public string WatermarkPath { get; set; } = "";
        public WatermarkOptions WatermarkOptions { get; set; } = new();
    }
}