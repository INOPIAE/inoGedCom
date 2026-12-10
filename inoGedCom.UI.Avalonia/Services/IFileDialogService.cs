using System.Threading.Tasks;

namespace inoGedCom.UI.Avalonia.Services;

public interface IFileDialogService
{
    Task<string?> OpenGedcomFileAsync();

    Task<string?> SaveGedcomFileAsync();

    Task<string?> SaveCsvFileAsync();

    Task<string?> SavePlaceMappingsFileAsync();

    Task<string?> OpenPlaceMappingsFileAsync();

    Task<string?> SaveLogFileAsync();
}