using PodScribeX.WatermarkEditor.Windows.Configuration;
using PodScribeX.WatermarkEditor.Windows.Models;
using PodScribeX.WatermarkEditor.Windows.Services;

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
    }
    
    private void InitializeForm()
    {
        Text = $"{AppSettings.APPLICATION_NAME} {AppSettings.APPLICATION_VERSION}";
        Size = new Size(AppSettings.DEFAULT_FORM_WIDTH, AppSettings.DEFAULT_FORM_HEIGHT);
        StartPosition = FormStartPosition.CenterScreen;
    }
}
