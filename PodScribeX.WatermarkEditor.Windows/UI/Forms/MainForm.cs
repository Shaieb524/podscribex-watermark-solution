using PodScribeX.WatermarkEditor.Windows.Configuration;
using PodScribeX.WatermarkEditor.Windows.Models;
using PodScribeX.WatermarkEditor.Windows.Services;
using PodScribeX.WatermarkEngine;

namespace PodScribeX.WatermarkEditor.Windows.UI.Forms;

public partial class MainForm : Form
{
    private readonly FileDialogService _fileDialogService;
    private readonly WatermarkService _watermarkService;
    private readonly WindowsOptions _options;

    public MainForm()
    {
        InitializeComponent();
        
        _fileDialogService = new FileDialogService();
        _watermarkService = new WatermarkService();
        _options = new WindowsOptions();
        
        InitializeForm();
        InitializeEvents();
        InitializeControls();
    }
    
    private void InitializeForm()
    {
        Text = $"{AppSettings.APPLICATION_NAME} {AppSettings.APPLICATION_VERSION}";
        Size = new Size(AppSettings.DEFAULT_FORM_WIDTH, AppSettings.DEFAULT_FORM_HEIGHT);
        StartPosition = FormStartPosition.CenterScreen;
    }
    
    private void InitializeEvents()
    {
        // Button events
        buttonBrowseInput.Click += ButtonBrowseInput_Click;
        buttonBrowseOutput.Click += ButtonBrowseOutput_Click;
        buttonBrowseWatermark.Click += ButtonBrowseWatermark_Click;
        buttonProcess.Click += ButtonProcess_Click;
        
        // TrackBar events
        trackBarOpacity.ValueChanged += TrackBarOpacity_ValueChanged;
        trackBarScale.ValueChanged += TrackBarScale_ValueChanged;
    }
    
    private void InitializeControls()
    {
        // Initialize ComboBox with watermark positions
        comboBoxPosition.Items.AddRange(new object[]
        {
            WatermarkPosition.TopLeft,
            WatermarkPosition.TopRight,
            WatermarkPosition.BottomLeft,
            WatermarkPosition.BottomRight,
            WatermarkPosition.Center
        });
        comboBoxPosition.SelectedItem = AppSettings.DEFAULT_POSITION;
        
        // Set default values
        trackBarOpacity.Value = (int)(AppSettings.DEFAULT_OPACITY * 100);
        trackBarScale.Value = (int)(AppSettings.DEFAULT_SCALE * 100);
        checkBoxTiled.Checked = AppSettings.DEFAULT_TILED;
        
        // Update labels
        UpdateOpacityLabel();
        UpdateScaleLabel();
        
        // Set initial status with helpful navigation info
        var projectDir = GetProjectDirectory();
        labelStatus.Text = $"Ready - Project directory: {projectDir ?? "Unknown"}\nSelect input folder, output folder, and watermark image to begin";
        
        // Disable process button initially
        buttonProcess.Enabled = false;
    }
    
    private string? GetProjectDirectory()
    {
        try
        {
            // Start from the executable location
            var exePath = Application.ExecutablePath;
            var currentDir = Path.GetDirectoryName(exePath);
            
            // Look for solution file going up the directory tree
            while (currentDir != null)
            {
                if (Directory.GetFiles(currentDir, "*.sln").Any())
                {
                    return currentDir;
                }
                currentDir = Directory.GetParent(currentDir)?.FullName;
            }
            
            // Fallback to executable directory
            return Path.GetDirectoryName(exePath);
        }
        catch
        {
            // Fallback to current directory
            return Environment.CurrentDirectory;
        }
    }
    
    private void ButtonBrowseInput_Click(object? sender, EventArgs e)
    {
        var folder = _fileDialogService.SelectInputFolder();
        if (!string.IsNullOrEmpty(folder))
        {
            textBoxInputFolder.Text = folder;
            _options.InputFolder = folder;
            labelStatus.Text = $"Input folder selected: {Path.GetFileName(folder)}";
            CheckCanProcess();
        }
    }
    
    private void ButtonBrowseOutput_Click(object? sender, EventArgs e)
    {
        var folder = _fileDialogService.SelectOutputFolder();
        if (!string.IsNullOrEmpty(folder))
        {
            textBoxOutputFolder.Text = folder;
            _options.OutputFolder = folder;
            labelStatus.Text = $"Output folder selected: {Path.GetFileName(folder)}";
            CheckCanProcess();
        }
    }
    
