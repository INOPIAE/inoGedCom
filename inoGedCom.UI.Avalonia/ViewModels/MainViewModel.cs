using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using inoGedCom.Core;
using inoGedCom.Core.Helpers;
using inoGedCom.Core.Interfaces;
using inoGedCom.Core.Models;
using inoGedCom.Core.Parser;
using inoGedCom.Core.Rules;
using inoGedCom.Core.Services;
using inoGedCom.Core.Statistics;
using inoGedCom.Core.Writer;
using inoGedCom.UI.Avalonia.Services;
using inoGedCom.UI.Avalonia.Views;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

//using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace inoGedCom.UI.Avalonia.ViewModels;



public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IFileDialogService _fileDialogService;

    private GedcomDocument? _document;

    [ObservableProperty]
    private string fileName = "";

    [ObservableProperty]
    private string version = "-";

    [ObservableProperty]
    private int individuals;

    [ObservableProperty]
    private int families;

    [ObservableProperty]
    private int sources;

    [ObservableProperty]
    private string statusMessage = "Keine Datei geladen";

    [ObservableProperty]
    private string logText = "";

    public ObservableCollection<RuleItemViewModel> Rules { get; } =
        new();

    public ObservableCollection<PlaceVariantViewModel> PlaceVariants { get; } =
        new();

    public string WindowTitle =>
    string.IsNullOrWhiteSpace(FileName)
        ? "inoGedCom"
        : $"inoGedCom - {System.IO.Path.GetFileName(FileName)} ({FileName})";

    public MainWindowViewModel(
        IFileDialogService fileDialogService)
    {
        _fileDialogService = fileDialogService;

        Rules.Add(
            new RuleItemViewModel
            {
                Name = "Name nach Heirat",
                Description = "geb. → TYPE MARRIED",
                IsEnabled = true,
                RuleType = typeof(MarriedNameRule)
            });

        Rules.Add(
            new RuleItemViewModel
            {
                Name = "Name verwitwet",
                Description = "verw. → TYPE WIDOWED",
                IsEnabled = false,
                RuleType = typeof(WidowedNameRule)
            });

        Rules.Add(
            new RuleItemViewModel
            {
                Name = "Name nach Scheidung",
                Description = "gesch. → TYPE DIVORCED",
                IsEnabled = false,
                RuleType = typeof(DivorcedNameRule)
            });

        Rules.Add(
            new RuleItemViewModel
            {
                Name = "Ortskorrekturen anwenden",
                Description = "Variante → Korrekturwert",
                IsEnabled = true,
                RuleType = typeof(PlaceCorrectionRule)
            });

        Rules.Add(
           new RuleItemViewModel
           {
               Name = "Wohnorte aufteilen",
               Description = "RESI/PLAC mit Komma in mehrere RESI-Einträge aufteilen",
               IsEnabled = true,
               RuleType = typeof(SplitResidencePlacesRule)
           });

        Rules.Add(
            new RuleItemViewModel
            {
                Name = "Ein Ort / mehrere Adressen",
                Description = "RESI/PLAC mit einem Ort und mehreren Adressen in mehrere RESI-Einträge aufteilen",
                IsEnabled = true,
                RuleType = typeof(SplitOneTownMultipleAddressesRule)
            });

        Rules.Add(
            new RuleItemViewModel
            {
                Name = "Orte bereinigen",
                Description = "PLAC ',,,' entfernen und _LOC ergänzen",
                IsEnabled = true,
                RuleType = typeof(PlaceCleanupRule)
            });

        Rules.Add(
            new RuleItemViewModel
            {
                Name = "_LOC für Wohnorte ergänzen",
                Description = "RESI/PLAC → vorhandene _LOC-Referenz ergänzen",
                IsEnabled = true,
                RuleType = typeof(ResidenceLocAssignmentRule)
            });


        Rules.Add(
            new RuleItemViewModel
            {
                Name = "ABBR-Notizen entfernen",
                Description = "NOTE ABBR und CONT ABBR löschen",
                IsEnabled = false,
                RuleType = typeof(RemoveAbbrNoteRule)
            });

        Rules.Add(
            new RuleItemViewModel
            {
                Name = "IDNO X entfernen",
                Description = "Löscht IDNO-Einträge, deren Wert mit X beginnt",
                IsEnabled = false,
                RuleType = typeof(RemoveXIdnoRule)
            });

    }

    [RelayCommand]
    private async Task OpenFile()
    {
        var file =
            await _fileDialogService
                .OpenGedcomFileAsync();

        if (string.IsNullOrWhiteSpace(file))
            return;

        try
        {
            var parser = new Gedcom7Parser();

            _document = parser.Load(file);

            var whitespaceRule = new WhitespaceCleanupRule();

            var context = new RuleContext(_document);

            var cleanupResult = ((IGedcomRule)whitespaceRule).Apply(context);

            AppendLog(
                $"Leerzeichen bereinigt: {cleanupResult.Changes}");

            var statisticsService =
                new GedcomStatisticsService();

            var statistics =
                statisticsService
                    .CreateStatistics(_document);

            FileName = file;

            Version =
                _document.Version.ToString();

            Individuals =
                statistics.Individuals;

            Families =
                statistics.Families;

            Sources =
                statistics.Sources;

            StatusMessage =
                "Datei erfolgreich geladen";

            LogText = "";

            AppendLog(
                $"Datei geladen: {file}");

            AnalyzePlacesInternal(false);
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Fehler: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Transform()
    {
        if (_document is null)
        {
            StatusMessage =
                "Keine Datei geladen";

            return;
        }

        try
        {
            int totalChanges = 0;

            AppendLog("");
            AppendLog("=== Transformation gestartet ===");
            AppendLog("");

            var context =  new RuleContext(_document);

            context.PlaceMappings =
                PlaceVariants
                    .Where(x =>
                        PlaceMappingHelper.IsCorrectionRequired(
                            x.Variante,
                            x.Korrekturwert)
                                || x.SplitResidence
                                || x.SplitOneTownMultipleAddresses)
                    .Select(x => new PlaceMapping
                    {
                        Variante = x.Variante,
                        Korrekturwert = x.Korrekturwert,
                        Ersetzungswert = x.Ersetzungswert,
                        SplitResidence = x.SplitResidence,
                        SplitOneTownMultipleAddresses = x.SplitOneTownMultipleAddresses
                    })
                    .ToList();

            foreach (var ruleVm in Rules)
            {
                if (!ruleVm.IsEnabled)
                    continue;

                var rule =
                    Activator.CreateInstance(
                        ruleVm.RuleType!)
                    as IGedcomRule;

                if (rule is null)
                    continue;

                AppendLog(
                    $"Regel: {ruleVm.Name}");

                var result =
                    rule.Apply(context);

                totalChanges += result.Changes;

                if (result.Messages.Count == 0)
                {
                    AppendLog(
                        $"  {result.Changes} Änderungen");
                }
                else
                {
                    foreach (var message in result.Messages)
                    {
                        AppendLog(
                            $"  {message.RecordId}: {message.Message}");
                    }

                    AppendLog(
                        $"  {result.Changes} Änderungen");
                }

                AppendLog("");
            }

            StatusMessage =
                $"{totalChanges} Änderungen durchgeführt";

            AppendLog(
                $"Gesamt: {totalChanges} Änderungen");

            AppendLog("");
            AppendLog(
                $"=== Transformation beendet ({DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}) ===");

            AnalyzePlacesInternal(false);
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Fehler: {ex.Message}";

            AppendLog(
                $"FEHLER: {ex.Message}");
        }
    }

    private void AppendLog(
        string text)
    {
        LogText += text + Environment.NewLine;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (_document is null)
        {
            StatusMessage =
                "Keine Datei geladen";

            return;
        }

        var file =
            await _fileDialogService
                .SaveGedcomFileAsync();

        if (string.IsNullOrWhiteSpace(file))
            return;

        var writer =
            new Gedcom7Writer();

        writer.Save(
            _document,
            file);

        StatusMessage =
            "Datei gespeichert";

        AppendLog(
            $"Datei gespeichert: {file}");
    }

    private void AnalyzePlacesInternal(
        bool updateStatusMessage)
    {
        if (_document is null)
            return;

        PlaceVariants.Clear();

        var service =
            new PlaceAnalysisService();

        var places =
            service.Analyze(_document)
                   .OrderBy(x => x.Variante)
                   .ThenByDescending(x => x.Anzahl);

        foreach (var place in places)
        {
            PlaceVariants.Add(
                new PlaceVariantViewModel
                {
                    IsSelected = place.IstResiMitKomma,

                    Variante = place.Variante,

                    Korrekturwert = place.Variante,

                    Ersetzungswert = string.Empty,

                    LocId = place.LocId,

                    Ortsdefinition = place.Ortsdefinition,

                    Anzahl = place.Anzahl,

                    IstResiMitKomma = place.IstResiMitKomma,

                    NurDefinition = place.NurDefinition,

                    SplitResidence = false,

                    SplitOneTownMultipleAddresses = false
                });
        }

        if (updateStatusMessage)
        {
            StatusMessage = $"{PlaceVariants.Count} Ortsvarianten analysiert";
        }
    }

    partial void OnFileNameChanged(string value)
    {
        OnPropertyChanged(nameof(WindowTitle));
    }

    [RelayCommand]
    private void AnalyzePlaces()
    {
        AnalyzePlacesInternal(true);
    }

    [RelayCommand]
    private void Analyze()
    {
        if (_document is null)
        {
            StatusMessage =
                "Keine Datei geladen";

            return;
        }

        LogText = "";

        var analyzer =
            new RuleAnalyzer();

        var results =
            analyzer.Analyze(_document);

        int total = 0;

        foreach (var result in results)
        {
            total += result.MatchCount;

            AppendLog(
                $"{result.RuleName}: {result.MatchCount} Treffer");
        }

        AppendLog("");
        AppendLog(
            $"Gesamt: {total} geplante Änderungen");

        StatusMessage =
            "Analyse abgeschlossen";
    }

    [RelayCommand]
    private async Task ExportPlaces()
    {
        if (PlaceVariants.Count == 0)
        {
            StatusMessage =
                "Keine Ortsanalyse vorhanden";

            return;
        }

        var file =
            await _fileDialogService
                .SaveCsvFileAsync();

        if (string.IsNullOrWhiteSpace(file))
            return;

        var service =
            new PlaceAnalysisService();

        service.ExportCsv(
            PlaceVariants
                .Select(x => new PlaceVariantInfo
                {
                    Variante = x.Variante,
                    LocId = x.LocId,
                    Ortsdefinition = x.Ortsdefinition,
                    Anzahl = x.Anzahl,
                    IstResiMitKomma = x.IstResiMitKomma,
                    NurDefinition = x.NurDefinition
                }),
            file);

        StatusMessage =
            "Ortsanalyse exportiert";

        AppendLog(
            $"Ortsanalyse exportiert: {file}");
    }

    [RelayCommand]
    private void SelectAllPlaces()
    {
        foreach (var place in PlaceVariants)
        {
            place.IsSelected = true;
        }
    }

    [RelayCommand]
    private void DeselectAllPlaces()
    {
        foreach (var place in PlaceVariants)
        {
            place.IsSelected = false;
        }
    }

    [RelayCommand]
    private async Task SavePlaceMappings()
    {
        var file =
            await _fileDialogService
                .SavePlaceMappingsFileAsync();

        if (string.IsNullOrWhiteSpace(file))
            return;

        var mappings =
            PlaceVariants
                .Select(x => new PlaceMapping
                {
                    Variante = x.Variante,
                    Korrekturwert = x.Korrekturwert,
                    Ersetzungswert = x.Ersetzungswert,
                    SplitResidence = x.SplitResidence,
                    SplitOneTownMultipleAddresses = x.SplitOneTownMultipleAddresses
                });

        var service =
            new PlaceMappingService();

        service.MergeSaveMappings(
            mappings,
            file);

        StatusMessage =
            "Ortszuordnungen gespeichert";
    }

    [RelayCommand]
    private async Task LoadPlaceMappings()
    {
        var file =
            await _fileDialogService
                .OpenPlaceMappingsFileAsync();

        if (string.IsNullOrWhiteSpace(file))
            return;

        var service =
            new PlaceMappingService();

        var mappings =
            service.LoadMappings(file);

        foreach (var mapping in mappings)
        {
            var variant =
                PlaceVariants
                    .FirstOrDefault(
                        x => string.Equals(
                            x.Variante,
                            mapping.Variante,
                            StringComparison.OrdinalIgnoreCase));

            if (variant is null)
                continue;

            variant.Korrekturwert =
                mapping.Korrekturwert;

            variant.Ersetzungswert =
                mapping.Ersetzungswert;

            variant.SplitResidence =
                mapping.SplitResidence;

            variant.SplitOneTownMultipleAddresses =
                mapping.SplitOneTownMultipleAddresses;
        }

        StatusMessage =
            $"{mappings.Count} Ortszuordnungen geladen";
    }

    [RelayCommand]
    private async Task SaveLog()
    {
        if (string.IsNullOrWhiteSpace(LogText))
        {
            StatusMessage =
                "Kein Protokoll vorhanden";

            return;
        }

        var file =
            await _fileDialogService
                .SaveLogFileAsync();

        if (string.IsNullOrWhiteSpace(file))
            return;

        File.WriteAllText(
            file,
            LogText);

        StatusMessage =
            "Protokoll gespeichert";

        AppendLog(
            $"Protokoll gespeichert: {file}");
    }

    [RelayCommand]
    private void DeselectAllRules()
    {
        foreach (var rule in Rules)
        {
            rule.IsEnabled = false;
        }
    }

    [RelayCommand]
    private void SelectAllRules()
    {
        foreach (var rule in Rules)
        {
            rule.IsEnabled = true;
        }
    }

    [RelayCommand]
    private async Task ShowAbout()
    {
        var window = new AboutWindow();

        window.DataContext =
            new AboutWindowViewModel(window);

        if (Application.Current?.ApplicationLifetime
                is IClassicDesktopStyleApplicationLifetime desktop
            && desktop.MainWindow is { } mainWindow)
        {
            await window.ShowDialog(mainWindow);
        }
    }
}