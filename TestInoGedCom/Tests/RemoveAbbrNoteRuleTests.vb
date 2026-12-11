Imports NUnit.Framework
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules


Namespace Tests

    Public Class RemoveAbbrNoteRuleTests

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub Apply_Should_Remove_Abbr_Note()

            Dim document As New GedcomDocument()

            Dim indi As New GedcomRecord With {
        .Tag = "INDI",
        .XRefId = "@I1@"
    }

            Dim note As New GedcomNode With {
        .Level = 2,
        .Tag = "NOTE",
        .Value = "ABBR Uthmöden,Börde,Sachsen-Anhalt,Deutschland,39345,"
    }

            note.AddChild(
        New GedcomNode With {
            .Level = 3,
            .Tag = "CONT",
            .Value = "ABBR Uthmöden,Börde,Sachsen-Anhalt,Deutschland,39345,"
        })

            indi.AddChild(note)

            document.Records.Add(indi)

            Dim rule As New RemoveAbbrNoteRule()

            Dim result = rule.Apply(New RuleContext(document))

            Assert.That(indi.FindChildren("NOTE").Count, [Is].EqualTo(0))

            Assert.That(result.Changes, [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub Apply_Should_Remove_Abbr_Note_With_Multiple_Cont_Lines()

            Dim document As New GedcomDocument()

            Dim indi As New GedcomRecord With {
                .Tag = "INDI",
                .XRefId = "@I1@"
            }

            Dim note As New GedcomNode With {
                .Level = 2,
                .Tag = "NOTE",
                .Value = "ABBR Uthmöden,Börde,Sachsen-Anhalt,Deutschland,39345,"
            }

            note.AddChild(
                New GedcomNode With {
                    .Level = 3,
                    .Tag = "CONT",
                    .Value = "ABBR Teil 1"
                })

            note.AddChild(
                New GedcomNode With {
                    .Level = 3,
                    .Tag = "CONT",
                    .Value = "ABBR Teil 2"
                })

            note.AddChild(
                New GedcomNode With {
                    .Level = 3,
                    .Tag = "CONT",
                    .Value = "ABBR Teil 3"
                })

            indi.AddChild(note)

            document.Records.Add(indi)

            Dim rule As New RemoveAbbrNoteRule()

            Dim result = rule.Apply(
                New RuleContext(document))

            Assert.That(
                indi.FindChildren("NOTE").Count,
                [Is].EqualTo(0))

            Assert.That(
                result.Changes,
                [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub Apply_Should_Remove_Note_When_First_Cont_Starts_With_Abbr()

            Dim document As New GedcomDocument()

            Dim indi As New GedcomRecord With {
                .Tag = "INDI",
                .XRefId = "@I1@"
            }

            Dim note As New GedcomNode With {
                .Level = 2,
                .Tag = "NOTE",
                .Value = String.Empty
            }

            note.AddChild(
                New GedcomNode With {
                    .Level = 3,
                    .Tag = "CONT",
                    .Value = "ABBR Etingen,Börde,Sachsen-Anhalt,Deutschland,39359,"
                })

            note.AddChild(
                New GedcomNode With {
                    .Level = 3,
                    .Tag = "CONT",
                    .Value = "weitere Zeile"
                })

            note.AddChild(
                New GedcomNode With {
                    .Level = 3,
                    .Tag = "CONT",
                    .Value = "noch eine Zeile"
                })

            indi.AddChild(note)

            document.Records.Add(indi)

            Dim rule As New RemoveAbbrNoteRule()

            Dim result = rule.Apply(
                New RuleContext(document))

            Assert.That(
                indi.FindChildren("NOTE").Count,
                [Is].EqualTo(0))

            Assert.That(
                result.Changes,
                [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub Apply_Should_Not_Remove_Normal_Note_With_Cont_Lines()

            Dim document As New GedcomDocument()

            Dim indi As New GedcomRecord With {
                .Tag = "INDI",
                .XRefId = "@I1@"
            }

            Dim note As New GedcomNode With {
                .Level = 2,
                .Tag = "NOTE",
                .Value = "Geburtsort unsicher"
            }

            note.AddChild(
                New GedcomNode With {
                    .Level = 3,
                    .Tag = "CONT",
                    .Value = "Weitere Informationen"
                })

            indi.AddChild(note)

            document.Records.Add(indi)

            Dim rule As New RemoveAbbrNoteRule()

            Dim result = rule.Apply(
                New RuleContext(document))

            Assert.That(
                indi.FindChildren("NOTE").Count,
                [Is].EqualTo(1))

            Assert.That(
                result.Changes,
                [Is].EqualTo(0))

        End Sub

    End Class

End Namespace
