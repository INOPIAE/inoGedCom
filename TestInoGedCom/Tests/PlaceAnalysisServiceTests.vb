Imports inoGedCom.Core
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Services
Imports NUnit.Framework

<TestFixture>
Public Class PlaceAnalysisServiceTests

    <Test>
    Public Sub Analyze_Should_Count_Place_Variants()

        Dim document As New GedcomDocument()

        Dim loc As New GedcomRecord With {
            .XRefId = "@P417@",
            .Tag = "_LOC"
        }

        loc.AddChild(
            New GedcomNode With {
                .Level = 1,
                .Tag = "NAME",
                .Value = "Dorste"
            })

        document.Records.Add(loc)

        Dim indi As New GedcomRecord With {
            .XRefId = "@I1@",
            .Tag = "INDI"
        }

        Dim birth As New GedcomNode With {
            .Level = 1,
            .Tag = "BIRT"
        }

        Dim plac As New GedcomNode With {
            .Level = 2,
            .Tag = "PLAC",
            .Value = "Dorste"
        }

        plac.AddChild(
            New GedcomNode With {
                .Level = 3,
                .Tag = "_LOC",
                .Value = "@P417@"
            })

        birth.AddChild(plac)

        indi.AddChild(birth)

        document.Records.Add(indi)

        Dim service As New PlaceAnalysisService()

        Dim result =
            service.Analyze(document)

        Dim item =
            result.First(
                Function(x)
                    Return x.Variante = "Dorste"
                End Function)

        Assert.That(
            item.Anzahl,
            [Is].EqualTo(1))

        Assert.That(
            item.LocId,
            [Is].EqualTo("@P417@"))

        Assert.That(
            item.Ortsdefinition,
            [Is].EqualTo("Dorste"))

    End Sub

    <Test>
    Public Sub Analyze_Should_Find_Place_Variant()

        Dim document As New GedcomDocument()

        Dim loc As New GedcomRecord With {
        .XRefId = "@P417@",
        .Tag = "_LOC"
    }

        loc.AddChild(
        New GedcomNode With {
            .Tag = "NAME",
            .Value = "Dorste"
        })

        document.Records.Add(loc)

        Dim indi As New GedcomRecord With {
        .Tag = "INDI"
    }

        Dim birt As New GedcomNode With {
        .Tag = "BIRT"
    }

        Dim plac As New GedcomNode With {
        .Tag = "PLAC",
        .Value = "Dorste"
    }

        plac.AddChild(
        New GedcomNode With {
            .Tag = "_LOC",
            .Value = "@P417@"
        })

        birt.AddChild(plac)
        indi.AddChild(birt)

        document.Records.Add(indi)

        Dim service As New PlaceAnalysisService()

        Dim result =
        service.Analyze(document)

        Dim item =
        result.Single(
            Function(x)
                Return x.Variante = "Dorste"
            End Function)

        Assert.That(item.Anzahl, [Is].EqualTo(1))
        Assert.That(item.LocId, [Is].EqualTo("@P417@"))
        Assert.That(item.Ortsdefinition, [Is].EqualTo("Dorste"))

    End Sub

    <Test>
    Public Sub Analyze_Should_Count_Duplicates()

        Dim document As New GedcomDocument()

        ' Ortsdefinition
        Dim loc As New GedcomRecord With {
        .XRefId = "@P417@",
        .Tag = "_LOC"
    }

        loc.AddChild(
        New GedcomNode With {
            .Level = 1,
            .Tag = "NAME",
            .Value = "Dorste"
        })

        document.Records.Add(loc)

        ' Person 1
        Dim indi1 As New GedcomRecord With {
        .XRefId = "@I1@",
        .Tag = "INDI"
    }

        Dim birt1 As New GedcomNode With {
        .Level = 1,
        .Tag = "BIRT"
    }

        Dim plac1 As New GedcomNode With {
        .Level = 2,
        .Tag = "PLAC",
        .Value = "Dorste"
    }

        plac1.AddChild(
        New GedcomNode With {
            .Level = 3,
            .Tag = "_LOC",
            .Value = "@P417@"
        })

        birt1.AddChild(plac1)
        indi1.AddChild(birt1)

        document.Records.Add(indi1)

        ' Person 2
        Dim indi2 As New GedcomRecord With {
        .XRefId = "@I2@",
        .Tag = "INDI"
    }

        Dim birt2 As New GedcomNode With {
        .Level = 1,
        .Tag = "BIRT"
    }

        Dim plac2 As New GedcomNode With {
        .Level = 2,
        .Tag = "PLAC",
        .Value = "Dorste"
    }

        plac2.AddChild(
        New GedcomNode With {
            .Level = 3,
            .Tag = "_LOC",
            .Value = "@P417@"
        })

        birt2.AddChild(plac2)
        indi2.AddChild(birt2)

        document.Records.Add(indi2)

        Dim service As New PlaceAnalysisService()

        Dim result =
        service.Analyze(document)

        Dim item =
        result.Single(
            Function(x)
                Return x.Variante = "Dorste"
            End Function)

        Assert.That(
        item.Anzahl,
        [Is].EqualTo(2))

        Assert.That(
        item.LocId,
        [Is].EqualTo("@P417@"))

        Assert.That(
        item.Ortsdefinition,
        [Is].EqualTo("Dorste"))

    End Sub

    <Test>
    Public Sub Analyze_Should_Mark_Resi_With_Comma()

        Dim document As New GedcomDocument()

        Dim loc As New GedcomRecord With {
            .XRefId = "@P417@",
            .Tag = "_LOC"
        }

        loc.AddChild(
            New GedcomNode With {
                .Tag = "NAME",
                .Value = "Dorste"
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
            .Value = "Dorste, Auf der Meyerbreite"
        }

        plac.AddChild(
            New GedcomNode With {
                .Tag = "_LOC",
                .Value = "@P417@"
            })

        resi.AddChild(plac)

        indi.AddChild(resi)

        document.Records.Add(indi)

        Dim service As New PlaceAnalysisService()

        Dim result =
            service.Analyze(document)

        Dim item =
            result.Single()

        Assert.That(
            item.IstResiMitKomma,
            [Is].True)

        Assert.That(
            plac.Parent.Tag,
            [Is].EqualTo("RESI"))

    End Sub

    <Test>
    Public Sub Analyze_Should_Add_Unused_Location_Definitions()

        Dim document As New GedcomDocument()

        Dim loc As New GedcomRecord With {
        .XRefId = "@P999@",
        .Tag = "_LOC"
    }

        loc.AddChild(
        New GedcomNode With {
            .Tag = "NAME",
            .Value = "Unbenutzter Ort"
        })

        document.Records.Add(loc)

        Dim service As New PlaceAnalysisService()

        Dim result =
        service.Analyze(document)

        Dim item =
        result.Single(
            Function(x)
                Return x.LocId = "@P999@"
            End Function)

        Assert.That(
        item.Variante,
        [Is].EqualTo(String.Empty))

        Assert.That(
        item.Ortsdefinition,
        [Is].EqualTo("Unbenutzter Ort"))

        Assert.That(
        item.NurDefinition,
        [Is].True)

        Assert.That(
        item.Anzahl,
        [Is].EqualTo(0))

    End Sub
    <Test>
    Public Sub Analyze_Should_Keep_Place_Variants_Separate()

        Dim document As New GedcomDocument()

        ' Ortsdefinition
        Dim loc As New GedcomRecord With {
            .XRefId = "@P417@",
            .Tag = "_LOC"
        }

        loc.AddChild(
            New GedcomNode With {
                .Level = 1,
                .Tag = "NAME",
                .Value = "Dorste"
            })

        document.Records.Add(loc)

        ' Person 1
        Dim indi1 As New GedcomRecord With {
            .XRefId = "@I1@",
            .Tag = "INDI"
        }

        Dim birt1 As New GedcomNode With {
            .Level = 1,
            .Tag = "BIRT"
        }

        Dim plac1 As New GedcomNode With {
            .Level = 2,
            .Tag = "PLAC",
            .Value = "Dorste"
        }

        plac1.AddChild(
            New GedcomNode With {
                .Level = 3,
                .Tag = "_LOC",
                .Value = "@P417@"
            })

        birt1.AddChild(plac1)
        indi1.AddChild(birt1)

        document.Records.Add(indi1)

        ' Person 2
        Dim indi2 As New GedcomRecord With {
            .XRefId = "@I2@",
            .Tag = "INDI"
        }

        Dim birt2 As New GedcomNode With {
            .Level = 1,
            .Tag = "BIRT"
        }

        Dim plac2 As New GedcomNode With {
            .Level = 2,
            .Tag = "PLAC",
            .Value = "Dorste,,,"
        }

        plac2.AddChild(
            New GedcomNode With {
                .Level = 3,
                .Tag = "_LOC",
                .Value = "@P417@"
            })

        birt2.AddChild(plac2)
        indi2.AddChild(birt2)

        document.Records.Add(indi2)

        ' Person 3
        Dim indi3 As New GedcomRecord With {
            .XRefId = "@I3@",
            .Tag = "INDI"
        }

        Dim resi As New GedcomNode With {
            .Level = 1,
            .Tag = "RESI"
        }

        Dim plac3 As New GedcomNode With {
            .Level = 2,
            .Tag = "PLAC",
            .Value = "Dorste, Auf der Meyerbreite"
        }

        plac3.AddChild(
            New GedcomNode With {
                .Level = 3,
                .Tag = "_LOC",
                .Value = "@P417@"
            })

        resi.AddChild(plac3)
        indi3.AddChild(resi)

        document.Records.Add(indi3)

        Dim service As New PlaceAnalysisService()

        Dim result =
            service.Analyze(document)

        Assert.That(
            result.Count,
            [Is].EqualTo(3))

        Assert.That(
            result.Any(
                Function(x)
                    Return x.Variante = "Dorste"
                End Function),
            [Is].True)

        Assert.That(
            result.Any(
                Function(x)
                    Return x.Variante = "Dorste,,,"
                End Function),
            [Is].True)

        Assert.That(
            result.Any(
                Function(x)
                    Return x.Variante =
                        "Dorste, Auf der Meyerbreite"
                End Function),
            [Is].True)

        Dim residenceVariant =
            result.Single(
                Function(x)
                    Return x.Variante =
                        "Dorste, Auf der Meyerbreite"
                End Function)

        Assert.That(
            residenceVariant.IstResiMitKomma,
            [Is].True)

        Assert.That(
            residenceVariant.Ortsdefinition,
            [Is].EqualTo("Dorste"))

    End Sub

    <Test>
    Public Sub Analyze_Should_Not_Create_Duplicate_Definition_Entries()

        Dim document As New GedcomDocument()

        Dim loc As New GedcomRecord With {
            .XRefId = "@P999@",
            .Tag = "_LOC"
        }

        loc.AddChild(
            New GedcomNode With {
                .Tag = "NAME",
                .Value = "Unbenutzter Ort"
            })

        document.Records.Add(loc)

        Dim service As New PlaceAnalysisService()

        Dim result =
            service.Analyze(document)

        Assert.That(
            result.Count,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub BuildLocationDictionary_Should_Handle_Missing_Name()

        Dim document As New GedcomDocument()

        document.Records.Add(
            New GedcomRecord With {
                .XRefId = "@P1@",
                .Tag = "_LOC"
            })

        Dim service As New PlaceAnalysisService()

        Dim result =
            service.Analyze(document)

        Assert.That(
            result.Count,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub BuildLocationDictionary_Should_Ignore_Duplicate_LocIds()

        Dim document As New GedcomDocument()

        document.Records.Add(
            New GedcomRecord With {
                .XRefId = "@P1@",
                .Tag = "_LOC"
            })

        document.Records.Add(
            New GedcomRecord With {
                .XRefId = "@P1@",
                .Tag = "_LOC"
            })

        Dim service As New PlaceAnalysisService()

        Dim result =
            service.Analyze(document)

        Assert.That(
            result.Count,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub Walker_Should_Find_All_Place_Nodes()

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse({
                "0 @I1@ INDI",
                "1 BIRT",
                "2 PLAC Dorste",
                "1 DEAT",
                "2 PLAC Förste"
            })

        Dim walker As New GedcomWalker()

        Dim places =
            walker.FindNodes(
                document,
                "PLAC").
            ToList()

        Assert.That(
            places.Count,
            [Is].EqualTo(2))

    End Sub

    <Test>
    Public Sub Analyze_Should_Use_Parent_Reference_For_Resi()

        Dim resi As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim plac As New GedcomNode With {
            .Tag = "PLAC",
            .Value = "Dorste, Auf der Meyerbreite"
        }

        resi.AddChild(plac)

        Assert.That(
            plac.Parent,
            [Is].SameAs(resi))

    End Sub
End Class