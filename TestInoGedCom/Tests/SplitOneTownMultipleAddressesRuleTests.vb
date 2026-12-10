Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports NUnit.Framework

<TestFixture>
Public Class SplitOneTownMultipleAddressesRuleTests

    <Test>
    Public Sub Apply_Should_Split_Residence_Into_Two_Residences()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI",
            .XRefId = "@I1@"
        }

        Dim resi As New GedcomNode With {
            .Level = 1,
            .Tag = "RESI"
        }

        resi.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "PLAC",
                .Value = "Lerbach, Marktstr. 1, Dorfplatz 4"
            })

        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document) With {
            .PlaceMappings = New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach, Marktstr. 1, Dorfplatz 4",
                    .SplitOneTownMultipleAddresses = True
                }
            }
        }

        Dim rule As New SplitOneTownMultipleAddressesRule()

        Dim result = rule.Apply(context)

        Dim residences = indi.FindChildren("RESI")

        Assert.That(residences.Count, [Is].EqualTo(2))

        Assert.That(
            residences(0).FindFirstChild("PLAC").Value,
            [Is].EqualTo("Lerbach"))

        Assert.That(
            residences(0).FindFirstChild("ADDR").Value,
            [Is].EqualTo("Marktstr. 1"))

        Assert.That(
            residences(1).FindFirstChild("PLAC").Value,
            [Is].EqualTo("Lerbach"))

        Assert.That(
            residences(1).FindFirstChild("ADDR").Value,
            [Is].EqualTo("Dorfplatz 4"))

        Assert.That(result.Changes, [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Apply_Should_Copy_Loc_To_All_New_Residences()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI",
            .XRefId = "@I1@"
        }

        Dim resi As New GedcomNode With {
            .Level = 1,
            .Tag = "RESI"
        }

        resi.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "PLAC",
                .Value = "Lerbach, Marktstr. 1, Dorfplatz 4"
            })

        resi.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "_LOC",
                .Value = "@P123@"
            })

        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document) With {
            .PlaceMappings = New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach, Marktstr. 1, Dorfplatz 4",
                    .SplitOneTownMultipleAddresses = True
                }
            }
        }

        Dim rule As New SplitOneTownMultipleAddressesRule()

        rule.Apply(context)

        Dim residences = indi.FindChildren("RESI")

        Assert.That(residences.Count, [Is].EqualTo(2))

        Assert.That(
            residences(0).FindFirstChild("_LOC").Value,
            [Is].EqualTo("@P123@"))

        Assert.That(
            residences(1).FindFirstChild("_LOC").Value,
            [Is].EqualTo("@P123@"))

    End Sub

    <Test>
    Public Sub Apply_Should_Not_Split_When_Mapping_Is_Missing()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Level = 1,
            .Tag = "RESI"
        }

        resi.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "PLAC",
                .Value = "Lerbach, Marktstr. 1, Dorfplatz 4"
            })

        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document) With {
            .PlaceMappings = New List(Of PlaceMapping)
        }

        Dim rule As New SplitOneTownMultipleAddressesRule()

        Dim result = rule.Apply(context)

        Assert.That(
            indi.FindChildren("RESI").Count,
            [Is].EqualTo(1))

        Assert.That(result.Changes, [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Apply_Should_Not_Split_When_Flag_Is_False()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Level = 1,
            .Tag = "RESI"
        }

        resi.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "PLAC",
                .Value = "Lerbach, Marktstr. 1, Dorfplatz 4"
            })

        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document) With {
            .PlaceMappings = New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach",
                    .SplitOneTownMultipleAddresses = False
                }
            }
        }

        Dim rule As New SplitOneTownMultipleAddressesRule()

        Dim result = rule.Apply(context)

        Assert.That(
            indi.FindChildren("RESI").Count,
            [Is].EqualTo(1))

        Assert.That(result.Changes, [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Apply_Should_Not_Split_When_Only_One_Address_Exists()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Level = 1,
            .Tag = "RESI"
        }

        resi.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "PLAC",
                .Value = "Lerbach, Marktstr. 1"
            })

        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document) With {
            .PlaceMappings = New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach",
                    .SplitOneTownMultipleAddresses = True
                }
            }
        }

        Dim rule As New SplitOneTownMultipleAddressesRule()

        Dim result = rule.Apply(context)

        Assert.That(
            indi.FindChildren("RESI").Count,
            [Is].EqualTo(1))

        Assert.That(result.Changes, [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Apply_Should_Write_Log_Message()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI",
            .XRefId = "@I4711@"
        }

        Dim resi As New GedcomNode With {
            .Level = 1,
            .Tag = "RESI"
        }

        resi.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "PLAC",
                .Value = "Lerbach, Marktstr. 1, Dorfplatz 4"
            })

        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document) With {
            .PlaceMappings = New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach, Marktstr. 1, Dorfplatz 4",
                    .SplitOneTownMultipleAddresses = True
                }
            }
        }

        Dim rule As New SplitOneTownMultipleAddressesRule()

        Dim result = rule.Apply(context)

        Assert.That(result.Messages.Count, [Is].EqualTo(1))

        Assert.That(
            result.Messages(0).RecordId,
            [Is].EqualTo("@I4711@"))

        Assert.That(
            result.Messages(0).Message,
            Does.Contain("Lerbach"))

    End Sub

End Class