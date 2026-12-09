Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports inoGedCom.Rules
Imports NUnit.Framework

<TestFixture>
Public Class PlaceCleanupRuleTests

    <Test>
    Public Sub Should_Cleanup_Place_And_Add_Loc()

        Dim document As New GedcomDocument()

        Dim location As New GedcomRecord With {
            .XRefId = "@P1103@",
            .Tag = "_LOC"
        }

        location.AddChild(
            New GedcomNode With {
                .Tag = "NAME",
                .Value = "Lerbach"
            })

        document.Records.Add(location)

        Dim indi As New GedcomRecord With {
            .XRefId = "@I1@",
            .Tag = "INDI"
        }

        Dim deat As New GedcomNode With {
            .Tag = "DEAT"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach,,,"
        }

        deat.AddChild(plac)
        indi.AddChild(deat)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            plac.Value,
            [Is].EqualTo("Lerbach"))

        Dim locNode =
            plac.FindFirstChild("_LOC")

        Assert.That(
            locNode,
            [Is].Not.Null)

        Assert.That(
            locNode.Value,
            [Is].EqualTo("@P1103@"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(2))

    End Sub

    <Test>
    Public Sub Should_Not_Add_Duplicate_Loc()

        Dim document As New GedcomDocument()

        Dim location As New GedcomRecord With {
            .XRefId = "@P1103@",
            .Tag = "_LOC"
        }

        location.AddChild(
            New GedcomNode With {
                .Tag = "NAME",
                .Value = "Lerbach"
            })

        document.Records.Add(location)

        Dim indi As New GedcomRecord With {
            .XRefId = "@I1@",
            .Tag = "INDI"
        }

        Dim deat As New GedcomNode With {
            .Tag = "DEAT"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach,,,"
        }

        plac.AddChild(
            New GedcomNode With {
                .Tag = "_LOC",
                .Value = "@P1103@"
            })

        deat.AddChild(plac)
        indi.AddChild(deat)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            plac.Value,
            [Is].EqualTo("Lerbach"))

        Assert.That(
            plac.FindChildren("_LOC").Count,
            [Is].EqualTo(1))

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Should_Cleanup_Place_Without_Loc_Definition()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .XRefId = "@I1@",
            .Tag = "INDI"
        }

        Dim deat As New GedcomNode With {
            .Tag = "DEAT"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Unbekannt,,,"
        }

        deat.AddChild(plac)
        indi.AddChild(deat)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            plac.Value,
            [Is].EqualTo("Unbekannt"))

        Assert.That(
            plac.FindFirstChild("_LOC"),
            [Is].Null)

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Should_Leave_Clean_Place_Unchanged()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .XRefId = "@I1@",
            .Tag = "INDI"
        }

        Dim deat As New GedcomNode With {
            .Tag = "DEAT"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach"
        }

        deat.AddChild(plac)
        indi.AddChild(deat)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            plac.Value,
            [Is].EqualTo("Lerbach"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Trim_Trailing_Whitespace()

        Dim document As New GedcomDocument()

        Dim location As New GedcomRecord With {
            .XRefId = "@P1103@",
            .Tag = "_LOC"
        }

        location.AddChild(
            New GedcomNode With {
                .Tag = "NAME",
                .Value = "Lerbach"
            })

        document.Records.Add(location)

        Dim indi As New GedcomRecord With {
            .XRefId = "@I1@",
            .Tag = "INDI"
        }

        Dim deat As New GedcomNode With {
            .Tag = "DEAT"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach,,,   "
        }

        deat.AddChild(plac)
        indi.AddChild(deat)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            plac.Value,
            [Is].EqualTo("Lerbach"))

        Dim locNode =
            plac.FindFirstChild("_LOC")

        Assert.That(
            locNode,
            [Is].Not.Null)

        Assert.That(
            locNode.Value,
            [Is].EqualTo("@P1103@"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(2))

    End Sub

    <Test>
    Public Sub Should_Not_Move_Place_Hierarchy_To_Address()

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
            .Value = "Dorste, Auf der Meyerbreite"
        }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            plac.Value,
            [Is].EqualTo(
                "Dorste, Auf der Meyerbreite"))

        Assert.That(
            resi.FindFirstChild("ADDR"),
            [Is].Null)

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Not_Modify_Multi_Level_Place()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Förste, Dorste"
        }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            plac.Value,
            [Is].EqualTo(
                "Förste, Dorste"))

        Assert.That(
            resi.FindFirstChild("ADDR"),
            [Is].Null)

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Not_Overwrite_Existing_Address()

        Dim document As New GedcomDocument()

        Dim loc As New GedcomRecord With {
            .XRefId = "@P1103@",
            .Tag = "_LOC"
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
            .Value = "Lerbach, Hs.Nr. 18"
        }

        Dim addr As New GedcomNode With {
            .Tag = "ADDR",
            .Value = "Alte Adresse"
        }

        resi.AddChild(plac)
        resi.AddChild(addr)

        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            addr.Value,
            [Is].EqualTo(
                "Alte Adresse"))

        Assert.That(
            resi.FindChildren("ADDR").Count,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Should_Ignore_Empty_Address_Part()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Lerbach,"
        }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Assert.That(
            resi.FindFirstChild("ADDR"),
            [Is].Null)

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub Should_Move_Numeric_Address()

        Dim document As New GedcomDocument()

        Dim loc As New GedcomRecord With {
        .XRefId = "@P1103@",
        .Tag = "_LOC"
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
        .Value = "Lerbach, 18"
    }

        resi.AddChild(plac)
        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim rule As New PlaceCleanupRule()

        Dim result =
        rule.Apply(
            New RuleContext(document))

        Assert.That(
        plac.Value,
        [Is].EqualTo("Lerbach"))

        Assert.That(
        resi.FindFirstChild("ADDR").Value,
        [Is].EqualTo("18"))

    End Sub

End Class