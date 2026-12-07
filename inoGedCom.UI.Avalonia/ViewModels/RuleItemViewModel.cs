using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace inoGedCom.UI.Avalonia.ViewModels;

public partial class RuleItemViewModel : ObservableObject
{
    [ObservableProperty]
    private bool isEnabled = true;

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string description = "";

    public Type? RuleType { get; set; }
}