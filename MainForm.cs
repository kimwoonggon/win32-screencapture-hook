using System.Diagnostics;
using System.Drawing.Imaging;
using System.Media;

namespace ScreenCapture;

public partial class MainForm : Form
{
    private readonly AppSettings _settings;
    private readonly GlobalKeyboardHook _keyboardHook;
    private bool _isInitializing;
    private bool _selectionOverlayOpen;
    private bool _captureInProgress;
    private string? _lastCapturePath;

    public MainForm()
    {
        InitializeComponent();

        _settings = SettingsStore.Load();
        _keyboardHook = new GlobalKeyboardHook();
        _keyboardHook.HotkeyPressed += KeyboardHook_HotkeyPressed;

        _isInitializing = true;
        saveFolderTextBox.Text = _settings.SaveFolderPath;
        captureEnabledCheckBox.Checked = _settings.CaptureEnabled;
        PopulateMonitorComboBox();
        ApplySavedCaptureArea();
        _isInitializing = false;

        UpdateRegionSummary();
        UpdateStatus();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        PersistSettings();
        _keyboardHook.Dispose();
        base.OnFormClosing(e);
    }

    private void PopulateMonitorComboBox()
    {
        var monitors = Screen.AllScreens
            .OrderBy(screen => screen.Bounds.X)
            .ThenBy(screen => screen.Bounds.Y)
            .Select((screen, index) => new MonitorItem(screen, index + 1))
            .ToList();

        monitorComboBox.DataSource = monitors;
        monitorComboBox.DisplayMember = nameof(MonitorItem.DisplayName);

        if (monitors.Count == 0)
        {
            return;
        }

        var savedIndex = monitors.FindIndex(item => item.Screen.DeviceName == _settings.MonitorDeviceName);
        if (savedIndex >= 0)
        {
            monitorComboBox.SelectedIndex = savedIndex;
            return;
        }

        monitorComboBox.SelectedIndex = monitors.Count > 1 ? 1 : 0;
        _settings.MonitorDeviceName = GetSelectedMonitor()?.DeviceName;
    }

    private void ApplySavedCaptureArea()
    {
        if (_settings.CaptureArea is null)
        {
            return;
        }

        var screen = GetSelectedMonitor();
        if (screen is null)
        {
            _settings.CaptureArea = null;
            return;
        }

        var area = _settings.CaptureArea.ToRectangle();
        if (!screen.Bounds.Contains(area))
        {
            _settings.CaptureArea = null;
        }
    }

    private void KeyboardHook_HotkeyPressed(object? sender, EventArgs e)
    {
        if (_selectionOverlayOpen || _captureInProgress || !captureEnabledCheckBox.Checked || !IsHandleCreated)
        {
            return;
        }

        BeginInvoke(new Action(CaptureSelectedArea));
    }

    private async void selectRegionButton_Click(object sender, EventArgs e)
    {
        var targetMonitor = GetSelectedMonitor();
        if (targetMonitor is null)
        {
            SetStatus("사용 가능한 모니터를 찾지 못했습니다.", Color.Firebrick);
            return;
        }

        _selectionOverlayOpen = true;
        var previousWindowState = WindowState;
        WindowState = FormWindowState.Minimized;
        await Task.Delay(150);

        try
        {
            using var overlay = new RegionSelectionOverlay(targetMonitor);

            if (overlay.ShowDialog() == DialogResult.OK && overlay.SelectedRegion is Rectangle selectedRegion)
            {
                _settings.MonitorDeviceName = targetMonitor.DeviceName;
                _settings.CaptureArea = CaptureAreaSettings.FromRectangle(selectedRegion);
                PersistSettings();
                UpdateRegionSummary();
                SetStatus($"캡처 영역이 저장되었습니다. 이제 다른 프로그램 위에서 {CaptureHotkey.DisplayName} 키를 누르면 저장됩니다.", Color.DarkGreen);
            }
            else
            {
                SetStatus("영역 선택이 취소되었습니다.", Color.DimGray);
            }
        }
        catch (Exception ex)
        {
            SetStatus($"영역 선택 중 오류: {ex.Message}", Color.Firebrick);
            MessageBox.Show(
                this,
                $"영역 선택 창을 띄우는 중 오류가 발생했습니다.\n\n{ex.Message}",
                "영역 선택 오류",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Show();
            WindowState = previousWindowState;
            Activate();
            _selectionOverlayOpen = false;
            UpdateStatus();
        }
    }

    private void clearRegionButton_Click(object sender, EventArgs e)
    {
        _settings.CaptureArea = null;
        PersistSettings();
        UpdateRegionSummary();
        UpdateStatus();
    }

    private void browseFolderButton_Click(object sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "캡처 이미지를 저장할 폴더를 선택하세요.",
            UseDescriptionForTitle = true,
            SelectedPath = Directory.Exists(saveFolderTextBox.Text) ? saveFolderTextBox.Text : string.Empty,
            ShowNewFolderButton = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.SelectedPath))
        {
            return;
        }

