using System.Windows;
using System.Windows.Media;

using M918DAB_Formatter.Controls;
using M918DAB_Formatter.Models;
using M918DAB_Formatter.Theming;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.Views;

public sealed partial class AboutWindow : FluentWindow
{
    private const string ProjectUrl = "https://github.com/Der-Floh/M918DAB-Formatter";

    public AboutWindow(AboutInfo aboutInfo)
    {
        InitializeComponent();
        DataContext = aboutInfo ?? throw new ArgumentNullException(nameof(aboutInfo));
        AppImage.Source = AppIcon.Load((int)Math.Round(AppImage.Width * VisualTreeHelper.GetDpi(this).DpiScaleX));
    }

    private void ProjectLink_Click(object sender, RoutedEventArgs e) => IOHelper.OpenUrl(ProjectUrl);
}
