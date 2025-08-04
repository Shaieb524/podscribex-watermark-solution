namespace PodScribeX.WatermarkEditor.Windows.Services
{
    public class FileDialogService
    {
        public string? SelectInputFolder()
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select input folder containing images to watermark",
                UseDescriptionForTitle = true
            };
            
            return dialog.ShowDialog() == DialogResult.OK ? dialog.SelectedPath : null;
        }
        
        public string? SelectOutputFolder()
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select output folder for watermarked images",
                UseDescriptionForTitle = true
            };
            
            return dialog.ShowDialog() == DialogResult.OK ? dialog.SelectedPath : null;
        }
        
        public string? SelectWatermarkFile()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select watermark image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.tif;*.webp|All Files|*.*",
                FilterIndex = 1
            };
            
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }
    }
}
