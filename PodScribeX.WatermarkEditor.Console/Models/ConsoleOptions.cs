using PodScribeX.WatermarkEngine;

namespace PodScribeX.WatermarkEditor.Console.Models
{
    public class ConsoleOptions
    {
        public string InputFolder { get; set; } = "";
        public string OutputFolder { get; set; } = "";
        public string WatermarkPath { get; set; } = "";
        public WatermarkOptions WatermarkOptions { get; set; } = new();
        
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(InputFolder))
                throw new ArgumentException("Input folder cannot be empty");
                
            if (string.IsNullOrWhiteSpace(OutputFolder))
                throw new ArgumentException("Output folder cannot be empty");
                
            if (string.IsNullOrWhiteSpace(WatermarkPath))
                throw new ArgumentException("Watermark path cannot be empty");
                
            WatermarkOptions.Validate();
        }
    }
}
