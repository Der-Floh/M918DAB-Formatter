using System.Windows;

using M918DAB_Formatter.Services;
using M918DAB_Formatter.Theming;
using M918DAB_Formatter.Utils;
using M918DAB_Formatter.ViewModels;
using M918DAB_Formatter.Views;

namespace M918DAB_Formatter;

public sealed partial class App : Application
{
    private KillOnCloseJob? _job;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShowUnexpectedErrors();
        ControlDefaults.Register();
        Theme.Follow(this);

        _job = new KillOnCloseJob();
        MainWindow = new MainWindow(CreateViewModel);
        MainWindow.Show();
    }

    protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
    {
        base.OnSessionEnding(e);
        if (MainWindow is not MainWindow { IsRunning: true } window)
            return;

        // Windows goes on with the shutdown as soon as the window has closed.
        e.Cancel = true;
        _ = window.StopAndCloseAsync();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _job?.Dispose();
        base.OnExit(e);
    }

    private MainViewModel CreateViewModel(IDialogs dialogs)
    {
        var settingsStore = new SettingsStore(M918DAB_Formatter.Properties.Settings.Default);
        var settings = new SettingsViewModel(settingsStore.Load());
        settings.Changed += () => settingsStore.Save(settings.ToUserSettings());

        var processRunner = new ProcessRunner(_job!);
        var sorter = new SorterViewModel(new DriveReader(), new FolderSorter(), settings, dialogs);
        var splitter = new SplitterViewModel(new FfmpegLocator(), new FfmpegInstaller(new ProcessRunner()), new AudioFileCollector(), new AudioReader(processRunner), new AudioSplitter(processRunner), settings, dialogs);
        return new MainViewModel(sorter, splitter, AboutInfoFactory.Create(), dialogs);
    }

    private void ShowUnexpectedErrors()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) => ShowUnexpectedError(e.ExceptionObject as Exception);
        DispatcherUnhandledException += (_, e) =>
        {
            var canKeepRunning = MainWindow is { IsLoaded: true };
            if (!canKeepRunning)
                return;

            e.Handled = true;
            ShowUnexpectedError(e.Exception);
        };
    }

    private static void ShowUnexpectedError(Exception? exception) =>
        MessageBox.Show($"An unexpected error occurred: {exception?.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
}
