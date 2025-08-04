# PodScribeX Watermark Editor - Console

A simple command-line tool to add watermarks to images in batch.

## Quick Start

### 1. Setup Test Folders
```bash
# Create test directories (if they don't exist)
mkdir input_images output_images watermark_images

# Add your images to input_images/
# Add your watermark image to watermark_images/
```

### 2. Run with Default Settings
```bash
# Uses default folders and settings
dotnet run --project PodScribeX.WatermarkEditor.Console
```

### 3. Run with Custom Settings
```bash
# Basic usage
dotnet run --project PodScribeX.WatermarkEditor.Console -- <input_folder> <output_folder> <watermark_file>

# Full usage with all options
dotnet run --project PodScribeX.WatermarkEditor.Console -- <input_folder> <output_folder> <watermark_file> <position> <opacity> <scale> <tiled> <tile_spacing>
```

## Examples

### Single Watermark Examples
```bash
# Center watermark with 30% opacity
dotnet run --project PodScribeX.WatermarkEditor.Console -- input_images output_images watermark_images/logo.png center 0.3 0.15 false 0

# Bottom-right corner (default position)
dotnet run --project PodScribeX.WatermarkEditor.Console -- input_images output_images watermark_images/logo.png bottom-right 0.7 0.1 false 0

# Top-left corner, small and transparent
dotnet run --project PodScribeX.WatermarkEditor.Console -- input_images output_images watermark_images/logo.png top-left 0.4 0.08 false 0
```

### Tiled Watermark Examples
```bash
# Tiled pattern across entire image
dotnet run --project PodScribeX.WatermarkEditor.Console -- input_images output_images watermark_images/logo.png center 0.2 0.1 true 200

# Dense tiled pattern
dotnet run --project PodScribeX.WatermarkEditor.Console -- input_images output_images watermark_images/logo.png center 0.15 0.08 true 100
```

## Parameters

| Parameter | Description | Valid Values | Default |
|-----------|-------------|--------------|---------|
| `input_folder` | Folder containing images to watermark | Any valid folder path | `input_images` |
| `output_folder` | Folder to save watermarked images | Any valid folder path | `output_images` |
| `watermark_file` | Path to watermark image | Any image file (.png, .jpg, etc.) | `watermark_images/watermark.png` |
| `position` | Where to place watermark | `top-left`, `top-right`, `bottom-left`, `bottom-right`, `center` | `bottom-right` |
| `opacity` | Watermark transparency | `0.0` (invisible) to `1.0` (opaque) | `0.5` |
| `scale` | Watermark size | `0.0` to `1.0` (fraction of image width) | `0.1` |
| `tiled` | Repeat watermark across image | `true` or `false` | `true` |
| `tile_spacing` | Pixels between tiled watermarks | Any positive number | `200` |

## Supported Image Formats

**Input/Output:** JPG, PNG, BMP, TIFF, WebP

## Folder Structure

```
your-project/
├── input_images/           # Put your images here
│   ├── photo1.jpg
│   ├── photo2.png
│   └── photo3.jpg
├── watermark_images/       # Put your watermark here
│   └── logo.png
└── output_images/          # Watermarked images appear here
    ├── photo1.jpg
    ├── photo2.png
    └── photo3.jpg
```

## Tips

- **For logos/branding:** Use `bottom-right` position with `0.7` opacity
- **For copyright protection:** Use `tiled` mode with `0.2` opacity  
- **For subtle branding:** Use `center` position with `0.3` opacity
- **PNG watermarks** work best (support transparency)
- **Keep scale small** (0.05-0.15) to avoid overwhelming the image

## Build and Publish

```bash
# Build the project
dotnet build

# Create standalone executable (Windows)
dotnet publish PodScribeX.WatermarkEditor.Console -c Release -r win-x64 --self-contained

# Create standalone executable (Linux)
dotnet publish PodScribeX.WatermarkEditor.Console -c Release -r linux-x64 --self-contained

# Create standalone executable (macOS)
dotnet publish PodScribeX.WatermarkEditor.Console -c Release -r osx-x64 --self-contained
```

## Troubleshooting

**"Input folder not found"**
- Make sure `input_images/` folder exists
- Check that you're running from the correct directory

**"Watermark file not found"**
- Make sure your watermark image exists in `watermark_images/`
- Check the file path and name

**"No supported image files found"**
- Make sure your images are in supported formats (JPG, PNG, BMP, TIFF, WebP)
- Check that files are actually in the input folder

**ArgumentException errors**
- Check that opacity is between 0.0-1.0
- Check that scale is between 0.0-1.0
- Verify position is one of the valid values