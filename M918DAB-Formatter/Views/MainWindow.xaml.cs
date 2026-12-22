using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

using M918DAB_Formatter.Controls;
using M918DAB_Formatter.ViewModels;

namespace M918DAB_Formatter.Views;

public sealed partial class MainWindow : FluentWindow
{
    private readonly MainViewModel _viewModel;
    private readonly IDialogs _dialogs;
    private bool _isClosing;

    public MainWindow(Func<IDialogs, MainViewModel> createViewModel)
    {
        if (createViewModel is null)
            throw new ArgumentNullException(nameof(createViewModel));

        InitializeComponent();
        Width = Math.Min(Width, SystemParameters.WorkArea.Width);
        Height = Math.Min(Height, SystemParameters.WorkArea.Height);

        _dialogs = new Dialogs(this);
        _viewModel = createViewModel(_dialogs);
        DataContext = _viewModel;
        Loaded += async (_, _) => await _viewModel.Sorter.OpenLastFolderAsync();
    }

    public bool IsRunning => _viewModel.IsRunning;

    public async Task StopAndCloseAsync()
    {
        _isClosing = true;
        Title += " - Stopping...";
        Mouse.OverrideCursor = Cursors.Wait;
        RootPanel.IsEnabled = false;
        try
        {
            await _viewModel.StopAsync();
        }
        finally
        {
            Mouse.OverrideCursor = null;
            // Deferred, since the window may still be handling the previous attempt to close it.
            _ = Dispatcher.BeginInvoke(Close);
        }
    }

    protected override async void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (!_viewModel.IsRunning)
            return;

        e.Cancel = true;
        if (_isClosing)
            return;

        _isClosing = true;
        var splitterActivity = _viewModel.Splitter.Activity;
        if (_dialogs.ConfirmStopAndClose(_viewModel.Sorter.IsRunning, splitterActivity == Activity.Running, splitterActivity == Activity.Installing))
            await StopAndCloseAsync();
        else
            _isClosing = false;
    }

    private void Window_DragOver(object sender, DragEventArgs e)
    {
        var tool = _viewModel.ShownTool;
        tool.IsDropTarget = tool.CanDrop && e.Data.GetDataPresent(DataFormats.FileDrop);
        e.Effects = tool.IsDropTarget ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void Window_DragLeave(object sender, DragEventArgs e) => _viewModel.ShownTool.IsDropTarget = false;

    private async void Window_Drop(object sender, DragEventArgs e)
    {
        var tool = _viewModel.ShownTool;
        tool.IsDropTarget = false;
        if (tool.CanDrop && e.Data.GetData(DataFormats.FileDrop) is string[] paths)
            await tool.DropAsync(paths);
    }
}
