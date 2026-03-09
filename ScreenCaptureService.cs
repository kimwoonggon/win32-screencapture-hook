using System.Drawing.Imaging;

namespace ScreenCapture;

public static class ScreenCaptureService
{
    public static Bitmap Capture(Rectangle bounds)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bounds), "Capture bounds must be positive.");
        }

        var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
        using var graphics = Graphics.FromImage(bitmap);
        // CopyFromScreen does not accept OR-ed CopyPixelOperation flags reliably here.
        graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);

        return bitmap;
    }
}
