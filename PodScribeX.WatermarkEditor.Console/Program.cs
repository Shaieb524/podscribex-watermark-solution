using PodScribeX.WatermarkEditor.Console.Services;
using PodScribeX.WatermarkEditor.Console.UI;

namespace PodScribeX.WatermarkEditor.Console
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var display = new ConsoleDisplay();
            var parser = new CommandLineParser(display);
            var watermarkService = new WatermarkService(display);

            display.WriteApplicationHeader();

            try
            {
                var options = parser.Parse(args);
                await watermarkService.ProcessImagesAsync(options);
            }
            catch (Exception ex)
            {
                display.WriteError($"Error: {ex.Message}");
                Environment.Exit(1);
            }
        }
    }
}