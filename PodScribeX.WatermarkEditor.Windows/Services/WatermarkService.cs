using PodScribeX.WatermarkEngine;
using PodScribeX.WatermarkEditor.Windows.Models;

namespace PodScribeX.WatermarkEditor.Windows.Services
{
    public class WatermarkService
    {
        private readonly WatermarkProcessor _processor;
        
        public WatermarkService()
        {
            _processor = new WatermarkProcessor();
        }
        
        public async Task<BatchWatermarkResult> ProcessImagesAsync(WindowsOptions options, IProgress<string>? progress = null, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate options
                options.Validate();

                progress?.Report("Starting watermark process...");

                // Process images
                var result = await _processor.ProcessFolderAsync(
                    options.InputFolder,
                    options.OutputFolder,
                    options.WatermarkPath,
                    options.WatermarkOptions
                );

                progress?.Report("Processing completed!");
                return result;
            }
            catch (Exception ex)
            {
                progress?.Report($"Error: {ex.Message}");
                throw;
            }
        }
    }
}