    private void ButtonBrowseWatermark_Click(object? sender, EventArgs e)
    {
        var file = _fileDialogService.SelectWatermarkFile();
        if (!string.IsNullOrEmpty(file))
        {
            textBoxWatermarkPath.Text = file;
            _options.WatermarkPath = file;
            labelStatus.Text = $"Watermark selected: {Path.GetFileName(file)}";
            CheckCanProcess();
        }
    }
    
    private async void ButtonProcess_Click(object? sender, EventArgs e)
    {
        try
        {
            // Update options from UI
            UpdateOptionsFromUI();
            
            // Disable UI during processing
            SetUIEnabled(false);
            
            // Setup progress reporting
            var progress = new Progress<string>(message =>
            {
                labelStatus.Text = message;
                Application.DoEvents(); // Update UI immediately
            });
            
            // Process images
            labelStatus.Text = "Processing images...";
            progressBar.Style = ProgressBarStyle.Marquee;
            
            var result = await _watermarkService.ProcessImagesAsync(_options, progress);
            
            // Show results
            progressBar.Style = ProgressBarStyle.Continuous;
            
            if (result.IsCompleteSuccess)
            {
                labelStatus.Text = $"✓ Success! Processed {result.ProcessedFilePaths.Count} images";
                MessageBox.Show($"Successfully processed {result.ProcessedFilePaths.Count} images!\n\nOutput folder: {_options.OutputFolder}", 
                    "Processing Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (result.HasErrors)
            {
                labelStatus.Text = $"⚠ Completed with {result.ErrorMessages.Count} errors";
                var errorMessage = $"Processed {result.ProcessedFilePaths.Count} images with {result.ErrorMessages.Count} errors.\n\n" +
                                 $"First few errors:\n{string.Join("\n", result.ErrorMessages.Take(3))}";
                MessageBox.Show(errorMessage, "Processing Completed with Errors", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                labelStatus.Text = "✗ No images were processed";
                MessageBox.Show("No images were processed successfully.", "Processing Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            labelStatus.Text = $"Error: {ex.Message}";
            MessageBox.Show($"An error occurred during processing:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            // Re-enable UI
            SetUIEnabled(true);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Value = 0;
        }
    }
    
    private void TrackBarOpacity_ValueChanged(object? sender, EventArgs e)
    {
        UpdateOpacityLabel();
    }
    
    private void TrackBarScale_ValueChanged(object? sender, EventArgs e)
    {
        UpdateScaleLabel();
    }
    
    private void UpdateOpacityLabel()
    {
        labelOpacityValue.Text = $"{trackBarOpacity.Value}%";
    }
    
    private void UpdateScaleLabel()
    {
        labelScaleValue.Text = $"{trackBarScale.Value}%";
    }
    
    private void UpdateOptionsFromUI()
    {
        _options.WatermarkOptions.Position = (WatermarkPosition)(comboBoxPosition.SelectedItem ?? WatermarkPosition.BottomRight);
        _options.WatermarkOptions.Opacity = trackBarOpacity.Value / 100.0f;
        _options.WatermarkOptions.Scale = trackBarScale.Value / 100.0f;
        _options.WatermarkOptions.Tiled = checkBoxTiled.Checked;
        _options.WatermarkOptions.TileSpacing = AppSettings.DEFAULT_TILE_SPACING;
    }
    
    private void CheckCanProcess()
    {
        var canProcess = !string.IsNullOrEmpty(_options.InputFolder) &&
                        !string.IsNullOrEmpty(_options.OutputFolder) &&
                        !string.IsNullOrEmpty(_options.WatermarkPath);
        
        buttonProcess.Enabled = canProcess;
        
        if (canProcess)
        {
            labelStatus.Text = "Ready to process images - Click 'Process Images' to begin";
        }
    }
    
    private void SetUIEnabled(bool enabled)
    {
        buttonBrowseInput.Enabled = enabled;
        buttonBrowseOutput.Enabled = enabled;
        buttonBrowseWatermark.Enabled = enabled;
        buttonProcess.Enabled = enabled && !string.IsNullOrEmpty(_options.InputFolder) && 
                                          !string.IsNullOrEmpty(_options.OutputFolder) && 
                                          !string.IsNullOrEmpty(_options.WatermarkPath);
        comboBoxPosition.Enabled = enabled;
        trackBarOpacity.Enabled = enabled;
        trackBarScale.Enabled = enabled;
        checkBoxTiled.Enabled = enabled;
    }
}
