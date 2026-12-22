using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace M918DAB_Formatter.Theming;

/// <summary>The icon of the exe, read from there so it isn't embedded a second time.</summary>
internal static class AppIcon
{
    private const int ApplicationIconId = 32512;
    private const uint IconImage = 1;

    public static ImageSource Load(int pixelSize)
    {
        var icon = LoadImage(GetModuleHandle(null), ApplicationIconId, IconImage, pixelSize, pixelSize, 0);
        try
        {
            var image = Imaging.CreateBitmapSourceFromHIcon(icon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            image.Freeze();
            return image;
        }
        finally
        {
            DestroyIcon(icon);
        }
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string? moduleName);

    [DllImport("user32.dll", EntryPoint = "LoadImageW")]
    private static extern IntPtr LoadImage(IntPtr module, nint name, uint type, int width, int height, uint flags);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr icon);
}
