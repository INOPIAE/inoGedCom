Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports NUnit.Framework

<TestFixture>
Public Class WhitespaceCleanupRuleTests

    <Test>
    Public Sub Should_Remove_Leading_And_Trailing_Whitespace()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim nameNode As New GedcomNode With {
            .Tag = "NAME",
            .Value = "  Hans Müller  "
        }

        indi.AddChild(nameNode)

        document.Records.Add(indi)

        Dim rule As New WhitespaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            nameNode.Value,
            [Is].EqualTo(
                "Hans Müller"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Should_Remove_Duplicate_Whitespace()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim nameNode As New GedcomNode With {
            .Tag = "NAME",
            .Value = "Hans    Joachim     Müller"
        }

        indi.AddChild(nameNode)

        document.Records.Add(indi)

        Dim rule As New WhitespaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            nameNode.Value,
            [Is].EqualTo(
                "Hans Joachim Müller"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Should_Cleanup_Place()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim placNode As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "  Bad   Lauterberg  "
        }

        indi.AddChild(placNode)

        document.Records.Add(indi)

        Dim rule As New WhitespaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            placNode.Value,
            [Is].EqualTo(
                "Bad Lauterberg"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Should_Cleanup_Address()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim addrNode As New GedcomNode With {
            .Tag = "ADDR",
            .Value = " Hauptstraße    67 "
        }

        indi.AddChild(addrNode)

        document.Records.Add(indi)

        Dim rule As New WhitespaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            addrNode.Value,
            [Is].EqualTo(
                "Hauptstraße 67"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Should_Not_Modify_Note()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim noteNode As New GedcomNode With {
            .Tag = "NOTE",
            .Value = "Text    mit    Absicht"
        }

        indi.AddChild(noteNode)

        document.Records.Add(indi)

        Dim rule As New WhitespaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            noteNode.Value,
            [Is].EqualTo(
                "Text    mit    Absicht"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Not_Modify_Clean_Value()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim placNode As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Osterode"
        }

        indi.AddChild(placNode)

        document.Records.Add(indi)

        Dim rule As New WhitespaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            placNode.Value,
            [Is].EqualTo(
                "Osterode"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Handle_Empty_String()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim nameNode As New GedcomNode With {
            .Tag = "NAME",
            .Value = ""
        }

        indi.AddChild(nameNode)

        document.Records.Add(indi)

        Dim rule As New WhitespaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            nameNode.Value,
            [Is].EqualTo(""))

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Handle_Nothing_Value()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim nameNode As New GedcomNode With {
            .Tag = "NAME",
            .Value = Nothing
        }

        indi.AddChild(nameNode)

        document.Records.Add(indi)

        Dim rule As New WhitespaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            nameNode.Value,
            [Is].Null)

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Cleanup_Multiple_Nodes()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim nameNode As New GedcomNode With {
            .Tag = "NAME",
            .Value = "  Hans    Müller  "
        }

        Dim placNode As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "  Bad   Lauterberg  "
        }

        Dim addrNode As New GedcomNode With {
            .Tag = "ADDR",
            .Value = " Hauptstraße    67 "
        }

        indi.AddChild(nameNode)
        indi.AddChild(placNode)
        indi.AddChild(addrNode)

        document.Records.Add(indi)

        Dim rule As New WhitespaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            nameNode.Value,
            [Is].EqualTo("Hans Müller"))

        Assert.That(
            placNode.Value,
            [Is].EqualTo("Bad Lauterberg"))

        Assert.That(
            addrNode.Value,
            [Is].EqualTo("Hauptstraße 67"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(3))

    End Sub

End Class
