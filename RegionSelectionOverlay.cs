namespace ScreenCapture;

public sealed class RegionSelectionOverlay : Form
{
    private readonly Rectangle _monitorBounds;
    private Point? _dragStart;
    private Point _dragCurrent;

    public RegionSelectionOverlay(Screen targetMonitor)
    {
        _monitorBounds = targetMonitor.Bounds;

        DoubleBuffered = true;
        KeyPreview = true;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = targetMonitor.Bounds;
        TopMost = true;
        ShowInTaskbar = false;
        Cursor = Cursors.Cross;
        BackColor = Color.Black;
        Opacity = 0.35;
    }

    public Rectangle? SelectedRegion { get; private set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Activate();
        BringToFront();
        Focus();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var selection = GetCurrentSelection();
        if (selection.Width > 0 && selection.Height > 0)
        {
            using var selectionBrush = new SolidBrush(Color.FromArgb(40, 255, 255, 255));
            e.Graphics.FillRectangle(selectionBrush, selection);

            using var borderPen = new Pen(Color.OrangeRed, 2);
            e.Graphics.DrawRectangle(borderPen, selection);

            var sizeLabel = $"{selection.Width} x {selection.Height}";
            using var font = new Font(Font.FontFamily, 11, FontStyle.Bold);
            var labelSize = TextRenderer.MeasureText(sizeLabel, font);
            var labelRect = new Rectangle(
                selection.Left,
                Math.Max(0, selection.Top - labelSize.Height - 10),
                labelSize.Width + 14,
                labelSize.Height + 8);

            using var textBackground = new SolidBrush(Color.FromArgb(190, 20, 20, 20));
            e.Graphics.FillRectangle(textBackground, labelRect);
            TextRenderer.DrawText(
                e.Graphics,
                sizeLabel,
                font,
                labelRect,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        DrawInstructionBanner(e.Graphics);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);

        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        _dragStart = e.Location;
        _dragCurrent = e.Location;
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        if (_dragStart is null)
        {
            return;
        }

        _dragCurrent = e.Location;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);

        if (_dragStart is null || e.Button != MouseButtons.Left)
        {
            return;
        }

        _dragCurrent = e.Location;
        var selection = GetCurrentSelection();
        _dragStart = null;

        if (selection.Width < 2 || selection.Height < 2)
        {
            Invalidate();
            return;
        }

        SelectedRegion = new Rectangle(
            selection.X + _monitorBounds.X,
            selection.Y + _monitorBounds.Y,
            selection.Width,
            selection.Height);

        DialogResult = DialogResult.OK;
        Close();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.KeyCode == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    private Rectangle GetCurrentSelection()
    {
        if (_dragStart is null)
        {
            return Rectangle.Empty;
        }

        var start = _dragStart.Value;
        var x = Math.Min(start.X, _dragCurrent.X);
        var y = Math.Min(start.Y, _dragCurrent.Y);
        var width = Math.Abs(start.X - _dragCurrent.X);
        var height = Math.Abs(start.Y - _dragCurrent.Y);

        return new Rectangle(x, y, width, height);
    }

    private static void DrawInstructionBanner(Graphics graphics)
    {
        const string instruction = "드래그하여 캡처할 영역을 선택하세요. Esc: 취소";
        var fontFamily = SystemFonts.MessageBoxFont?.FontFamily ?? FontFamily.GenericSansSerif;
        using var font = new Font(fontFamily, 11, FontStyle.Bold);
        var textSize = TextRenderer.MeasureText(instruction, font);
        var background = new Rectangle(18, 18, textSize.Width + 20, textSize.Height + 12);

        using var bannerBrush = new SolidBrush(Color.FromArgb(210, 20, 20, 20));
        graphics.FillRectangle(bannerBrush, background);

        TextRenderer.DrawText(
            graphics,
            instruction,
            font,
            background,
            Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
