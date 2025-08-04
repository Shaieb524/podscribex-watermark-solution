namespace PodScribeX.WatermarkEditor.Windows.UI.Forms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.groupBoxInput = new GroupBox();
        this.buttonBrowseInput = new Button();
        this.textBoxInputFolder = new TextBox();
        this.labelInputFolder = new Label();
        
        this.groupBoxOutput = new GroupBox();
        this.buttonBrowseOutput = new Button();
        this.textBoxOutputFolder = new TextBox();
        this.labelOutputFolder = new Label();
        
        this.groupBoxWatermark = new GroupBox();
        this.buttonBrowseWatermark = new Button();
        this.textBoxWatermarkPath = new TextBox();
        this.labelWatermarkPath = new Label();
        
        this.groupBoxSettings = new GroupBox();
        this.labelPosition = new Label();
        this.comboBoxPosition = new ComboBox();
        this.labelOpacity = new Label();
        this.trackBarOpacity = new TrackBar();
        this.labelOpacityValue = new Label();
        this.labelScale = new Label();
        this.trackBarScale = new TrackBar();
        this.labelScaleValue = new Label();
        this.checkBoxTiled = new CheckBox();
        
        this.buttonProcess = new Button();
        this.progressBar = new ProgressBar();
        this.labelStatus = new Label();
        
        this.SuspendLayout();
        
        // groupBoxInput
        this.groupBoxInput.Controls.Add(this.buttonBrowseInput);
        this.groupBoxInput.Controls.Add(this.textBoxInputFolder);
        this.groupBoxInput.Controls.Add(this.labelInputFolder);
        this.groupBoxInput.Location = new Point(12, 12);
        this.groupBoxInput.Size = new Size(860, 60);
        this.groupBoxInput.Text = "Input Folder";
        
        // labelInputFolder
        this.labelInputFolder.Location = new Point(10, 25);
        this.labelInputFolder.Size = new Size(80, 23);
        this.labelInputFolder.Text = "Input Folder:";
        
        // textBoxInputFolder
        this.textBoxInputFolder.Location = new Point(100, 22);
        this.textBoxInputFolder.Size = new Size(650, 23);
        this.textBoxInputFolder.ReadOnly = true;
        
        // buttonBrowseInput
        this.buttonBrowseInput.Location = new Point(760, 21);
        this.buttonBrowseInput.Size = new Size(75, 25);
        this.buttonBrowseInput.Text = "Browse...";
        this.buttonBrowseInput.UseVisualStyleBackColor = true;
        
        // groupBoxOutput
        this.groupBoxOutput.Controls.Add(this.buttonBrowseOutput);
        this.groupBoxOutput.Controls.Add(this.textBoxOutputFolder);
        this.groupBoxOutput.Controls.Add(this.labelOutputFolder);
        this.groupBoxOutput.Location = new Point(12, 78);
        this.groupBoxOutput.Size = new Size(860, 60);
        this.groupBoxOutput.Text = "Output Folder";
        
        // labelOutputFolder
        this.labelOutputFolder.Location = new Point(10, 25);
        this.labelOutputFolder.Size = new Size(80, 23);
        this.labelOutputFolder.Text = "Output Folder:";
        
        // textBoxOutputFolder
        this.textBoxOutputFolder.Location = new Point(100, 22);
        this.textBoxOutputFolder.Size = new Size(650, 23);
        this.textBoxOutputFolder.ReadOnly = true;
        
        // buttonBrowseOutput
        this.buttonBrowseOutput.Location = new Point(760, 21);
        this.buttonBrowseOutput.Size = new Size(75, 25);
        this.buttonBrowseOutput.Text = "Browse...";
        this.buttonBrowseOutput.UseVisualStyleBackColor = true;
        
        // groupBoxWatermark
        this.groupBoxWatermark.Controls.Add(this.buttonBrowseWatermark);
        this.groupBoxWatermark.Controls.Add(this.textBoxWatermarkPath);
        this.groupBoxWatermark.Controls.Add(this.labelWatermarkPath);
        this.groupBoxWatermark.Location = new Point(12, 144);
        this.groupBoxWatermark.Size = new Size(860, 60);
        this.groupBoxWatermark.Text = "Watermark Image";
        
        // labelWatermarkPath
        this.labelWatermarkPath.Location = new Point(10, 25);
        this.labelWatermarkPath.Size = new Size(80, 23);
        this.labelWatermarkPath.Text = "Watermark:";
        
        // textBoxWatermarkPath
        this.textBoxWatermarkPath.Location = new Point(100, 22);
        this.textBoxWatermarkPath.Size = new Size(650, 23);
        this.textBoxWatermarkPath.ReadOnly = true;
        
        // buttonBrowseWatermark
        this.buttonBrowseWatermark.Location = new Point(760, 21);
        this.buttonBrowseWatermark.Size = new Size(75, 25);
        this.buttonBrowseWatermark.Text = "Browse...";
        this.buttonBrowseWatermark.UseVisualStyleBackColor = true;
        
        // groupBoxSettings
        this.groupBoxSettings.Controls.Add(this.checkBoxTiled);
        this.groupBoxSettings.Controls.Add(this.labelScaleValue);
        this.groupBoxSettings.Controls.Add(this.trackBarScale);
        this.groupBoxSettings.Controls.Add(this.labelScale);
        this.groupBoxSettings.Controls.Add(this.labelOpacityValue);
        this.groupBoxSettings.Controls.Add(this.trackBarOpacity);
        this.groupBoxSettings.Controls.Add(this.labelOpacity);
        this.groupBoxSettings.Controls.Add(this.comboBoxPosition);
        this.groupBoxSettings.Controls.Add(this.labelPosition);
        this.groupBoxSettings.Location = new Point(12, 210);
        this.groupBoxSettings.Size = new Size(860, 120);
        this.groupBoxSettings.Text = "Watermark Settings";
        
        // labelPosition
        this.labelPosition.Location = new Point(10, 25);
        this.labelPosition.Size = new Size(60, 23);
        this.labelPosition.Text = "Position:";
        
        // comboBoxPosition
        this.comboBoxPosition.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboBoxPosition.Location = new Point(80, 22);
        this.comboBoxPosition.Size = new Size(120, 23);
        
        // labelOpacity
        this.labelOpacity.Location = new Point(220, 25);
        this.labelOpacity.Size = new Size(50, 23);
        this.labelOpacity.Text = "Opacity:";
        
        // trackBarOpacity
        this.trackBarOpacity.Location = new Point(280, 20);
        this.trackBarOpacity.Size = new Size(150, 45);
        this.trackBarOpacity.Minimum = 0;
        this.trackBarOpacity.Maximum = 100;
        this.trackBarOpacity.Value = 50;
        this.trackBarOpacity.TickFrequency = 10;
        
        // labelOpacityValue
        this.labelOpacityValue.Location = new Point(440, 25);
        this.labelOpacityValue.Size = new Size(40, 23);
        this.labelOpacityValue.Text = "50%";
        
        // labelScale
        this.labelScale.Location = new Point(10, 70);
        this.labelScale.Size = new Size(40, 23);
        this.labelScale.Text = "Scale:";
        
        // trackBarScale
        this.trackBarScale.Location = new Point(60, 65);
        this.trackBarScale.Size = new Size(150, 45);
        this.trackBarScale.Minimum = 1;
        this.trackBarScale.Maximum = 50;
        this.trackBarScale.Value = 10;
        this.trackBarScale.TickFrequency = 5;
        
        // labelScaleValue
        this.labelScaleValue.Location = new Point(220, 70);
        this.labelScaleValue.Size = new Size(40, 23);
        this.labelScaleValue.Text = "10%";
        
        // checkBoxTiled
        this.checkBoxTiled.Location = new Point(300, 70);
        this.checkBoxTiled.Size = new Size(100, 24);
        this.checkBoxTiled.Text = "Tiled Watermark";
        this.checkBoxTiled.UseVisualStyleBackColor = true;
        
        // buttonProcess
        this.buttonProcess.Location = new Point(397, 350);
        this.buttonProcess.Size = new Size(100, 35);
        this.buttonProcess.Text = "Process Images";
        this.buttonProcess.UseVisualStyleBackColor = true;
        
        // progressBar
        this.progressBar.Location = new Point(12, 400);
        this.progressBar.Size = new Size(860, 23);
        
        // labelStatus
        this.labelStatus.Location = new Point(12, 430);
        this.labelStatus.Size = new Size(860, 23);
        this.labelStatus.Text = "Ready";
        
        // MainForm
        this.ClientSize = new Size(884, 460);
        this.Controls.Add(this.labelStatus);
        this.Controls.Add(this.progressBar);
        this.Controls.Add(this.buttonProcess);
        this.Controls.Add(this.groupBoxSettings);
        this.Controls.Add(this.groupBoxWatermark);
        this.Controls.Add(this.groupBoxOutput);
        this.Controls.Add(this.groupBoxInput);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Text = "MainForm";
        
        this.ResumeLayout(false);
    }

    #endregion
    
    private GroupBox groupBoxInput;
    private Button buttonBrowseInput;
    private TextBox textBoxInputFolder;
    private Label labelInputFolder;
    
    private GroupBox groupBoxOutput;
    private Button buttonBrowseOutput;
    private TextBox textBoxOutputFolder;
    private Label labelOutputFolder;
    
    private GroupBox groupBoxWatermark;
    private Button buttonBrowseWatermark;
    private TextBox textBoxWatermarkPath;
    private Label labelWatermarkPath;
    
    private GroupBox groupBoxSettings;
    private Label labelPosition;
    private ComboBox comboBoxPosition;
    private Label labelOpacity;
    private TrackBar trackBarOpacity;
    private Label labelOpacityValue;
    private Label labelScale;
    private TrackBar trackBarScale;
    private Label labelScaleValue;
    private CheckBox checkBoxTiled;
    
    private Button buttonProcess;
    private ProgressBar progressBar;
    private Label labelStatus;
}
