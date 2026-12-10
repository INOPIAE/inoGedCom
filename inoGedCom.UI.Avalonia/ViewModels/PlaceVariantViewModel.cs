using CommunityToolkit.Mvvm.ComponentModel;

namespace inoGedCom.UI.Avalonia.ViewModels;

public partial class PlaceVariantViewModel
    : ObservableObject
{
    [ObservableProperty]
    private bool isSelected;

    [ObservableProperty]
    private string variante = "";

    /// <summary>
    /// Manuell korrigierter Wert.
    ///
    /// Beispiele:
    /// 0sterode            -> Osterode
    /// Lerbach HS.Nr 14   -> Lerbach, Hs.Nr. 14
    /// Dorste,,,          -> Dorste
    /// </summary>
    [ObservableProperty]
    private string korrekturwert = "";

    /// <summary>
    /// Zielwert der späteren Ortsersetzung.
    ///
    /// Beispiel:
    /// Förste, Dorste -> Dorste
    /// </summary>
    [ObservableProperty]
    private string ersetzungswert = "";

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

    [ObservableProperty]
    private bool splitResidence;

    [ObservableProperty]
    private bool splitOneTownMultipleAddresses;
}