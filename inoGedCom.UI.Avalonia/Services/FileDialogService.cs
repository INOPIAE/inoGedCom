using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System.Linq;
using System.Threading.Tasks;

namespace inoGedCom.UI.Avalonia.Services;

public class FileDialogService : IFileDialogService
{
    private readonly Window _window;

    public FileDialogService(Window window)
    {
        _window = window;
    }

    public async Task<string?> OpenGedcomFileAsync()
    {
        var files = await _window.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "GEDCOM-Datei öffnen",
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType("GEDCOM")
                    {
                        Patterns = ["*.ged"]
                    }
                ]
            });

        return files.FirstOrDefault()?.Path.LocalPath;
    }

    public async Task<string?> SaveGedcomFileAsync()
    {
        var file =
            await _window.StorageProvider.SaveFilePickerAsync(
                new FilePickerSaveOptions
                {
                    Title = "GEDCOM-Datei speichern",

                    SuggestedFileName =
                        "output.ged"
                });

        return file?.Path.LocalPath;
    }

    public async Task<string?> SaveCsvFileAsync()
    {
        var file =
            await _window.StorageProvider
                .SaveFilePickerAsync(
                    new FilePickerSaveOptions
                    {
                        Title = "Ortsanalyse exportieren",

                        SuggestedFileName =
                            "Ortsanalyse.csv",

                        FileTypeChoices =
                        [
                            new FilePickerFileType(
                            "CSV-Datei")
                        {
                            Patterns =
                            [
                                "*.csv"
                            ]
                        }
                        ]
                    });

        return file?.Path.LocalPath;
    }

    public async Task<string?> SavePlaceMappingsFileAsync()
    {
        var file =
            await _window.StorageProvider
                .SaveFilePickerAsync(
                    new FilePickerSaveOptions
                    {
                        Title =
                            "Ortszuordnungen speichern",

                        SuggestedFileName =
                            "PlaceMappings.xml",

                        FileTypeChoices =
                        [
                            new FilePickerFileType(
                            "XML-Datei")
                        {
                            Patterns =
                            [
                                "*.xml"
                            ]
                        }
                        ]
                    });

        return file?.Path.LocalPath;
    }
    public async Task<string?> OpenPlaceMappingsFileAsync()
    {
        var files =
            await _window.StorageProvider
                .OpenFilePickerAsync(
                    new FilePickerOpenOptions
                    {
                        Title =
                            "Ortszuordnungen öffnen",

                        AllowMultiple = false,

                        FileTypeFilter =
                        [
                            new FilePickerFileType(
                            "XML-Datei")
                        {
                            Patterns =
                            [
                                "*.xml"
                            ]
                        }
                        ]
                    });

        return files.Count > 0
            ? files[0].Path.LocalPath
            : null;
    }

    public async Task<string?> SaveLogFileAsync()
    {
        var file =
            await _window.StorageProvider
                .SaveFilePickerAsync(
                    new FilePickerSaveOptions
                    {
                        Title = "Protokoll speichern",

                        SuggestedFileName =
                            "inoGedCom-Log.txt",

                        FileTypeChoices =
                        [
                            new FilePickerFileType(
                            "Textdatei")
                        {
                            Patterns =
                            [
                                "*.txt"
                            ]
                        }
                        ]
                    });

        return file?.Path.LocalPath;
    }

}