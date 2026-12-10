Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports NUnit.Framework

<TestFixture>
Public Class SplitResidencePlacesRuleTests

    <Test>
    Public Sub Should_Split_Two_Places()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach, Dorste"
        }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document)

        context.PlaceMappings =
            New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach, Dorste",
                    .SplitResidence = True
                }
            }

        Dim rule As New SplitResidencePlacesRule()

        Dim result =
            rule.Apply(context)

        Dim resiNodes =
            indi.Children.
            Where(Function(x) x.Tag = "RESI").
            ToList()

        Assert.That(
            resiNodes.Count,
            [Is].EqualTo(2))

        Assert.That(
            resiNodes(0).
                FindFirstChild("PLAC").
                Value,
            [Is].EqualTo("Lerbach"))

        Assert.That(
            resiNodes(1).
                FindFirstChild("PLAC").
                Value,
            [Is].EqualTo("Dorste"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Should_Split_Three_Places()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach, Dorste, Hildesheim"
        }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document)

        context.PlaceMappings =
            New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach, Dorste, Hildesheim",
                    .SplitResidence = True
                }
            }

        Dim rule As New SplitResidencePlacesRule()

        rule.Apply(context)

        Dim resiNodes =
            indi.Children.
            Where(Function(x) x.Tag = "RESI").
            ToList()

        Assert.That(
            resiNodes.Count,
            [Is].EqualTo(3))

        Assert.That(
            resiNodes(0).
                FindFirstChild("PLAC").
                Value,
            [Is].EqualTo("Lerbach"))

        Assert.That(
            resiNodes(1).
                FindFirstChild("PLAC").
                Value,
            [Is].EqualTo("Dorste"))

        Assert.That(
            resiNodes(2).
                FindFirstChild("PLAC").
                Value,
            [Is].EqualTo("Hildesheim"))

    End Sub

    <Test>
    Public Sub Should_Add_Loc_When_Location_Exists()

        Dim document As New GedcomDocument()

        Dim loc As New GedcomRecord With {
            .Tag = "_LOC",
            .XRefId = "@P1103@"
        }

        loc.AddChild(
            New GedcomNode With {
                .Tag = "NAME",
                .Value = "Lerbach"
            })

        document.Records.Add(loc)

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach, Dorste"
        }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document)

        context.PlaceMappings =
            New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach, Dorste",
                    .SplitResidence = True
                }
            }

        Dim rule As New SplitResidencePlacesRule()

        rule.Apply(context)

        Dim firstResi =
            indi.Children.
            First(Function(x) x.Tag = "RESI")

        Dim firstPlac =
            firstResi.FindFirstChild("PLAC")

        Dim locNode =
            firstPlac.FindFirstChild("_LOC")

        Assert.That(
            locNode,
            [Is].Not.Null)

        Assert.That(
            locNode.Value,
            [Is].EqualTo("@P1103@"))

    End Sub

    <Test>
    Public Sub Should_Not_Add_Loc_When_Location_Does_Not_Exist()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach, Dorste"
        }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document)

        context.PlaceMappings =
            New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach, Dorste",
                    .SplitResidence = True
                }
            }

        Dim rule As New SplitResidencePlacesRule()

        rule.Apply(context)

        Dim firstResi =
            indi.Children.
            First(Function(x) x.Tag = "RESI")

        Dim firstPlac =
            firstResi.FindFirstChild("PLAC")

        Assert.That(
            firstPlac.FindFirstChild("_LOC"),
            [Is].Null)

    End Sub

    <Test>
    Public Sub Should_Not_Split_When_Not_Selected()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach, Dorste"
        }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document)

        context.PlaceMappings =
            New List(Of PlaceMapping)

        Dim rule As New SplitResidencePlacesRule()

        Dim result = rule.Apply(context)

        Dim resiCount = indi.Children.
            Where(Function(x) x.Tag = "RESI").
            ToList().
            Count

        Assert.That(resiCount, [Is].EqualTo(1))

        Assert.That(result.Changes, [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Not_Split_Single_Place()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach"
        }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim context As New RuleContext(document)

        context.PlaceMappings =
            New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach",
                    .SplitResidence = True
                }
            }

        Dim rule As New SplitResidencePlacesRule()

        Dim result = rule.Apply(context)

        Dim resiCount = indi.Children.
            Where(Function(x) x.Tag = "RESI").
            ToList().
            Count

        Assert.That(resiCount, [Is].EqualTo(1))

        Assert.That(result.Changes, [Is].EqualTo(0))

    End Sub

End Class

