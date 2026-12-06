Imports NUnit.Framework
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Services

<TestFixture>
Public Class GedcomStatisticsServiceTests

    <Test>
    Public Sub CreateStatistics_Should_Count_Records()

        Dim document As New GedcomDocument()

        document.Records.Add(
            New GedcomRecord With {
                .Tag = "HEAD"
            })

        document.Records.Add(
            New GedcomRecord With {
                .Tag = "INDI"
            })

        document.Records.Add(
            New GedcomRecord With {
                .Tag = "INDI"
            })

        document.Records.Add(
            New GedcomRecord With {
                .Tag = "FAM"
            })

        document.Records.Add(
            New GedcomRecord With {
                .Tag = "TRLR"
            })

        Dim service As New GedcomStatisticsService()

        Dim stats =
            service.CreateStatistics(document)

        Assert.That(
            stats.RecordCount,
            [Is].EqualTo(5))

        Assert.That(
            stats.RecordTypes("INDI"),
            [Is].EqualTo(2))

        Assert.That(
            stats.RecordTypes("FAM"),
            [Is].EqualTo(1))

        Assert.That(
            stats.RecordTypes("HEAD"),
            [Is].EqualTo(1))

        Assert.That(
            stats.RecordTypes("TRLR"),
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub CreateStatistics_Should_Count_Nodes()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        indi.AddChild(
            New GedcomNode With {
                .Tag = "NAME"
            })

        indi.AddChild(
            New GedcomNode With {
                .Tag = "SEX"
            })

        document.Records.Add(indi)

        Dim service As New GedcomStatisticsService()

        Dim stats =
            service.CreateStatistics(document)

        Assert.That(
            stats.RecordCount,
            [Is].EqualTo(1))

        Assert.That(
            stats.NodeCount,
            [Is].EqualTo(2))

    End Sub

    <Test>
    Public Sub CreateStatistics_Should_Handle_Empty_Document()

        Dim document As New GedcomDocument()

        Dim service As New GedcomStatisticsService()

        Dim stats =
            service.CreateStatistics(document)

        Assert.That(
            stats.RecordCount,
            [Is].EqualTo(0))

        Assert.That(
            stats.NodeCount,
            [Is].EqualTo(0))

        Assert.That(
            stats.RecordTypes.Count,
            [Is].EqualTo(0))

    End Sub

End Class