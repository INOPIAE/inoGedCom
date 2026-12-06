Imports NUnit.Framework
Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Statistics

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

        Dim text =
            stats.ToString()

        Assert.That(
            text,
            Does.Contain("Version: V70"))

        Assert.That(
            text,
            Does.Contain("Records: 10"))

        Assert.That(
            text,
            Does.Contain("Nodes: 25"))

        Assert.That(
            text,
            Does.Contain("INDI: 5"))

        Assert.That(
            text,
            Does.Contain("FAM: 2"))

    End Sub

End Class