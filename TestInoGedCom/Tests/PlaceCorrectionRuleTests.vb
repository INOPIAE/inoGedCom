Imports System.Collections.Generic
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports NUnit.Framework

<TestFixture>
Public Class PlaceCorrectionRuleTests

    <Test>
    Public Sub Should_Correct_Place()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "0sterode"
        }

        indi.AddChild(plac)

        document.Records.Add(indi)

        Dim context As New RuleContext(
            document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Osterode"
            })

        Dim rule As New PlaceCorrectionRule()

        Dim result =
            rule.Apply(context)

        Assert.That(
            plac.Value,
            [Is].EqualTo("Osterode"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Should_Ignore_Unknown_Place()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Osterode"
        }

        indi.AddChild(plac)

        document.Records.Add(indi)

        Dim context As New RuleContext(
            document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        Dim rule As New PlaceCorrectionRule()

        Dim result =
            rule.Apply(context)

        Assert.That(
            plac.Value,
            [Is].EqualTo("Osterode"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Correct_Multiple_Places()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim plac1 As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "0sterode"
        }

        Dim plac2 As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach HS.Nr 14"
        }

        indi.AddChild(plac1)
        indi.AddChild(plac2)

        document.Records.Add(indi)

        Dim context As New RuleContext(
            document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Osterode"
            })

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "Lerbach HS.Nr 14",
                .Korrekturwert = "Lerbach, Hs.Nr. 14"
            })

        Dim rule As New PlaceCorrectionRule()

        Dim result =
            rule.Apply(context)

        Assert.That(
            plac1.Value,
            [Is].EqualTo("Osterode"))

        Assert.That(
            plac2.Value,
            [Is].EqualTo("Lerbach, Hs.Nr. 14"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(2))

    End Sub

    <Test>
    Public Sub Should_Ignore_Duplicate_Mappings()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "0sterode"
        }

        indi.AddChild(plac)

        document.Records.Add(indi)

        Dim context As New RuleContext(
            document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Osterode"
            })

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Osterode"
            })

        Dim rule As New PlaceCorrectionRule()

        Assert.DoesNotThrow(
            Sub()
                rule.Apply(context)
            End Sub)

    End Sub

    <Test>
    Public Sub Should_Not_Change_When_Correction_Equals_Original()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Osterode"
        }

        indi.AddChild(plac)

        document.Records.Add(indi)

        Dim context As New RuleContext(
            document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "Osterode",
                .Korrekturwert = "Osterode"
            })

        Dim rule As New PlaceCorrectionRule()

        Dim result =
            rule.Apply(context)

        Assert.That(
            plac.Value,
            [Is].EqualTo("Osterode"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Handle_Empty_Mapping_List()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "0sterode"
        }

        indi.AddChild(plac)

        document.Records.Add(indi)

        Dim context As New RuleContext(
            document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        Dim rule As New PlaceCorrectionRule()

        Dim result =
            rule.Apply(context)

        Assert.That(
            plac.Value,
            [Is].EqualTo("0sterode"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Ignore_Duplicate_Keys_With_Same_Correction()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "0sterode"
        }

        indi.AddChild(plac)

        document.Records.Add(indi)

        Dim context As New RuleContext(
            document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Osterode"
            })

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Osterode"
            })

        Dim rule As New PlaceCorrectionRule()

        Assert.DoesNotThrow(
            Sub()
                rule.Apply(context)
            End Sub)

        Assert.That(
            plac.Value,
            [Is].EqualTo("Osterode"))

    End Sub

    <Test>
    Public Sub Should_Use_First_Mapping_When_Key_Appears_Multiple_Times()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "0sterode"
        }

        indi.AddChild(plac)

        document.Records.Add(indi)

        Dim context As New RuleContext(
            document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Osterode"
            })

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Bad Osterode"
            })

        Dim rule As New PlaceCorrectionRule()

        Assert.DoesNotThrow(
            Sub()
                rule.Apply(context)
            End Sub)

        Assert.That(
            plac.Value,
            [Is].EqualTo("Osterode"))

    End Sub

    <Test>
    Public Sub Should_Handle_Duplicate_Keys_Case_Insensitive()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "0sterode"
        }

        indi.AddChild(plac)

        document.Records.Add(indi)

        Dim context As New RuleContext(
            document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Osterode"
            })

        context.PlaceMappings.Add(
            New PlaceMapping With {
                .Variante = "0STERODE",
                .Korrekturwert = "Osterode"
            })

        Dim rule As New PlaceCorrectionRule()

        Assert.DoesNotThrow(
            Sub()
                rule.Apply(context)
            End Sub)

        Assert.That(
            plac.Value,
            [Is].EqualTo("Osterode"))

    End Sub
End Class