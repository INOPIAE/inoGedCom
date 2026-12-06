Imports System.IO
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Writer
Imports inoGedCom.Gedcom7.Parser
Imports inoGedCom.Gedcom7.Writer
Imports NUnit.Framework
Imports NUnit.Framework.Legacy
Imports TestInoGedCom.Helpers

<TestFixture>
Public Class Gedcom7RoundTripHeaderTrailerTests

    <Test>
    Public Sub RoundTrip_Should_Preserve_HEAD_And_TRLR()

        ' Arrange

        Dim sampleFolder =
            Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "TestData",
                "Input")

        Dim inputFile =
            Path.Combine(
                sampleFolder,
                "RoundTrip_HeaderTrailer.ged")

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
    Public Sub Parser_Should_Create_Header_Record()

        Dim lines = {
            "0 HEAD",
            "1 GEDC",
            "2 VERS 7.0",
            "1 CHAR UTF-8"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(lines)

        Assert.That(
            document.Records.Count,
            [Is].EqualTo(1))

        Dim head =
            document.Records(0)

        Assert.That(
            head.Tag,
            [Is].EqualTo("HEAD"))

        Dim gedc =
            head.FindFirstChild("GEDC")

        Assert.That(
            gedc,
            [Is].Not.Null)

        Assert.That(
            gedc.FindFirstChild("VERS").Value,
            [Is].EqualTo("7.0"))

    End Sub

    <Test>
    Public Sub Parser_Should_Create_Trailer_Record()

        Dim lines = {
            "0 TRLR"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(lines)

        Assert.That(
            document.Records.Count,
            [Is].EqualTo(1))

        Assert.That(
            document.Records(0).Tag,
            [Is].EqualTo("TRLR"))

    End Sub

End Class