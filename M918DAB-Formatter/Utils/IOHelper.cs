using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;

using Microsoft.Win32;

namespace M918DAB_Formatter.Utils;

public static class IOHelper
{
    public static string? SelectFolder(Window owner, string title, string? initialFolder = null) =>
        FolderPicker.Show(new WindowInteropHelper(owner).Handle, title, initialFolder);

    public static string[] SelectFiles(Window owner, string title, string filter, string? initialFolder = null)
    {
        var dialog = new OpenFileDialog
        {
            Title = title,
            Filter = filter,
            CheckFileExists = true,
            Multiselect = true,
            InitialDirectory = !string.IsNullOrEmpty(initialFolder) && Directory.Exists(initialFolder)
                ? initialFolder
                : Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
        };

        return dialog.ShowDialog(owner) == true ? dialog.FileNames : [];
    }

    public static void ShowInExplorer(string path) => Process.Start("explorer.exe", $"/select,\"{path}\"")?.Dispose();

    public static void OpenUrl(string url) => Process.Start(url)?.Dispose();
}
