Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Writer
Imports NUnit.Framework
Imports NUnit.Framework.Legacy

Namespace Tests

    Public Class Gedcom7WriterTests

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub WriteSingleIndividual()

            Dim doc As New GedcomDocument()

            doc.Records.Add(
                New GedcomRecord With {
                    .Level = 0,
                    .XRefId = "@I1250@",
                    .Tag = "INDI"
                })

            Dim writer As New Gedcom7Writer()

            Dim lines = writer.WriteLines(doc)

            Assert.That(lines.Count, [Is].EqualTo(1))

            Assert.That(
                lines(0),
                [Is].EqualTo("0 @I1250@ INDI"))

        End Sub

        <Test>
        Public Sub WriteNameNode()

            Dim doc As New GedcomDocument()

            Dim indi As New GedcomRecord With {
                .Level = 0,
                .XRefId = "@I1250@",
                .Tag = "INDI"
            }

            indi.AddChild(
                New GedcomNode With {
                    .Level = 1,
                    .Tag = "NAME",
                    .Value = "N. /Hattorf/"
                })

            doc.Records.Add(indi)

            Dim writer As New Gedcom7Writer()

            Dim lines = writer.WriteLines(doc)

            Assert.That(
                lines(1),
                [Is].EqualTo("1 NAME N. /Hattorf/"))

        End Sub

        <Test>
        Public Sub WriteHierarchy()

            Dim doc As New GedcomDocument()

            Dim indi As New GedcomRecord With {
                .Level = 0,
                .XRefId = "@I1250@",
                .Tag = "INDI"
            }

            Dim nameNode As New GedcomNode With {
                .Level = 1,
                .Tag = "NAME",
                .Value = "N. /Hattorf/"
            }

            nameNode.AddChild(
                New GedcomNode With {
                    .Level = 2,
                    .Tag = "GIVN",
                    .Value = "N."
                })

            nameNode.AddChild(
                New GedcomNode With {
                    .Level = 2,
                    .Tag = "SURN",
                    .Value = "Hattorf"
                })

            indi.AddChild(nameNode)

            doc.Records.Add(indi)

            Dim writer As New Gedcom7Writer()

            Dim lines = writer.WriteLines(doc)

            Assert.That(
                lines(2),
                [Is].EqualTo("2 GIVN N."))

            Assert.That(
                lines(3),
                [Is].EqualTo("2 SURN Hattorf"))

        End Sub

        <Test>
        Public Sub Parse_And_Write_Should_Preserve_Data()

            ' Arrange

            Dim inputLines = {
                "0 @I1250@ INDI",
                "1 NAME N. /Hattorf geb./",
                "2 GIVN N.",
                "2 SURN Hattorf geb.",
                "1 SEX F"
            }

            Dim parser As New Gedcom7Parser()
            Dim writer As New Gedcom7Writer()

            ' Act

            Dim document =
                parser.Parse(inputLines)

            Dim outputLines =
                writer.WriteLines(document)

            ' Assert

            CollectionAssert.AreEqual(
    inputLines,
    outputLines,
    "Parser und Writer müssen dieselben Zeilen erzeugen.")

        End Sub

        <Test>
        Public Sub Parse_And_Write_Multiple_Records()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 SEX M",
                "0 @I2@ INDI",
                "1 SEX F"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim writer As New Gedcom7Writer()

            Dim outputLines =
                writer.WriteLines(document)

            CollectionAssert.AreEqual(
                inputLines,
                outputLines)

        End Sub

        <Test>
        Public Sub WriteRecord_Without_XRefId()

            ' Arrange

            Dim document As New GedcomDocument()

            document.Records.Add(
                New GedcomRecord With {
                    .Level = 0,
                    .Tag = "HEAD"
                })

            Dim writer As New Gedcom7Writer()

            ' Act

            Dim lines =
                writer.WriteLines(document)

            ' Assert

            Assert.That(
                lines.Count,
                [Is].EqualTo(1))

            Assert.That(
                lines(0),
                [Is].EqualTo("0 HEAD"))

        End Sub

        <Test>
        Public Sub WriteTrailer_Without_XRefId()

            ' Arrange

            Dim document As New GedcomDocument()

            document.Records.Add(
                New GedcomRecord With {
                    .Level = 0,
                    .Tag = "TRLR"
                })

            Dim writer As New Gedcom7Writer()

            ' Act

            Dim lines =
                writer.WriteLines(document)

            ' Assert

            Assert.That(
                lines(0),
                [Is].EqualTo("0 TRLR"))

        End Sub

        <Test>
        Public Sub WriteRecord_Without_XRefId_Should_Not_Create_Double_Spaces()

            Dim document As New GedcomDocument()

            document.Records.Add(
                New GedcomRecord With {
                    .Level = 0,
                    .Tag = "HEAD"
                })

            Dim writer As New Gedcom7Writer()

            Dim lines =
                writer.WriteLines(document)

            Assert.That(
                lines(0).Contains("  "),
                [Is].False)

        End Sub

        <Test>
        Public Sub WriteMixed_RecordTypes()

            Dim document As New GedcomDocument()

            document.Records.Add(
                New GedcomRecord With {
                    .Tag = "HEAD"
                })

            document.Records.Add(
                New GedcomRecord With {
                    .XRefId = "@I1@",
                    .Tag = "INDI"
                })

            document.Records.Add(
                New GedcomRecord With {
                    .Tag = "TRLR"
                })

            Dim writer As New Gedcom7Writer()

            Dim lines =
                writer.WriteLines(document)

            CollectionAssert.AreEqual(
                {
                    "0 HEAD",
                    "0 @I1@ INDI",
                    "0 TRLR"
                },
                lines)

        End Sub
    End Class

End Namespace
