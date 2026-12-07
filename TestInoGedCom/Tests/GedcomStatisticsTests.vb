Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Services
Imports inoGedCom.Core.Statistics
Imports NUnit.Framework

<TestFixture>
Public Class GedcomStatisticsTests

    <Test>
    Public Sub ToString_Should_Return_Summary()

        Dim stats As New GedcomStatistics()

        stats.Version = GedcomVersion.V70
        stats.RecordCount = 10
        stats.NodeCount = 25

        stats.RecordTypes.Add("INDI", 5)
        stats.RecordTypes.Add("FAM", 2)

        Dim text = stats.ToString()

        Assert.That(text, Does.Contain("Version: V70"))

        Assert.That(text, Does.Contain("Records: 10"))

        Assert.That(text, Does.Contain("Nodes: 25"))

        Assert.That(text, Does.Contain("INDI: 5"))

        Assert.That(text, Does.Contain("FAM: 2"))

    End Sub

    <Test>
    Public Sub Statistics_Should_Return_Common_Record_Counts()

        Dim document As New GedcomDocument()

        document.Records.Add(
            New GedcomRecord With {.Tag = "INDI"})

        document.Records.Add(
            New GedcomRecord With {.Tag = "INDI"})

        document.Records.Add(
            New GedcomRecord With {.Tag = "FAM"})

        document.Records.Add(
            New GedcomRecord With {.Tag = "SOUR"})

        document.Records.Add(
            New GedcomRecord With {.Tag = "SOUR"})

        document.Records.Add(
            New GedcomRecord With {.Tag = "SOUR"})

        Dim service As New GedcomStatisticsService()

        Dim stats = service.CreateStatistics(document)

        Assert.That(stats.Individuals, [Is].EqualTo(2))

        Assert.That(stats.Families, [Is].EqualTo(1))

        Assert.That(stats.Sources, [Is].EqualTo(3))

        Assert.That(stats.Individuals, [Is].EqualTo(2))

        Assert.That(stats.Families, [Is].EqualTo(1))

        Assert.That(stats.Sources, [Is].EqualTo(3))

    End Sub

    <Test>
    Public Sub Statistics_Should_Count_Parsed_Document()

        Dim lines = {
            "0 HEAD",
            "0 @I1@ INDI",
            "0 @I2@ INDI",
            "0 @F1@ FAM",
            "0 @S1@ SOUR",
            "0 TRLR"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(lines)

        Dim service As New GedcomStatisticsService()

        Dim stats =
            service.CreateStatistics(document)

        Assert.That(stats.Individuals, [Is].EqualTo(2))

        Assert.That(stats.Families, [Is].EqualTo(1))

        Assert.That(stats.Sources, [Is].EqualTo(1))

    End Sub

End Class