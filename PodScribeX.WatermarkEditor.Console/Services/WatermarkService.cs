using PodScribeX.WatermarkEngine;
using PodScribeX.WatermarkEditor.Console.Models;
using PodScribeX.WatermarkEditor.Console.UI;

namespace PodScribeX.WatermarkEditor.Console.Services
{
    public class WatermarkService
    {
        private readonly ConsoleDisplay _display;
        private readonly WatermarkProcessor _processor;
        
        public WatermarkService(ConsoleDisplay display)
        {
            _display = display;
            _processor = new WatermarkProcessor();
        }
        
        public async Task ProcessImagesAsync(ConsoleOptions options)
        {
            try
            {
                // Validate options
                options.Validate();

                // Display settings
                _display.DisplaySettings(options);

                // Process images
                var result = await _processor.ProcessFolderAsync(
                    options.InputFolder,
                    options.OutputFolder,
                    options.WatermarkPath,
                    options.WatermarkOptions
                );

                // Display results
                _display.DisplayResults(result);
            }
            catch (ArgumentException ex)
            {
                _display.WriteError($"Invalid arguments: {ex.Message}");
                _display.DisplayUsage();
                throw;
            }
            catch (Exception ex)
            {
                _display.WriteError($"Unexpected error: {ex.Message}");
                throw;
            }
        }
    }
}
