using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using inoGedCom.UI.Avalonia.Services;
using inoGedCom.UI.Avalonia.ViewModels;
using inoGedCom.UI.Avalonia.Views;

namespace inoGedCom.UI.Avalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = new MainWindow();

            var fileDialogService =
                new FileDialogService(mainWindow);

            mainWindow.DataContext =
                new MainWindowViewModel(fileDialogService);

            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}