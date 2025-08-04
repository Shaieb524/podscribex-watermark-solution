using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using static System.Net.Mime.MediaTypeNames;
using Image = SixLabors.ImageSharp.Image;

namespace PodScribeX.WatermarkEngine
{
    public class WatermarkProcessor
    {
        private readonly string[] _supportedFormats = { ".jpg", ".jpeg", ".png", ".bmp", ".tiff", ".tif", ".webp" };

        public async Task<WatermarkResult> ApplyWatermarkAsync(string baseImagePath, string watermarkPath,
                                                             string outputPath, WatermarkOptions options)
        {
            try
            {
                options.Validate();

                using var baseImage = await Image.LoadAsync<Rgba32>(baseImagePath);
                using var watermarkImage = await Image.LoadAsync<Rgba32>(watermarkPath);

                ApplyWatermarkToImage(baseImage, watermarkImage, options);

                await SaveImageAsync(baseImage, outputPath, options.JpegQuality);

                return WatermarkResult.Success($"Successfully processed: {Path.GetFileName(baseImagePath)}");
            }
            catch (Exception ex)
            {
                return WatermarkResult.Error($"Error processing {baseImagePath}: {ex.Message}");
            }
        }

        public async Task<BatchWatermarkResult> ProcessFolderAsync(string inputFolder, string outputFolder,
                                                                 string watermarkPath, WatermarkOptions options)
        {
            var result = new BatchWatermarkResult();

            // Validate inputs
            if (!Directory.Exists(inputFolder))
            {
                result.AddError("Input folder not found", inputFolder);
                return result;
            }

            if (!File.Exists(watermarkPath))
            {
                result.AddError("Watermark file not found", watermarkPath);
                return result;
            }

            // Create output folder
            Directory.CreateDirectory(outputFolder);

            // Get image files
            var imageFiles = GetImageFiles(inputFolder);
            if (!imageFiles.Any())
            {
                result.AddError("No supported image files found", inputFolder);
                return result;
            }

            result.TotalFiles = imageFiles.Count();

            // Process each image
            foreach (var imageFile in imageFiles)
            {
                var outputFile = Path.Combine(outputFolder, Path.GetFileName(imageFile));
                var watermarkResult = await ApplyWatermarkAsync(imageFile, watermarkPath, outputFile, options);

                if (watermarkResult.IsSuccess)
                {
                    result.ProcessedFiles++;
                    result.AddSuccess(watermarkResult.Message, imageFile);
                }
                else
                {
                    result.AddError(watermarkResult.Message, imageFile);
                }
            }

            return result;
        }

        private void ApplyWatermarkToImage(Image<Rgba32> baseImage, Image<Rgba32> watermarkImage, WatermarkOptions options)
        {
            // Scale watermark based on base image size while keeping aspect ratio
            var (wmWidth, wmHeight) = CalculateWatermarkSize(baseImage, watermarkImage, options.Scale);
            watermarkImage.Mutate(x => x.Resize(wmWidth, wmHeight));

            // Adjust opacity
            if (options.Opacity < 1.0f)
            {
                watermarkImage.Mutate(x => x.Opacity(options.Opacity));
            }

            if (options.Tiled)
            {
                ApplyTiledWatermark(baseImage, watermarkImage, wmWidth, wmHeight, options.TileSpacing);
            }
            else
            {
                ApplySingleWatermark(baseImage, watermarkImage, options.Position, wmWidth, wmHeight, options.Margin);
            }
        }

        private (int width, int height) CalculateWatermarkSize(Image<Rgba32> baseImage, Image<Rgba32> watermarkImage, float scale)
        {
            int wmWidth = (int)(baseImage.Width * scale);
            int wmHeight = (int)(watermarkImage.Height * ((double)wmWidth / watermarkImage.Width));
            return (wmWidth, wmHeight);
        }

        private void ApplyTiledWatermark(Image<Rgba32> baseImage, Image<Rgba32> watermarkImage,
                                       int wmWidth, int wmHeight, int tileSpacing)
        {
            int baseWidth = baseImage.Width;
            int baseHeight = baseImage.Height;

            for (int y = 0; y < baseHeight; y += wmHeight + tileSpacing)
            {
                for (int x = 0; x < baseWidth; x += wmWidth + tileSpacing)
                {
                    if (x + wmWidth <= baseWidth && y + wmHeight <= baseHeight)
                    {
                        // Full watermark fits
                        baseImage.Mutate(ctx => ctx.DrawImage(watermarkImage, new Point(x, y), 1f));
                    }
                    else if (x < baseWidth && y < baseHeight)
                    {
                        // Handle partial watermarks at edges
                        int cropWidth = Math.Min(wmWidth, baseWidth - x);
                        int cropHeight = Math.Min(wmHeight, baseHeight - y);

                        using var croppedWatermark = watermarkImage.Clone();
                        croppedWatermark.Mutate(ctx => ctx.Crop(new Rectangle(0, 0, cropWidth, cropHeight)));
                        baseImage.Mutate(ctx => ctx.DrawImage(croppedWatermark, new Point(x, y), 1f));
                    }
                }
            }
        }

        private void ApplySingleWatermark(Image<Rgba32> baseImage, Image<Rgba32> watermarkImage,
                                        WatermarkPosition position, int wmWidth, int wmHeight, int margin)
        {
            var (x, y) = CalculatePosition(baseImage.Width, baseImage.Height, wmWidth, wmHeight, position, margin);
            baseImage.Mutate(ctx => ctx.DrawImage(watermarkImage, new Point(x, y), 1f));
        }

        private (int x, int y) CalculatePosition(int baseWidth, int baseHeight, int wmWidth, int wmHeight,
                                               WatermarkPosition position, int margin)
        {
            return position switch
            {
                WatermarkPosition.TopLeft => (margin, margin),
                WatermarkPosition.TopRight => (baseWidth - wmWidth - margin, margin),
                WatermarkPosition.BottomLeft => (margin, baseHeight - wmHeight - margin),
                WatermarkPosition.BottomRight => (baseWidth - wmWidth - margin, baseHeight - wmHeight - margin),
                WatermarkPosition.Center => ((baseWidth - wmWidth) / 2, (baseHeight - wmHeight) / 2),
                _ => (baseWidth - wmWidth - margin, baseHeight - wmHeight - margin) // default to bottom-right
            };
        }

        private async Task SaveImageAsync(Image<Rgba32> image, string outputPath, int jpegQuality)
        {
            if (outputPath.ToLower().EndsWith(".jpg") || outputPath.ToLower().EndsWith(".jpeg"))
            {
                await image.SaveAsJpegAsync(outputPath, new JpegEncoder { Quality = jpegQuality });
            }
            else
            {
                await image.SaveAsPngAsync(outputPath);
            }
        }

        private IEnumerable<string> GetImageFiles(string folderPath)
        {
            return Directory.GetFiles(folderPath)
                           .Where(file => _supportedFormats.Contains(Path.GetExtension(file).ToLower()));
        }

        public string[] GetSupportedFormats() => _supportedFormats;
    }
}