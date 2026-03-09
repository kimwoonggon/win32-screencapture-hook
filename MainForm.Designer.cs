namespace ScreenCapture;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private TableLayoutPanel rootLayoutPanel = null!;
    private Label titleLabel = null!;
    private Label descriptionLabel = null!;
    private Label monitorLabel = null!;
    private ComboBox monitorComboBox = null!;
    private Button selectRegionButton = null!;
    private Button clearRegionButton = null!;
    private Label saveFolderLabel = null!;
    private TextBox saveFolderTextBox = null!;
    private Button browseFolderButton = null!;
    private Button openFolderButton = null!;
    private Label optionsLabel = null!;
    private CheckBox captureEnabledCheckBox = null!;
    private Label hotkeyLabel = null!;
    private Label hotkeyValueLabel = null!;
    private Label selectedRegionLabel = null!;
    private Label selectedRegionValueLabel = null!;
    private Label lastCaptureLabel = null!;
    private Label lastCaptureValueLabel = null!;
    private Label statusCaptionLabel = null!;
    private Label statusValueLabel = null!;
    private Label footerLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayoutPanel = new TableLayoutPanel();
        titleLabel = new Label();
        descriptionLabel = new Label();
        monitorLabel = new Label();
        monitorComboBox = new ComboBox();
        selectRegionButton = new Button();
        clearRegionButton = new Button();
        saveFolderLabel = new Label();
        saveFolderTextBox = new TextBox();
        browseFolderButton = new Button();
        openFolderButton = new Button();
        optionsLabel = new Label();
        captureEnabledCheckBox = new CheckBox();
        hotkeyLabel = new Label();
        hotkeyValueLabel = new Label();
        selectedRegionLabel = new Label();
        selectedRegionValueLabel = new Label();
        lastCaptureLabel = new Label();
        lastCaptureValueLabel = new Label();
        statusCaptionLabel = new Label();
        statusValueLabel = new Label();
        footerLabel = new Label();
        SuspendLayout();
        //
        // rootLayoutPanel
        //
        rootLayoutPanel.ColumnCount = 4;
        rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        rootLayoutPanel.Dock = DockStyle.Fill;
        rootLayoutPanel.Padding = new Padding(18);
        rootLayoutPanel.RowCount = 9;
        rootLayoutPanel.RowStyles.Add(new RowStyle());
        rootLayoutPanel.RowStyles.Add(new RowStyle());
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayoutPanel.Controls.Add(titleLabel, 0, 0);
        rootLayoutPanel.Controls.Add(descriptionLabel, 0, 1);
        rootLayoutPanel.Controls.Add(monitorLabel, 0, 2);
        rootLayoutPanel.Controls.Add(monitorComboBox, 1, 2);
        rootLayoutPanel.Controls.Add(selectRegionButton, 2, 2);
        rootLayoutPanel.Controls.Add(clearRegionButton, 3, 2);
        rootLayoutPanel.Controls.Add(saveFolderLabel, 0, 3);
        rootLayoutPanel.Controls.Add(saveFolderTextBox, 1, 3);
        rootLayoutPanel.Controls.Add(browseFolderButton, 2, 3);
        rootLayoutPanel.Controls.Add(openFolderButton, 3, 3);
        rootLayoutPanel.Controls.Add(optionsLabel, 0, 4);
        rootLayoutPanel.Controls.Add(captureEnabledCheckBox, 1, 4);
        rootLayoutPanel.Controls.Add(hotkeyLabel, 2, 4);
        rootLayoutPanel.Controls.Add(hotkeyValueLabel, 3, 4);
        rootLayoutPanel.Controls.Add(selectedRegionLabel, 0, 5);
        rootLayoutPanel.Controls.Add(selectedRegionValueLabel, 1, 5);
        rootLayoutPanel.Controls.Add(lastCaptureLabel, 0, 6);
        rootLayoutPanel.Controls.Add(lastCaptureValueLabel, 1, 6);
        rootLayoutPanel.Controls.Add(statusCaptionLabel, 0, 7);
        rootLayoutPanel.Controls.Add(statusValueLabel, 1, 7);
        rootLayoutPanel.Controls.Add(footerLabel, 0, 8);
        rootLayoutPanel.SetColumnSpan(titleLabel, 4);
        rootLayoutPanel.SetColumnSpan(descriptionLabel, 4);
        rootLayoutPanel.SetColumnSpan(selectedRegionValueLabel, 3);
        rootLayoutPanel.SetColumnSpan(lastCaptureValueLabel, 3);
        rootLayoutPanel.SetColumnSpan(statusValueLabel, 3);
        rootLayoutPanel.SetColumnSpan(footerLabel, 4);
        //
        // titleLabel
        //
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        titleLabel.Margin = new Padding(0, 0, 0, 6);
        titleLabel.Text = "Screen Capture";
        //
        // descriptionLabel
        //
        descriptionLabel.AutoSize = true;
        descriptionLabel.ForeColor = Color.DimGray;
        descriptionLabel.Margin = new Padding(0, 0, 0, 18);
        descriptionLabel.Text = "두 번째 모니터를 포함한 원하는 모니터에서 영역을 지정하고, 다른 프로그램을 켜 둔 상태에서도 F7 키로 바로 저장합니다.";
        //
        // monitorLabel
        //
        monitorLabel.Anchor = AnchorStyles.Left;
        monitorLabel.AutoSize = true;
        monitorLabel.Text = "캡처 모니터";
        //
        // monitorComboBox
        //
        monitorComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        monitorComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        monitorComboBox.FormattingEnabled = true;
        monitorComboBox.SelectedIndexChanged += monitorComboBox_SelectedIndexChanged;
        //
        // selectRegionButton
        //
        selectRegionButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        selectRegionButton.Text = "영역 선택";
        selectRegionButton.UseVisualStyleBackColor = true;
        selectRegionButton.Click += selectRegionButton_Click;
        //
        // clearRegionButton
        //
        clearRegionButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        clearRegionButton.Text = "영역 지우기";
        clearRegionButton.UseVisualStyleBackColor = true;
        clearRegionButton.Click += clearRegionButton_Click;
        //
        // saveFolderLabel
        //
        saveFolderLabel.Anchor = AnchorStyles.Left;
        saveFolderLabel.AutoSize = true;
        saveFolderLabel.Text = "저장 폴더";
        //
        // saveFolderTextBox
        //
        saveFolderTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        saveFolderTextBox.ReadOnly = true;
        //
        // browseFolderButton
        //
        browseFolderButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        browseFolderButton.Text = "폴더 선택";
        browseFolderButton.UseVisualStyleBackColor = true;
        browseFolderButton.Click += browseFolderButton_Click;
        //
        // openFolderButton
        //
        openFolderButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        openFolderButton.Text = "폴더 열기";
        openFolderButton.UseVisualStyleBackColor = true;
        openFolderButton.Click += openFolderButton_Click;
        //
        // optionsLabel
        //
        optionsLabel.Anchor = AnchorStyles.Left;
        optionsLabel.AutoSize = true;
        optionsLabel.Text = "캡처 옵션";
        //
        // captureEnabledCheckBox
        //
        captureEnabledCheckBox.Anchor = AnchorStyles.Left;
        captureEnabledCheckBox.AutoSize = true;
        captureEnabledCheckBox.Text = "전역 F7 캡처 사용";
        captureEnabledCheckBox.UseVisualStyleBackColor = true;
        captureEnabledCheckBox.CheckedChanged += captureEnabledCheckBox_CheckedChanged;
        //
        // hotkeyLabel
        //
        hotkeyLabel.Anchor = AnchorStyles.Left;
        hotkeyLabel.AutoSize = true;
        hotkeyLabel.Text = "전역 키";
        //
        // hotkeyValueLabel
        //
        hotkeyValueLabel.Anchor = AnchorStyles.Left;
        hotkeyValueLabel.AutoSize = true;
        hotkeyValueLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        hotkeyValueLabel.Text = "F7";
        //
        // selectedRegionLabel
        //
        selectedRegionLabel.Anchor = AnchorStyles.Left;
        selectedRegionLabel.AutoSize = true;
        selectedRegionLabel.Text = "선택 영역";
        //
        // selectedRegionValueLabel
        //
        selectedRegionValueLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        selectedRegionValueLabel.AutoEllipsis = true;
        selectedRegionValueLabel.Text = "아직 선택된 영역이 없습니다.";
        //
        // lastCaptureLabel
        //
        lastCaptureLabel.Anchor = AnchorStyles.Left;
        lastCaptureLabel.AutoSize = true;
        lastCaptureLabel.Text = "마지막 저장";
        //
        // lastCaptureValueLabel
        //
        lastCaptureValueLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lastCaptureValueLabel.AutoEllipsis = true;
        lastCaptureValueLabel.Text = "-";
        //
        // statusCaptionLabel
        //
        statusCaptionLabel.Anchor = AnchorStyles.Left;
        statusCaptionLabel.AutoSize = true;
        statusCaptionLabel.Text = "상태";
        //
        // statusValueLabel
        //
        statusValueLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        statusValueLabel.AutoEllipsis = true;
        statusValueLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        statusValueLabel.Text = "-";
        //
        // footerLabel
        //
        footerLabel.AutoSize = true;
        footerLabel.Dock = DockStyle.Bottom;
        footerLabel.ForeColor = Color.DimGray;
        footerLabel.Margin = new Padding(0, 18, 0, 0);
        footerLabel.Text = "주의: 전역 F7 키는 다른 프로그램을 보고 있어도 감지됩니다. 필요 없을 때는 체크를 끄면 됩니다.";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 360);
        Controls.Add(rootLayoutPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = true;
        MinimumSize = new Size(760, 380);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Screen Capture";
        ResumeLayout(false);
    }
}
