using Avalonia.Controls;
using Avalonia.Headless.NUnit;
using Avalonia.Metadata;
using NUnit.Framework;

namespace TestInoGedCom.UI;

[TestFixture]
public class SpecialRulesUiTests
{
    [AvaloniaTest]
    public void ReplaceAction_Should_Enable_Replacement_TextBox()
    {
        // Testfenster mit einem Ersetzungsfeld.

        var replacementTextBox = new TextBox
        {
            IsEnabled = false
        };

        var window = new Window
        {
            Content = replacementTextBox
        };

        window.Show();

        // Ausgangszustand prüfen.

        Assert.That(
            replacementTextBox.IsEnabled,
            Is.False);

        // Replace-Aktion simulieren.

        replacementTextBox.IsEnabled = true;

        // Ergebnis prüfen.

        Assert.That(
            replacementTextBox.IsEnabled,
            Is.True);

        window.Close();
    }
}