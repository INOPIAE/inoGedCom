Imports System.IO
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Writer
Imports inoGedCom.Gedcom7.Parser
Imports inoGedCom.Gedcom7.Writer
Imports NUnit.Framework
Imports NUnit.Framework.Legacy
Imports TestInoGedCom.Helpers

<TestFixture>
Public Class Gedcom7RoundTripFamilyTests

    <Test>
    Public Sub RoundTrip_Should_Preserve_Family_Data()

        ' Arrange

        Dim sampleFolder =
            Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "TestData",
                "Input")

        Dim inputFile =
            Path.Combine(
                sampleFolder,
                "RoundTrip_Family.ged")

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
    Public Sub Parser_Should_Create_Family_Structure()

        Dim lines = {
            "0 @F1@ FAM",
            "1 HUSB @I1@",
            "1 WIFE @I2@",
            "1 CHIL @I3@"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(lines)

        Dim family =
            document.Records(0)

        Assert.That(
            family.Tag,
            [Is].EqualTo("FAM"))

        Assert.That(
            family.FindFirstChild("HUSB").Value,
            [Is].EqualTo("@I1@"))

        Assert.That(
            family.FindFirstChild("WIFE").Value,
            [Is].EqualTo("@I2@"))

        Assert.That(
            family.FindFirstChild("CHIL").Value,
            [Is].EqualTo("@I3@"))

    End Sub

    <Test>
    Public Sub Parser_Should_Create_Marriage_Event()

        Dim lines = {
            "0 @F1@ FAM",
            "1 MARR",
            "2 DATE 12 MAR 1901",
            "2 PLAC Berlin"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(lines)

        Dim family =
            document.Records(0)

        Dim marr =
            family.FindFirstChild("MARR")

        Assert.That(marr, [Is].Not.Null)

        Assert.That(
            marr.FindFirstChild("DATE").Value,
            [Is].EqualTo("12 MAR 1901"))

        Assert.That(
            marr.FindFirstChild("PLAC").Value,
            [Is].EqualTo("Berlin"))

    End Sub

End Class