using System;
using System.Reflection;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.Input;

namespace inoGedCom.UI.Avalonia.ViewModels;

public partial class AboutWindowViewModel
{
    private readonly Window? _window;

    public AboutWindowViewModel(
        Window? window = null)
    {
        _window = window;
    }

    public string VersionText =>
        $"Version {Assembly.GetExecutingAssembly().GetName().Version}";

    public string CopyrightText =>
        DateTime.Now.Year == 2026
            ? "© 2026 INOPIAE GbR"
            : $"© 2026-{DateTime.Now.Year} INOPIAE GbR";

    [RelayCommand]
    private void Close()
    {
        _window?.Close();
    }
}