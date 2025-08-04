namespace PodScribeX.WatermarkEditor.Windows.Services
{
    public class FileDialogService
    {
        public string? SelectInputFolder()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select any image file from the input folder",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.tif;*.webp|All Files|*.*",
                FilterIndex = 1,
                CheckFileExists = true,
                CheckPathExists = true
            };
            
            // Try to set initial directory to the project folder
            var projectPath = GetProjectDirectory();
            if (!string.IsNullOrEmpty(projectPath))
            {
                dialog.InitialDirectory = projectPath;
            }
            
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                // Return the directory of the selected file, not the file itself
                return Path.GetDirectoryName(dialog.FileName);
            }
            
            return null;
        }
        
        public string? SelectOutputFolder()
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select output folder for watermarked images",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true
            };
            
            // Try to set initial directory to the project folder
            var projectPath = GetProjectDirectory();
            if (!string.IsNullOrEmpty(projectPath))
            {
                dialog.InitialDirectory = projectPath;
            }
            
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
            
            // Try to set initial directory to the project folder
            var projectPath = GetProjectDirectory();
            if (!string.IsNullOrEmpty(projectPath))
            {
                dialog.InitialDirectory = projectPath;
            }
            
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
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
    }
}
