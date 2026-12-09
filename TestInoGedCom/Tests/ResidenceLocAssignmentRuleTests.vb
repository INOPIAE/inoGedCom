Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports NUnit.Framework

Namespace Tests

    Public Class ResidenceLocAssignmentRuleTests

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub Rule_Should_Add_Loc_To_Residence()

            Dim document As New GedcomDocument()

            Dim location As New GedcomRecord With {
        .XRefId = "@P1103@",
        .Tag = "_LOC"
    }

            location.AddChild(
        New GedcomNode With {
            .Tag = "NAME",
            .Value = "Aarhaus"
        })

            document.Records.Add(location)

            Dim indi As New GedcomRecord With {
        .XRefId = "@I1@",
        .Tag = "INDI"
    }

            Dim resi As New GedcomNode With {
        .Tag = "RESI"
    }

            Dim plac As New GedcomNode With {
        .Tag = "PLAC",
        .Value = "Aarhaus"
    }

            resi.AddChild(plac)
            indi.AddChild(resi)

            document.Records.Add(indi)

            Dim rule As New ResidenceLocAssignmentRule()

            Dim result =
        rule.Apply(
            New RuleContext(document))

            Dim locNode =
        plac.FindFirstChild("_LOC")

            Assert.That(
        result.Changes,
        [Is].EqualTo(1))

            Assert.That(
        locNode,
        [Is].Not.Null)

            Assert.That(
        locNode.Value,
        [Is].EqualTo("@P1103@"))

        End Sub

        <Test>
        Public Sub Rule_Should_Not_Add_Duplicate_Loc()

            Dim document As New GedcomDocument()

            Dim location As New GedcomRecord With {
                .XRefId = "@P1103@",
                .Tag = "_LOC"
            }

            location.AddChild(
                New GedcomNode With {
                    .Tag = "NAME",
                    .Value = "Aarhaus"
                })

            document.Records.Add(location)

            Dim indi As New GedcomRecord With {
                .XRefId = "@I1@",
                .Tag = "INDI"
            }

            Dim resi As New GedcomNode With {
                .Tag = "RESI"
            }

            Dim plac As New GedcomNode With {
                .Tag = "PLAC",
                .Value = "Aarhaus"
            }

            plac.AddChild(
                New GedcomNode With {
                    .Tag = "_LOC",
                    .Value = "@P1103@"
                })

            resi.AddChild(plac)

            indi.AddChild(resi)

            document.Records.Add(indi)

            Dim rule As New ResidenceLocAssignmentRule()

            Dim result =
                rule.Apply(
                    New RuleContext(document))

            Assert.That(
                result.Changes,
                [Is].EqualTo(0))

        End Sub

        <Test>
        Public Sub Rule_Should_Ignore_Unknown_Place()

            Dim document As New GedcomDocument()

            Dim indi As New GedcomRecord With {
                .XRefId = "@I1@",
                .Tag = "INDI"
            }

            Dim resi As New GedcomNode With {
                .Tag = "RESI"
            }

            Dim plac As New GedcomNode With {
                .Tag = "PLAC",
                .Value = "Unbekannter Ort"
            }

            resi.AddChild(plac)

            indi.AddChild(resi)

            document.Records.Add(indi)

            Dim rule As New ResidenceLocAssignmentRule()

            Dim result =
                rule.Apply(
                    New RuleContext(document))

            Assert.That(
                result.Changes,
                [Is].EqualTo(0))

            Assert.That(
                plac.FindFirstChild("_LOC"),
                [Is].Null)

        End Sub
    End Class

End Namespace
