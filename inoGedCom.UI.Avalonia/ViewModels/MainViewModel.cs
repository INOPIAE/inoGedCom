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
using inoGedCom.Core.Enums;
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

    // ============================================================
    // Spezielle Regeln: IDNO
    // ============================================================

    /// <summary>
    /// GEDCOM-Tag, das verarbeitet werden soll.
    /// Zunächst ausschließlich IDNO.
    /// </summary>
    [ObservableProperty]
    private string nodeTargetTag = "IDNO";

    /// <summary>
    /// Suchart für den Knotenwert.
    /// </summary>
    [ObservableProperty]
    private NodeMatchType selectedNodeMatchType =
        NodeMatchType.Contains;

    /// <summary>
    /// Suchmuster mit * und ? als Platzhalter.
    /// </summary>
    [ObservableProperty]
    private string nodeSearchPattern = "";

    /// <summary>
    /// Groß- und Kleinschreibung ignorieren.
    /// </summary>
    [ObservableProperty]
    private bool nodeIgnoreCase = true;

    /// <summary>
    /// Gewünschte Aktion.
    /// </summary>
    [ObservableProperty]
    private NodeActionType selectedNodeActionType =
        NodeActionType.Delete;

    /// <summary>
    /// Neuer Wert bei der Aktion Replace.
    /// Unterstützt {1}, {2} usw.
    /// </summary>
    [ObservableProperty]
    private string nodeReplacementValue = "";

    /// <summary>
    /// Aktuell ausgewählter Treffer im Vorschau-DataGrid.
    /// </summary>
    [ObservableProperty]
    private NodeRulePreviewItem? selectedNodePreviewItem;

    /// <summary>
    /// Anzahl der gefundenen IDNO-Einträge.
    /// </summary>
    [ObservableProperty]
    private int nodePreviewMatchCount;

    /// <summary>
    /// Anzahl der Unterknoten aller Treffer.
    /// </summary>
    [ObservableProperty]
    private int nodePreviewChildCount;

    /// <summary>
    /// Anzahl der Knoten, die bei einer
    /// Löschaktion insgesamt entfernt würden.
    /// </summary>
    [ObservableProperty]
    private int nodePreviewDeleteCount;

    /// <summary>
    /// Statusmeldung des Kontrolllaufs.
    /// </summary>
    [ObservableProperty]
    private string nodePreviewStatus = "Noch kein Kontrolllauf durchgeführt.";

    /// <summary>
    /// Gibt an, ob ein gültiges Vorschauergebnis vorliegt.
    /// </summary>
    [ObservableProperty]
    private bool hasNodePreview;

    /// <summary>
    /// Verfügbare Sucharten.
    /// </summary>
    public Array NodeMatchTypes =>
        Enum.GetValues(typeof(NodeMatchType));

    /// <summary>
    /// Verfügbare Aktionen.
    /// </summary>
    public Array NodeActionTypes =>
        Enum.GetValues(typeof(NodeActionType));

    /// <summary>
    /// Zeigt an, ob ein Ersetzungswert benötigt wird.
    /// </summary>
    public bool IsNodeReplacementEnabled =>
        SelectedNodeActionType == NodeActionType.Replace;

    public ObservableCollection<RuleItemViewModel> Rules { get; } =
        new();

    public ObservableCollection<PlaceVariantViewModel> PlaceVariants { get; } =
        new();

    // ============================================================
    // Spezielle Regeln: Kontrolllauf
    // ============================================================

    /// <summary>
    /// Treffer des letzten IDNO-Kontrolllaufs.
    /// </summary>
    public ObservableCollection<NodeRulePreviewItem> NodePreviewItems { get; } =
        new();

    /// <summary>
    /// Ergebnis des letzten Kontrolllaufs.
    /// Wird später für die bestätigte Ausführung benötigt.
    /// </summary>
    private NodeRulePreviewResult? _nodePreviewResult;
    public string WindowTitle =>
    string.IsNullOrWhiteSpace(FileName)
        ? "inoGedCom"
        : $"inoGedCom - {System.IO.Path.GetFileName(FileName)} ({FileName})";

    /// <summary>
    /// Vollständige GEDCOM-Darstellung des
    /// aktuell ausgewählten Treffers.
    /// </summary>
    public string SelectedNodeGedcomPreview =>
        SelectedNodePreviewItem?.GedcomPreview
        ?? string.Empty;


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


    /// <summary>
    /// Erstellt die Regeldefinition aus den aktuellen
    /// Eingaben im Tab "Spezielle Regeln".
    /// </summary>
    private NodeRuleDefinition CreateNodeRuleDefinition()
    {
        return new NodeRuleDefinition
        {
            IsEnabled = true,

            TargetTag = NodeTargetTag,

            MatchType = SelectedNodeMatchType,

            SearchPattern = NodeSearchPattern,

            IgnoreCase = NodeIgnoreCase,

            ActionType = SelectedNodeActionType,

            ReplacementValue = NodeReplacementValue
        };
    }

    partial void OnSelectedNodePreviewItemChanged(
    NodeRulePreviewItem? value)
    {
        OnPropertyChanged(
            nameof(SelectedNodeGedcomPreview));
    }

    /// <summary>
    /// Führt einen lesenden Kontrolllauf für
    /// die konfigurierte IDNO-Regel durch.
    /// </summary>
    [RelayCommand]
    private void PreviewNodeRule()
    {
        if (_document is null)
        {
            NodePreviewStatus = "Keine GEDCOM-Datei geladen.";
            StatusMessage = NodePreviewStatus;
            return;
        }

        try
        {
            // Vorherige Vorschau verwerfen.

            _nodePreviewResult = null;

            NodePreviewItems.Clear();

            SelectedNodePreviewItem = null;

            NodePreviewMatchCount = 0;
            NodePreviewChildCount = 0;
            NodePreviewDeleteCount = 0;

            HasNodePreview = false;

            // Aktuelle Regeldefinition aus dem UI erstellen.

            var definition =
                CreateNodeRuleDefinition();

            // Kontrolllauf durchführen.
            // Analyze verändert keine GEDCOM-Daten.

            var service =
                new NodeRulePreviewService();

            var result =
                service.Analyze(
                    _document,
                    definition);

            // Ergebnis speichern.

            _nodePreviewResult = result;

            // Treffer in die UI übernehmen.

            foreach (var item in result.Items)
            {
                NodePreviewItems.Add(item);
            }

            // Statistik übernehmen.

            NodePreviewMatchCount =
                result.MatchCount;

            NodePreviewChildCount =
                result.ChildNodeCount;

            NodePreviewDeleteCount =
                result.TotalDeleteNodeCount;

            HasNodePreview = true;

            // Ersten Treffer automatisch auswählen.

            SelectedNodePreviewItem =
                NodePreviewItems.FirstOrDefault();

            // Status aktualisieren.

            NodePreviewStatus =
                $"{result.MatchCount} IDNO-Treffer gefunden.";

            StatusMessage =
                "IDNO-Kontrolllauf abgeschlossen.";

            // Protokoll ergänzen.

            AppendLog("");
            AppendLog("=== IDNO-Kontrolllauf ===");

            AppendLog(
                $"Suchmuster: {definition.SearchPattern}");

            AppendLog(
                $"Suchart: {definition.MatchType}");

            AppendLog(
                $"Aktion: {definition.ActionType}");

            AppendLog(
                $"Treffer: {result.MatchCount}");

            AppendLog(
                $"Unterknoten: {result.ChildNodeCount}");

            if (definition.ActionType == NodeActionType.Delete)
            {
                AppendLog(
                    $"Zu löschende Knoten: {result.TotalDeleteNodeCount}");
            }

            AppendLog(
                "Kontrolllauf abgeschlossen. Keine Daten verändert.");
        }
        catch (Exception ex)
        {
            _nodePreviewResult = null;

            NodePreviewItems.Clear();

            SelectedNodePreviewItem = null;

            HasNodePreview = false;

            NodePreviewMatchCount = 0;
            NodePreviewChildCount = 0;
            NodePreviewDeleteCount = 0;

            NodePreviewStatus =
                $"Fehler beim Kontrolllauf: {ex.Message}";

            StatusMessage = NodePreviewStatus;

            AppendLog(
                $"FEHLER IDNO-Kontrolllauf: {ex.Message}");
        }
    }

    private void InvalidateNodePreview()
    {
        _nodePreviewResult = null;

        NodePreviewItems.Clear();

        SelectedNodePreviewItem = null;

        NodePreviewMatchCount = 0;
        NodePreviewChildCount = 0;
        NodePreviewDeleteCount = 0;

        HasNodePreview = false;

        NodePreviewStatus =
            "Regel geändert. Bitte Kontrolllauf erneut durchführen.";
    }

    partial void OnNodeSearchPatternChanged(string value)
    {
        InvalidateNodePreview();
    }

    partial void OnSelectedNodeMatchTypeChanged(NodeMatchType value)
    {
        InvalidateNodePreview();
    }

    partial void OnSelectedNodeActionTypeChanged(NodeActionType value)
    {
        OnPropertyChanged(
            nameof(IsNodeReplacementEnabled));

        InvalidateNodePreview();
    }

    partial void OnNodeIgnoreCaseChanged(bool value)
    {
        InvalidateNodePreview();
    }

    partial void OnNodeReplacementValueChanged(string value)
    {
        InvalidateNodePreview();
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

    /// <summary>
    /// Führt ausschließlich zuvor geprüfte und
    /// ausdrücklich bestätigte GEDCOM-Knotenänderungen aus.
    /// </summary>
    [RelayCommand]
    private async Task ExecuteNodeRule()
    {
        if (_document is null)
        {
            StatusMessage = "Keine GEDCOM-Datei geladen.";
            return;
        }

        if (_nodePreviewResult is null || !HasNodePreview)
        {
            StatusMessage =
                "Bitte zuerst einen Kontrolllauf durchführen.";

            return;
        }

        var selectedItems = _nodePreviewResult.Items
            .Where(x => x.IsSelected)
            .ToList();

        if (selectedItems.Count == 0)
        {
            StatusMessage =
                "Keine Treffer zur Verarbeitung ausgewählt.";

            return;
        }

        // Die Regeldefinition wird erneut aus den
        // aktuellen UI-Einstellungen erstellt.
        var definition = CreateNodeRuleDefinition();

        // Vor dem Bestätigungsdialog prüfen, ob
        // Dokument und Regelkonfiguration unverändert sind.
        var previewService = new NodeRulePreviewService();

        if (!previewService.IsPreviewCurrent(
                _document,
                _nodePreviewResult))
        {
            InvalidateNodePreview();

            StatusMessage =
                "Das Dokument wurde verändert. " +
                "Bitte den Kontrolllauf wiederholen.";

            return;
        }

        if (!string.Equals(
                previewService.CalculateRuleFingerprint(definition),
                _nodePreviewResult.RuleFingerprint,
                StringComparison.Ordinal))
        {
            InvalidateNodePreview();

            StatusMessage =
                "Die Regelkonfiguration wurde verändert. " +
                "Bitte den Kontrolllauf wiederholen.";

            return;
        }

        // Tatsächlich ausgewählte Unterknoten zählen.
        int selectedChildCount =
            selectedItems.Sum(x => x.ChildNodeCount);

        int totalDeleteNodes =
            definition.ActionType == NodeActionType.Delete
                ? selectedItems.Count + selectedChildCount
                : 0;

        // Hauptfenster ermitteln.
        if (Application.Current?.ApplicationLifetime
            is not IClassicDesktopStyleApplicationLifetime desktop ||
            desktop.MainWindow is null)
        {
            StatusMessage =
                "Das Hauptfenster konnte nicht ermittelt werden.";

            return;
        }

        // Ausdrückliche Benutzerbestätigung einholen.
        var confirmWindow = new ConfirmNodeChangesWindow(
            selectedItems.Count,
            totalDeleteNodes,
            definition.ActionType == NodeActionType.Delete);

        bool confirmed =
            await confirmWindow.ShowDialog<bool>(
                desktop.MainWindow);

        if (!confirmed)
        {
            StatusMessage = "Ausführung abgebrochen.";
            return;
        }

        try
        {
            // Erst nach der Bestätigung freigeben.
            _nodePreviewResult.IsConfirmed = true;

            var rule = new GedcomNodeTransformationRule();

            // Die Core-Regel prüft unmittelbar vor
            // der Ausführung erneut alle Fingerabdrücke
            // und die Integrität der Trefferliste.
            var result = rule.ExecuteConfirmed(
                _document,
                definition,
                _nodePreviewResult);

            AppendLog("");
            AppendLog("=== Spezielle GEDCOM-Regel ausgeführt ===");

            foreach (var message in result.Messages)
            {
                AppendLog(
                    $"{message.RecordId}: {message.Message}");
            }

            AppendLog(
                $"Gesamt: {result.Changes} Änderungen");

            StatusMessage =
                $"{result.Changes} spezielle Änderungen durchgeführt.";

            // Vorschau nach Ausführung verwerfen.
            InvalidateNodePreview();

            // Ortsanalyse aktualisieren.
            AnalyzePlacesInternal(false);
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Fehler bei der Regelausführung: {ex.Message}";

            AppendLog(
                $"FEHLER spezielle Regel: {ex.Message}");

            InvalidateNodePreview();
        }
    }
}