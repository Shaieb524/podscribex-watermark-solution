# PodScribeX Watermark Solution

A complete C#/.NET solution for adding watermarks to images with both command-line and desktop interfaces.
check the blog here: https://wellrounded.engineer/building-a-professional-image-watermarking-solution-with-c-and-net/
## Overview

This solution provides two ways to watermark your images:
- **Console Application** - Perfect for automation and batch processing
- **Windows Forms Desktop App** - User-friendly GUI for interactive use

Both applications share the same powerful watermarking engine built with `SixLabors.ImageSharp`.

## Features

- ✅ **Batch Processing** - Watermark multiple images at once
- ✅ **Multiple Formats** - Supports JPG, PNG, BMP, TIFF, WEBP
- ✅ **Flexible Positioning** - Corner placement, center, or tiled across image
- ✅ **Customizable Opacity** - Control watermark transparency (0-100%)
- ✅ **Scalable Size** - Adjust watermark size relative to image
- ✅ **Progress Tracking** - Real-time feedback during processing
- ✅ **Error Handling** - Clear error messages and partial success reporting

## Quick Start

### Desktop Application
1. Run `PodScribeX.WatermarkEditor.Windows.exe`
2. Browse for your input images folder
3. Select output destination
4. Choose your watermark image
5. Adjust settings and click "Process Images"

### Command Line
```bash
dotnet run --project PodScribeX.WatermarkEditor.Console -- \
  --input "C:\Photos" \
  --output "C:\Watermarked" \
  --watermark "logo.png" \
  --opacity 0.7 \
  --scale 0.2 \
  --position BottomRight
```

## Project Structure

```
├── PodScribeX.WatermarkEngine/          # Core watermarking logic
├── PodScribeX.WatermarkEditor.Console/  # Command-line interface  
├── PodScribeX.WatermarkEditor.Windows/  # Windows Forms desktop app
├── input_images/                        # Sample input images
├── output_images/                       # Processed images output
└── watermark_images/                    # Sample watermark files
```

## Architecture

The solution follows clean architecture principles:

- **Core Engine** (`PodScribeX.WatermarkEngine`) - Pure image processing logic
- **Console App** - Command-line interface with argument parsing
- **Windows App** - Desktop GUI with file dialogs and progress reporting

This modular design makes it easy to add new interfaces (web, API, etc.) while reusing the core functionality.

## Requirements

- .NET 9.0 or later
- Windows 10+ (for desktop app)
- Supported on any platform that runs .NET (for console app)

## Building

```bash
# Build everything
dotnet build

# Run console app
dotnet run --project PodScribeX.WatermarkEditor.Console

# Run Windows app  
dotnet run --project PodScribeX.WatermarkEditor.Windows
```

## Usage Examples

### Console Application
```bash
# Basic watermarking
dotnet run -- -i "./photos" -o "./watermarked" -w "logo.png"

# With custom settings
dotnet run -- -i "./photos" -o "./watermarked" -w "logo.png" --opacity 0.5 --scale 0.3 --position TopLeft

# Tiled watermark
dotnet run -- -i "./photos" -o "./watermarked" -w "logo.png" --tiled
```

### Desktop Application
1. **Input**: Click "Browse..." to select any image from your source folder
2. **Output**: Choose where to save watermarked images  
3. **Watermark**: Select your logo/watermark image
4. **Settings**: Adjust opacity, size, position, and tiling options
5. **Process**: Click "Process Images" and wait for completion

## Sample Files

The repository includes sample files to test with:
- `input_images/resource-group.png` - Test image
- `watermark_images/watermark.png` - Sample watermark
- Check `output_images/` for results

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

MIT License - feel free to use this code in your own projects.
