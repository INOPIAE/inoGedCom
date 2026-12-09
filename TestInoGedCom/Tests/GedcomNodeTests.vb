Imports inoGedCom.Core.Models
Imports NUnit.Framework

Namespace Tests

    Public Class GedcomNodeTests

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub GetRootRecord_Should_Return_Record()

            Dim record As New GedcomRecord With {
                .XRefId = "@I1@",
                .Tag = "INDI"
            }

            Dim resi As New GedcomNode With {
                .Tag = "RESI"
            }

            Dim plac As New GedcomNode With {
                .Tag = "PLAC"
            }

            record.AddChild(resi)
            resi.AddChild(plac)

            Dim result =
                plac.GetRootRecord()

            Assert.That(
                result,
                [Is].SameAs(record))

        End Sub

        <Test>
        Public Sub GetRootRecord_Should_Return_Record_For_Direct_Child()

            Dim record As New GedcomRecord With {
                .XRefId = "@I1@",
                .Tag = "INDI"
            }

            Dim note As New GedcomNode With {
                .Tag = "NOTE"
            }

            record.AddChild(note)

            Dim result =
                note.GetRootRecord()

            Assert.That(
                result,
                [Is].SameAs(record))

        End Sub

    End Class

End Namespace
