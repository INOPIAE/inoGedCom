Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Parser
Imports NUnit.Framework

Namespace Tests

    Public Class Gedcom7ParserTest

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub ParseSingleIndividual()

            Dim lines = {
                "0 @I1250@ INDI"
            }

            Dim parser As New Gedcom7Parser()

            Dim doc = parser.Parse(lines)

            Assert.That(
                doc.Records.Count,
                [Is].EqualTo(1))

            Assert.That(
                doc.Records(0).XRefId,
                [Is].EqualTo("@I1250@"))

            Assert.That(
                doc.Records(0).Tag,
                [Is].EqualTo("INDI"))

        End Sub

        <Test>
        Public Sub ParseNameNode()

            Dim lines = {
                "0 @I1250@ INDI",
                "1 NAME N. /Hattorf geb./"
            }

            Dim parser As New Gedcom7Parser()

            Dim doc =
                parser.Parse(lines)

            Dim indi =
                doc.Records(0)

            Dim nameNode =
                indi.FindFirstChild("NAME")

            Assert.That(
                nameNode,
                [Is].Not.Null)

            Assert.That(
                nameNode.Value,
                [Is].EqualTo("N. /Hattorf geb./"))

        End Sub

        <Test>
        Public Sub ParseGivn()

            Dim lines = {
        "0 @I1250@ INDI",
        "1 NAME N. /Hattorf geb./",
        "2 GIVN N."
    }

            Dim parser As New Gedcom7Parser()

            Dim doc = parser.Parse(lines)

            Dim givn =
        doc.Records(0).
            FindFirstChild("NAME").
            FindFirstChild("GIVN")

            Assert.That(
        givn.Value,
        [Is].EqualTo("N."))

        End Sub

        <Test>
        Public Sub ParseSurname()

            Dim lines = {
                "0 @I1250@ INDI",
                "1 NAME N. /Hattorf geb./",
                "2 SURN Hattorf geb."
            }

            Dim parser As New Gedcom7Parser()

            Dim doc =
                parser.Parse(lines)

            Dim surn =
                doc.Records(0).
                    FindFirstChild("NAME").
                    FindFirstChild("SURN")

            Assert.That(
                surn.Value,
                [Is].EqualTo("Hattorf geb."))

        End Sub

        <Test>
        Public Sub ParseSex()

            Dim lines = {
                "0 @I1250@ INDI",
                "1 SEX F"
            }

            Dim parser As New Gedcom7Parser()

            Dim doc =
                parser.Parse(lines)

            Dim sex =
                doc.Records(0).
                    FindFirstChild("SEX")

            Assert.That(
                sex.Value,
                [Is].EqualTo("F"))

        End Sub

        <Test>
        Public Sub BuildTreeStructure()

            Dim lines = {
                "0 @I1250@ INDI",
                "1 NAME N. /Hattorf geb./",
                "2 GIVN N.",
                "2 SURN Hattorf geb.",
                "1 SEX F"
            }

            Dim parser As New Gedcom7Parser()

            Dim doc =
                parser.Parse(lines)

            Dim indi =
                doc.Records(0)

            Assert.That(
                indi.Children.Count,
                [Is].EqualTo(2))

            Dim nameNode =
                indi.FindFirstChild("NAME")

            Assert.That(
                nameNode.Children.Count,
                [Is].EqualTo(2))

        End Sub

        <Test>
        Public Sub ParseMultipleIndividuals()

            Dim lines = {
                "0 @I1@ INDI",
                "1 SEX M",
                "0 @I2@ INDI",
                "1 SEX F"
            }

            Dim parser As New Gedcom7Parser()

            Dim doc =
                parser.Parse(lines)

            Assert.That(
                doc.Records.Count,
                [Is].EqualTo(2))

        End Sub


        <Test>
        Public Sub ParentReferences_Should_Be_Set()

            Dim lines = {
                "0 @I1250@ INDI",
                "1 NAME N. /Hattorf geb./",
                "2 GIVN N."
            }

            Dim parser As New Gedcom7Parser()

            Dim doc = parser.Parse(lines)

            Dim nameNode =
                doc.Records(0).FindFirstChild("NAME")

            Dim givnNode =
                nameNode.FindFirstChild("GIVN")

            Assert.That(
                givnNode.Parent,
                [Is].EqualTo(nameNode))

        End Sub

        <Test>
        Public Sub Parser_Should_Set_V551()

            Dim lines = {
                "0 HEAD",
                "1 GEDC",
                "2 VERS 5.5.1",
                "0 TRLR"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(lines)

            Assert.That(
                document.Version,
                [Is].EqualTo(
                    GedcomVersion.V551))

        End Sub

        <Test>
        Public Sub Parser_Should_Set_V70()

            Dim lines = {
                "0 HEAD",
                "1 GEDC",
                "2 VERS 7.0",
                "0 TRLR"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(lines)

            Assert.That(
                document.Version,
                [Is].EqualTo(
                    GedcomVersion.V70))

        End Sub
    End Class

End Namespace
