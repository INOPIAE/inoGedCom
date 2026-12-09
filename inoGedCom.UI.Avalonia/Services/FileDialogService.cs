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
}