using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using inoGedCom.Core;
using inoGedCom.Core.Interfaces;
using inoGedCom.Core.Models;
using inoGedCom.Core.Parser;
using inoGedCom.Core.Rules;
using inoGedCom.Core.Services;
using inoGedCom.Core.Writer;
using inoGedCom.UI.Avalonia.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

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
                IsEnabled = true,
                RuleType = typeof(WidowedNameRule)
            });

        Rules.Add(
            new RuleItemViewModel
            {
                Name = "Name nach Scheidung",
                Description = "gesch. → TYPE DIVORCED",
                IsEnabled = true,
                RuleType = typeof(DivorcedNameRule)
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
            var engine = new RuleEngine();

            foreach (var ruleVm in Rules)
            {
                if (!ruleVm.IsEnabled)
                    continue;

                var rule =
                    Activator.CreateInstance(
                        ruleVm.RuleType!)
                    as IGedcomRule;

                if (rule is not null)
                {
                    engine.AddRule(rule);
                }
            }

            var result =
                engine.Execute(_document);

            AppendLog($"{result.Changes} Änderungen durchgeführt");

            foreach (var message in result.Messages)
            {
                AppendLog($"{message.RecordId}: {message.Message}");
            }

            StatusMessage = $"{result.Changes} Änderungen durchgeführt";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fehler: {ex.Message}";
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

    [RelayCommand]
    private void Analyze()
    {
        if (_document is null)
        {
            StatusMessage = "Keine Datei geladen";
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
}