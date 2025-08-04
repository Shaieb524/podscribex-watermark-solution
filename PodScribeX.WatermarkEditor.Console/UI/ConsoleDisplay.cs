using PodScribeX.WatermarkEngine;
using PodScribeX.WatermarkEditor.Console.Configuration;
using PodScribeX.WatermarkEditor.Console.Models;

namespace PodScribeX.WatermarkEditor.Console.UI
{
    public class ConsoleDisplay
    {
        public void WriteLine(string message = "")
        {
            System.Console.WriteLine(message);
        }
        
        public void WriteApplicationHeader()
        {
            WriteLine($"{AppSettings.APPLICATION_NAME} {AppSettings.APPLICATION_VERSION}");
            WriteLine(new string('=', AppSettings.APPLICATION_NAME.Length + AppSettings.APPLICATION_VERSION.Length + 1));
            WriteLine();
        }
        
        public void DisplaySettings(ConsoleOptions options)
        {
            WriteLine($"Input folder: {options.InputFolder}");
            WriteLine($"Output folder: {options.OutputFolder}");
            WriteLine($"Watermark: {options.WatermarkPath}");
            WriteLine($"Position: {options.WatermarkOptions.Position}");
            WriteLine($"Opacity: {options.WatermarkOptions.Opacity:F2}");
            WriteLine($"Scale: {options.WatermarkOptions.Scale:F2}");
            WriteLine($"Tiled: {options.WatermarkOptions.Tiled}");
            
            if (options.WatermarkOptions.Tiled)
            {
                WriteLine($"Tile spacing: {options.WatermarkOptions.TileSpacing}px");
            }
            
            WriteLine(new string('-', AppSettings.SEPARATOR_LENGTH));
        }

        public void DisplayResults(BatchWatermarkResult result)
        {
            WriteLine();

            // Print individual results
            result.PrintResults(WriteSuccess, WriteError);

            // Print summary
            WriteLine(new string('-', AppSettings.SEPARATOR_LENGTH));
            
            if (result.IsCompleteSuccess)
            {
                WriteSuccess($"✓ {result.GetSummary()}");
                WriteSuccess($"✓ Watermarked images saved to: {GetOutputDirectory(result)}");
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

        public void DisplayUsage()
        {
            WriteLine();
            WriteLine("Usage:");
            WriteLine("  dotnet run -- <input_folder> <output_folder> <watermark_image> [options]");
            WriteLine();
            WriteLine("Options:");
            WriteLine("  position     Position: top-left, top-right, bottom-left, bottom-right, center");
            WriteLine("  opacity      Opacity: 0.0 (transparent) to 1.0 (opaque)");
            WriteLine("  scale        Scale: 0.0 to 1.0 (fraction of image width)");
            WriteLine("  tiled        Tiled: true or false");
            WriteLine("  tile_spacing Spacing between tiles in pixels");
            WriteLine();
            WriteLine("Examples:");
            WriteLine("  dotnet run -- input_images output_images logo.png");
            WriteLine("  dotnet run -- input_images output_images logo.png center 0.3 0.15 false 0");
            WriteLine("  dotnet run -- input_images output_images logo.png bottom-right 0.7 0.1 true 150");
        }

        public void WriteSuccess(string message)
        {
            var originalColor = System.Console.ForegroundColor;
            System.Console.ForegroundColor = ConsoleColor.Green;
            WriteLine(message);
            System.Console.ForegroundColor = originalColor;
        }

        public void WriteError(string message)
        {
            var originalColor = System.Console.ForegroundColor;
            System.Console.ForegroundColor = ConsoleColor.Red;
            WriteLine(message);
            System.Console.ForegroundColor = originalColor;
        }
        
        private string GetOutputDirectory(BatchWatermarkResult result)
        {
            var firstPath = result.ProcessedFilePaths.FirstOrDefault();
            if (firstPath == null) return "";
            
            return firstPath.Replace(Path.GetFileName(firstPath), "");
        }
    }
}
