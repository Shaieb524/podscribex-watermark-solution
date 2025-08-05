# PodScribeX Watermark Editor - Windows Forms

A simple Windows desktop application for adding watermarks to images.

## What It Does

This application allows you to:
- Select a folder of images to watermark
- Choose where to save the watermarked images
- Pick a watermark image (like a logo or text)
- Customize watermark settings (opacity, size, position)
- Process multiple images at once

## How to Use

1. **Run the Application**
   - Open `PodScribeX.WatermarkEditor.Windows.exe`

2. **Select Your Images**
   - Click "Browse..." next to "Input Folder"
   - Choose any image from the folder you want to process
   - The app will use that folder as the source

3. **Choose Output Location**
   - Click "Browse..." next to "Output Folder"
   - Select where you want the watermarked images saved

4. **Pick Your Watermark**
   - Click "Browse..." next to "Watermark"
   - Select your watermark image (PNG recommended)

5. **Adjust Settings**
   - **Position**: Where to place the watermark (corners, center)
   - **Opacity**: How transparent the watermark is (0-100%)
   - **Scale**: How big the watermark is (0-100%)
   - **Tiled**: Check to repeat the watermark across the image

6. **Process Images**
   - Click "Process Images" to start
   - Wait for completion message

## Supported Image Formats

- **Input**: JPG, PNG, BMP, TIFF, WEBP
- **Output**: Same format as input
- **Watermark**: PNG (recommended for transparency)

## Example Workflow

1. Put your photos in the `input_images` folder
2. Put your watermark in the `watermark_images` folder
3. Run the app and select these folders
4. Adjust settings as needed
5. Click "Process Images"
6. Find your watermarked images in the `output_images` folder

## Requirements

- Windows 10 or later
- .NET 9.0 Runtime

## Building from Source

```bash
dotnet build PodScribeX.WatermarkEditor.Windows.csproj
dotnet run
```
