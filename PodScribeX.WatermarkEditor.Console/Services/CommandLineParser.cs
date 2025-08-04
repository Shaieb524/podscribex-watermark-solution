using PodScribeX.WatermarkEngine;
using PodScribeX.WatermarkEditor.Console.Configuration;
using PodScribeX.WatermarkEditor.Console.Models;
using PodScribeX.WatermarkEditor.Console.UI;

namespace PodScribeX.WatermarkEditor.Console.Services
{
    public class CommandLineParser
    {
        private readonly ConsoleDisplay _display;
        
        public CommandLineParser(ConsoleDisplay display)
        {
            _display = display;
        }
        
        public ConsoleOptions Parse(string[] args)
        {
            var options = new ConsoleOptions();

            if (args.Length >= 3)
            {
                ParseCommandLineArguments(args, options);
            }
            else
            {
                SetDefaultSettings(options);
                DisplayDefaultSettingsMessage();
            }

            return options;
        }
        
        private void ParseCommandLineArguments(string[] args, ConsoleOptions options)
        {
            try
            {
                options.InputFolder = args[0];
                options.OutputFolder = args[1];
                options.WatermarkPath = args[2];

                // Optional arguments
                if (args.Length > 3) 
                    options.WatermarkOptions.Position = WatermarkOptions.ParsePosition(args[3]);
                if (args.Length > 4) 
                    options.WatermarkOptions.Opacity = ParseFloat(args[4], "opacity");
                if (args.Length > 5) 
                    options.WatermarkOptions.Scale = ParseFloat(args[5], "scale");
                if (args.Length > 6) 
                    options.WatermarkOptions.Tiled = ParseBool(args[6], "tiled");
                if (args.Length > 7) 
                    options.WatermarkOptions.TileSpacing = ParseInt(args[7], "tile spacing");
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error parsing command line arguments: {ex.Message}", ex);
            }
        }
        
        private void SetDefaultSettings(ConsoleOptions options)
        {
            options.InputFolder = AppSettings.DEFAULT_INPUT_FOLDER;
            options.OutputFolder = AppSettings.DEFAULT_OUTPUT_FOLDER;
            options.WatermarkPath = AppSettings.DEFAULT_WATERMARK_PATH;
            options.WatermarkOptions.Position = AppSettings.DEFAULT_POSITION;
            options.WatermarkOptions.Opacity = AppSettings.DEFAULT_OPACITY;
            options.WatermarkOptions.Scale = AppSettings.DEFAULT_SCALE;
            options.WatermarkOptions.Tiled = AppSettings.DEFAULT_TILED;
            options.WatermarkOptions.TileSpacing = AppSettings.DEFAULT_TILE_SPACING;
        }
        
        private void DisplayDefaultSettingsMessage()
        {
            _display.WriteLine("Using default settings. You can also run with command line arguments:");
            _display.WriteLine("Usage: dotnet run -- <input_folder> <output_folder> <watermark_image> [position] [opacity] [scale] [tiled] [tile_spacing]");
            _display.WriteLine("Example: dotnet run -- input_images output_images watermark.png center 0.3 0.1 false 100");
            _display.WriteLine();
            _display.WriteLine("Valid positions: top-left, top-right, bottom-left, bottom-right, center");
            _display.WriteLine();
        }
        
        private float ParseFloat(string value, string parameterName)
        {
            if (!float.TryParse(value, out float result))
                throw new ArgumentException($"Invalid {parameterName} value: {value}");
            return result;
        }
        
        private bool ParseBool(string value, string parameterName)
        {
            if (!bool.TryParse(value, out bool result))
                throw new ArgumentException($"Invalid {parameterName} value: {value}");
            return result;
        }
        
        private int ParseInt(string value, string parameterName)
        {
            if (!int.TryParse(value, out int result))
                throw new ArgumentException($"Invalid {parameterName} value: {value}");
            return result;
        }
    }
}
