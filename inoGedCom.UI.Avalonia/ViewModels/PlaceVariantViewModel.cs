using CommunityToolkit.Mvvm.ComponentModel;

namespace inoGedCom.UI.Avalonia.ViewModels;

public partial class PlaceVariantViewModel
    : ObservableObject
{
    [ObservableProperty]
    private bool isSelected;

    [ObservableProperty]
    private string variante = "";

    [ObservableProperty]
    private string locId = "";

    [ObservableProperty]
    private string ortsdefinition = "";

    [ObservableProperty]
    private int anzahl;

    [ObservableProperty]
    private bool istResiMitKomma;

    [ObservableProperty]
    private bool nurDefinition;
}