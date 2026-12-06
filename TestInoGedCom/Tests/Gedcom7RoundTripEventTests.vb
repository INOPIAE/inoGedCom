Imports System.IO
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Writer
Imports inoGedCom.Gedcom7.Parser
Imports inoGedCom.Gedcom7.Writer
Imports NUnit.Framework
Imports NUnit.Framework.Legacy
Imports TestInoGedCom.Helpers

<TestFixture>
Public Class Gedcom7RoundTripEventTests

    <Test>
    Public Sub RoundTrip_Should_Preserve_Events()

        ' Arrange

        Dim sampleFolder =
            Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "TestData",
                "Input")

        Dim inputFile =
            Path.Combine(
                sampleFolder,
                "RoundTrip_Events.ged")

        Dim inputLines =
            File.ReadAllLines(inputFile)

        Dim parser As New Gedcom7Parser()

        ' Act

        Dim document =
            parser.Load(inputFile)

        Dim writer As New Gedcom7Writer()

        Dim outputLines =
            writer.WriteLines(document)

        ' Assert

        CollectionAssert.AreEqual(
            inputLines.NormalizeGedcom(),
            outputLines.NormalizeGedcom())

    End Sub

    <Test>
    Public Sub Parser_Should_Create_EventHierarchy()

        Dim lines = {
            "0 @I1@ INDI",
            "1 BIRT",
            "2 DATE 12 MAR 1901",
            "2 PLAC Berlin",
            "1 DEAT",
            "2 DATE 10 JAN 1970",
            "2 PLAC Hamburg"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(lines)

        Dim indi =
            document.Records(0)

        Dim birth =
            indi.FindFirstChild("BIRT")

        Dim death =
            indi.FindFirstChild("DEAT")

        Assert.That(birth, [Is].Not.Null)
        Assert.That(death, [Is].Not.Null)

        Assert.That(
            birth.FindFirstChild("DATE").Value,
            [Is].EqualTo("12 MAR 1901"))

        Assert.That(
            birth.FindFirstChild("PLAC").Value,
            [Is].EqualTo("Berlin"))

        Assert.That(
            death.FindFirstChild("DATE").Value,
            [Is].EqualTo("10 JAN 1970"))

        Assert.That(
            death.FindFirstChild("PLAC").Value,
            [Is].EqualTo("Hamburg"))

    End Sub

    <Test>
    Public Sub Parser_Should_Preserve_Multiple_Events()

        Dim lines = {
            "0 @I1@ INDI",
            "1 BIRT",
            "2 DATE 1901",
            "1 CHR",
            "2 DATE 1901",
            "1 DEAT",
            "2 DATE 1970",
            "1 BURI",
            "2 DATE 1970"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(lines)

        Dim indi =
            document.Records(0)

        Assert.That(
            indi.FindFirstChild("BIRT"),
            [Is].Not.Null)

        Assert.That(
            indi.FindFirstChild("CHR"),
            [Is].Not.Null)

        Assert.That(
            indi.FindFirstChild("DEAT"),
            [Is].Not.Null)

        Assert.That(
            indi.FindFirstChild("BURI"),
            [Is].Not.Null)

    End Sub

End Class