        saveFolderTextBox.Text = dialog.SelectedPath;
        _settings.SaveFolderPath = dialog.SelectedPath;
        PersistSettings();
        UpdateStatus();
    }

    private void openFolderButton_Click(object sender, EventArgs e)
    {
        var folderPath = EnsureSaveFolderExists();
        Process.Start(new ProcessStartInfo
        {
            FileName = "explorer.exe",
            Arguments = $"\"{folderPath}\"",
            UseShellExecute = true
        });
    }

    private void captureEnabledCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
        {
            return;
        }

        _settings.CaptureEnabled = captureEnabledCheckBox.Checked;
        PersistSettings();
        UpdateStatus();
    }

    private void monitorComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
        {
            return;
        }

        var selectedMonitor = GetSelectedMonitor();
        _settings.MonitorDeviceName = selectedMonitor?.DeviceName;

        if (_settings.CaptureArea is not null && selectedMonitor is not null)
        {
            var captureArea = _settings.CaptureArea.ToRectangle();
            if (!selectedMonitor.Bounds.Contains(captureArea))
            {
                _settings.CaptureArea = null;
            }
        }

        PersistSettings();
        UpdateRegionSummary();
        UpdateStatus();
    }

    private void CaptureSelectedArea()
    {
        if (_settings.CaptureArea is null)
        {
            SetStatus("먼저 캡처할 영역을 선택하세요.", Color.Firebrick);
            return;
        }

        try
        {
            _captureInProgress = true;
            var folderPath = EnsureSaveFolderExists();
            var captureArea = _settings.CaptureArea.ToRectangle();
            using var bitmap = ScreenCaptureService.Capture(captureArea);

            var fileName = $"capture_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
            var outputPath = Path.Combine(folderPath, fileName);
            bitmap.Save(outputPath, ImageFormat.Png);
            SystemSounds.Asterisk.Play();

            _lastCapturePath = outputPath;
            lastCaptureValueLabel.Text = outputPath;
            SetStatus($"캡처 저장 완료: {fileName}", Color.DarkGreen);
        }
        catch (Exception ex)
        {
            SetStatus($"캡처 저장 실패: {ex.Message}", Color.Firebrick);
        }
        finally
        {
            _captureInProgress = false;
        }
    }

    private string EnsureSaveFolderExists()
    {
        var folderPath = string.IsNullOrWhiteSpace(saveFolderTextBox.Text)
            ? _settings.SaveFolderPath
            : saveFolderTextBox.Text;

        if (string.IsNullOrWhiteSpace(folderPath))
        {
            folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                "ScreenCaptures");
        }

        Directory.CreateDirectory(folderPath);
        saveFolderTextBox.Text = folderPath;
        _settings.SaveFolderPath = folderPath;
        PersistSettings();

        return folderPath;
    }

    private Screen? GetSelectedMonitor() =>
        monitorComboBox.SelectedItem is MonitorItem item ? item.Screen : null;

    private void UpdateRegionSummary()
    {
        if (_settings.CaptureArea is null)
        {
            selectedRegionValueLabel.Text = "아직 선택된 영역이 없습니다.";
            return;
        }

        var monitor = GetSelectedMonitor();
        var area = _settings.CaptureArea.ToRectangle();

        if (monitor is null)
        {
            selectedRegionValueLabel.Text = "선택된 모니터를 찾지 못했습니다.";
            return;
        }

        var relativeX = area.X - monitor.Bounds.X;
        var relativeY = area.Y - monitor.Bounds.Y;
        selectedRegionValueLabel.Text = $"X={relativeX}, Y={relativeY}, W={area.Width}, H={area.Height}";
    }

    private void UpdateStatus()
    {
        if (!captureEnabledCheckBox.Checked)
        {
            SetStatus($"전역 {CaptureHotkey.DisplayName} 캡처가 꺼져 있습니다.", Color.DimGray);
            return;
        }

        if (GetSelectedMonitor() is null)
        {
            SetStatus("캡처에 사용할 모니터가 없습니다.", Color.Firebrick);
            return;
        }

        if (_settings.CaptureArea is null)
        {
            SetStatus($"영역을 선택하면 다른 프로그램 위에서 {CaptureHotkey.DisplayName} 키로 바로 저장할 수 있습니다.", Color.DarkGoldenrod);
            return;
        }

        SetStatus($"대기 중: 다른 프로그램이 활성화된 상태에서도 {CaptureHotkey.DisplayName} 키로 캡처됩니다.", Color.DarkGreen);
    }

    private void SetStatus(string message, Color color)
    {
        statusValueLabel.Text = message;
        statusValueLabel.ForeColor = color;
    }

    private void PersistSettings()
    {
        if (_isInitializing)
        {
            return;
        }

        SettingsStore.Save(_settings);
    }

    private sealed record MonitorItem(Screen Screen, int Number)
    {
        public string DisplayName { get; } =
            $"모니터 {Number}{(Screen.Primary ? " (주 모니터)" : string.Empty)} - {Screen.Bounds.Width}x{Screen.Bounds.Height} [{Screen.DeviceName}]";
    }
}
