using Avalonia.Interactivity;
using Avalonia.Controls;

namespace inoGedCom.UI.Avalonia.Views;

public partial class ConfirmNodeChangesWindow : Window
{
    public ConfirmNodeChangesWindow()
    {
        InitializeComponent();
    }

    public ConfirmNodeChangesWindow(
        int selectedCount,
        int deleteNodeCount,
        bool isDelete)
        : this()
    {
        var message = this.FindControl<TextBlock>("MessageText");
        var confirmButton = this.FindControl<Button>("ConfirmButton");

        if (message is not null)
        {
            message.Text = isDelete
                ? $"{selectedCount} geprüfte Einträge mit insgesamt " +
                  $"{deleteNodeCount} GEDCOM-Knoten endgültig aus dem " +
                  "geladenen Dokument entfernen?"
                : $"{selectedCount} geprüfte Einträge verändern?";
        }

        if (confirmButton is not null)
        {
            confirmButton.Content = isDelete
                ? "Einträge löschen"
                : "Änderungen ausführen";
        }
    }

    private void Confirm_Click(
        object? sender,
        RoutedEventArgs e)
    {
        Close(true);
    }

    private void Cancel_Click(
        object? sender,
        RoutedEventArgs e)
    {
        Close(false);
    }
}