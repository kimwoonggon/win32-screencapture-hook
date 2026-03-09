namespace ScreenCapture;

public sealed class AppSettings
{
    public string SaveFolderPath { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
        "ScreenCaptures");

    public string? MonitorDeviceName { get; set; }

    public CaptureAreaSettings? CaptureArea { get; set; }

    public bool CaptureEnabled { get; set; } = true;
}

public sealed class CaptureAreaSettings
{
    public int X { get; set; }

    public int Y { get; set; }

    public int Width { get; set; }

    public int Height { get; set; }

    public Rectangle ToRectangle() => new(X, Y, Width, Height);

    public static CaptureAreaSettings FromRectangle(Rectangle rectangle) => new()
    {
        X = rectangle.X,
        Y = rectangle.Y,
        Width = rectangle.Width,
        Height = rectangle.Height
    };
}
