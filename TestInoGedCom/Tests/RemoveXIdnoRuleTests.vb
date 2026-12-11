Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports NUnit.Framework
Imports TestInoGedCom.Rules

Namespace Tests

    Public Class RemoveXIdnoRuleTests

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub Apply_Should_Remove_Idno_Starting_With_X()

            Dim document As New GedcomDocument()

            Dim indi As New GedcomRecord With {
        .Tag = "INDI",
        .XRefId = "@I1@"
    }

            indi.AddChild(
        New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "X12345"
        })

            indi.AddChild(
        New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "4711"
        })

            document.Records.Add(indi)

            Dim rule As New RemoveXIdnoRule()

            Dim result = rule.Apply(
        New RuleContext(document))

            Dim idnos = indi.FindChildren("IDNO")

            Assert.That(idnos.Count, [Is].EqualTo(1))
            Assert.That(idnos(0).Value, [Is].EqualTo("4711"))
            Assert.That(result.Changes, [Is].EqualTo(1))

        End Sub

    End Class

End Namespace
