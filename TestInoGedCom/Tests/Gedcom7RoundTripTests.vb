Imports System.IO
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Writer
Imports inoGedCom.Gedcom7.Parser
Imports inoGedCom.Gedcom7.Writer
Imports NUnit.Framework
Imports NUnit.Framework.Legacy
Imports TestInoGedCom.Helpers

<TestFixture>
Public Class Gedcom7RoundTripTests

    <Test>
    Public Sub RoundTrip_Should_Preserve_Birt_And_Note()

        ' Arrange

        Dim sampleFolder =
            Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "TestData",
                "Input")

        Dim inputFile =
            Path.Combine(
                sampleFolder,
                "RoundTrip_BirtNote.ged")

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
    Public Sub Parser_Should_Create_Birt_Structure()

        Dim lines = {
            "0 @I1@ INDI",
            "1 BIRT",
            "2 DATE 12 MAR 1901",
            "2 PLAC Berlin"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(lines)

        Dim indi =
            document.Records(0)

        Dim birt =
            indi.FindFirstChild("BIRT")

        Assert.That(birt, [Is].Not.Null)

        Assert.That(
            birt.FindFirstChild("DATE").Value,
            [Is].EqualTo("12 MAR 1901"))

        Assert.That(
            birt.FindFirstChild("PLAC").Value,
            [Is].EqualTo("Berlin"))

    End Sub

    <Test>
    Public Sub Parser_Should_Create_Note_Node()

        Dim lines = {
            "0 @I1@ INDI",
            "1 NOTE Testnotiz"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(lines)

        Dim note =
            document.Records(0).
                FindFirstChild("NOTE")

        Assert.That(note, [Is].Not.Null)

        Assert.That(
            note.Value,
            [Is].EqualTo("Testnotiz"))

    End Sub
End Class