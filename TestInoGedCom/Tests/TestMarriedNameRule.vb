Imports System.IO
Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services
Imports inoGedCom.Core.Writer
Imports NUnit.Framework
Imports NUnit.Framework.Legacy
Imports TestInoGedCom.Helpers

Namespace Tests

    Public Class TestMarriedNameRule

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub TestBasic()

            ' Arrange

            Dim doc As New GedcomDocument()

            Dim indi As New GedcomRecord With {
                .Level = 0,
                .XRefId = "@I1250@",
                .Tag = "INDI"
            }

            Dim nameNode As New GedcomNode With {
                .Level = 1,
                .Tag = "NAME",
                .Value = "N. /Hattorf geb./"
            }

            Dim givnNode As New GedcomNode With {
                .Level = 2,
                .Tag = "GIVN",
                .Value = "N."
            }

            Dim surnNode As New GedcomNode With {
                .Level = 2,
                .Tag = "SURN",
                .Value = "Hattorf geb."
            }

            Dim sexNode As New GedcomNode With {
                .Level = 1,
                .Tag = "SEX",
                .Value = "F"
            }

            nameNode.AddChild(givnNode)
            nameNode.AddChild(surnNode)

            indi.AddChild(nameNode)
            indi.AddChild(sexNode)

            doc.Records.Add(indi)

            Dim engine As New RuleEngine()

            engine.AddRule(New MarriedNameRule())

            ' Act

            Dim result = engine.Execute(doc)

            Assert.That(result.Changes, [Is].EqualTo(1))

            Assert.That(surnNode.Value, [Is].EqualTo("Hattorf"))

            Dim typeNode = nameNode.FindFirstChild("TYPE")

            Assert.That(typeNode, [Is].Not.Null)

            Assert.That(typeNode.Value, [Is].EqualTo("MARRIED"))

        End Sub

        <Test>
        Public Sub Should_Convert_Geb_To_Married()

            Dim doc As New GedcomDocument()

            Dim indi As New GedcomRecord With {
            .Level = 0,
            .XRefId = "@I1250@",
            .Tag = "INDI"
        }

            Dim nameNode As New GedcomNode With {
            .Level = 1,
            .Tag = "NAME",
            .Value = "N. /Hattorf geb./"
        }

            Dim surnNode As New GedcomNode With {
            .Level = 2,
            .Tag = "SURN",
            .Value = "Hattorf geb."
        }

            nameNode.AddChild(surnNode)

            indi.AddChild(nameNode)

            doc.Records.Add(indi)

            Dim rule As New MarriedNameRule()

            Dim context As New RuleContext(doc)

            Dim result = rule.Apply(context)

            Assert.That(result.Changes, [Is].EqualTo(1))

            Assert.That(
            surnNode.Value,
            [Is].EqualTo("Hattorf"))

            Assert.That(
            nameNode.Value,
            [Is].EqualTo("N. /Hattorf/"))

            Dim typeNode =
            nameNode.FindFirstChild("TYPE")

            Assert.That(typeNode, [Is].Not.Null)

            Assert.That(
            typeNode.Value,
            [Is].EqualTo("MARRIED"))

        End Sub

        <Test>
        Public Sub MarriedNameRule_Should_Transform_Gedcom()

            ' Arrange

            Dim inputLines = {
                "0 @I1250@ INDI",
                "1 NAME N. /Hattorf geb./",
                "2 GIVN N.",
                "2 SURN Hattorf geb.",
                "1 SEX F"
            }

            Dim expectedLines = {
                "0 @I1250@ INDI",
                "1 NAME N. /Hattorf/",
                "2 GIVN N.",
                "2 SURN Hattorf",
                "2 TYPE MARRIED",
                "1 SEX F"
            }

            Dim parser As New Gedcom7Parser()

            Dim writer As New Gedcom7Writer()

            Dim engine As New RuleEngine()

            engine.AddRule(
                New MarriedNameRule())

            ' Act

            Dim document =
                parser.Parse(inputLines)

            Dim result = engine.Execute(document)

            Dim outputLines =
                writer.WriteLines(document)

            ' Assert


            Assert.That(result.Changes, [Is].EqualTo(1))

            CollectionAssert.AreEqual(
                expectedLines,
                outputLines)

        End Sub


        <Test>
        Public Sub MarriedNameRule_Should_Not_Change_Normal_Surname()

            Dim inputLines = {
                "0 @I1250@ INDI",
                "1 NAME N. /Hattorf/",
                "2 GIVN N.",
                "2 SURN Hattorf",
                "1 SEX F"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New MarriedNameRule())

            Dim result = engine.Execute(document)

            Assert.That(result.Changes, [Is].EqualTo(0))
        End Sub

        <Test>
        Public Sub MarriedNameRule_Should_Only_Change_Matching_Persons()

            ' Arrange

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller geb./",
                "2 GIVN Anna",
                "2 SURN Müller geb.",
                "1 SEX F",
                "0 @I2@ INDI",
                "1 NAME Peter /Schmidt/",
                "2 GIVN Peter",
                "2 SURN Schmidt",
                "1 SEX M"
            }

            Dim expectedLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller/",
                "2 GIVN Anna",
                "2 SURN Müller",
                "2 TYPE MARRIED",
                "1 SEX F",
                "0 @I2@ INDI",
                "1 NAME Peter /Schmidt/",
                "2 GIVN Peter",
                "2 SURN Schmidt",
                "1 SEX M"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New MarriedNameRule())

            ' Act


            Dim result = engine.Execute(document)
            Dim writer As New Gedcom7Writer()

            Dim outputLines =
                writer.WriteLines(document)

            ' Assert



            Assert.That(result.Changes, [Is].EqualTo(1))

            CollectionAssert.AreEqual(
                expectedLines,
                outputLines)

        End Sub

        <Test>
        Public Sub MarriedNameRule_Should_Add_Type_Only_Once()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller geb./",
                "2 SURN Müller geb.",
                "0 @I2@ INDI",
                "1 NAME Peter /Schmidt/",
                "2 SURN Schmidt"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New MarriedNameRule())

            engine.Execute(document)

            Dim firstName =
                document.Records(0).
                    FindFirstChild("NAME")

            Dim secondName =
                document.Records(1).
                    FindFirstChild("NAME")

            Assert.That(
                firstName.FindFirstChild("TYPE"),
                [Is].Not.Null)

            Assert.That(
                secondName.FindFirstChild("TYPE"),
                [Is].Null)

        End Sub

        <Test>
        Public Sub MarriedNameRule_Should_Handle_Geb_With_Uppercase_G()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller Geb./",
                "2 SURN Müller Geb."
            }

            Dim parser As New Gedcom7Parser()

            Dim doc = parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(New MarriedNameRule())

            Dim result = engine.Execute(doc)

            Assert.That(result.Changes, [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub MarriedNameRule_Should_Handle_Uppercase_GEB()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller GEB./",
                "2 SURN Müller GEB."
            }

            Dim parser As New Gedcom7Parser()

            Dim doc = parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(New MarriedNameRule())

            Dim result = engine.Execute(doc)

            Assert.That(result.Changes, [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub MarriedNameRule_Should_Handle_Trailing_Spaces()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller geb. /",
                "2 SURN Müller geb. "
            }

            Dim parser As New Gedcom7Parser()

            Dim doc = parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(New MarriedNameRule())

            Dim result = engine.Execute(doc)

            Assert.That(result.Changes, [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub MarriedNameRule_Should_Not_Modify_Embedded_Geb()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller geb. Schulze/",
                "2 SURN Müller geb. Schulze"
            }

            Dim parser As New Gedcom7Parser()

            Dim doc = parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(New MarriedNameRule())

            Dim result = engine.Execute(doc)

            Assert.That(result.Changes, [Is].EqualTo(0))

        End Sub

        <Test>
        Public Sub MarriedNameRule_Should_Process_Sample_File()

            ' Arrange

            Dim sampleFolder =
                Path.Combine(
                    TestContext.CurrentContext.TestDirectory,
                    "TestData")

            Dim inputFile =
                Path.Combine(
                    sampleFolder,
                    "Input",
                    "MarriedNameTest.ged")

            Dim expectedFile =
                Path.Combine(
                    sampleFolder,
                    "Expected",
                    "MarriedNameTest.ged")

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Load(inputFile)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New MarriedNameRule())

            ' Act

            Dim result =
                engine.Execute(document)

            Dim writer As New Gedcom7Writer()

            Dim outputLines =
                writer.WriteLines(document)

            Dim expectedLines =
                File.ReadAllLines(expectedFile)

            ' Assert

            Assert.That(
                result.Changes,
                [Is].EqualTo(2))

            CollectionAssert.AreEqual(
    expectedLines.NormalizeGedcom(),
    outputLines.NormalizeGedcom())

        End Sub


        <Test>
        Public Sub MarriedNameRule_Should_Use_V551_Type()

            Dim doc As New GedcomDocument()

            doc.Version =
                GedcomVersion.V551

            Dim indi As New GedcomRecord With {
                .Tag = "INDI",
                .XRefId = "@I1@"
            }

            Dim nameNode As New GedcomNode With {
                .Level = 1,
                .Tag = "NAME",
                .Value = "Anna /Müller geb./"
            }

            nameNode.AddChild(
                New GedcomNode With {
                    .Level = 2,
                    .Tag = "SURN",
                    .Value = "Müller geb."
                })

            indi.AddChild(nameNode)

            doc.Records.Add(indi)

            Dim context =
                New RuleContext(doc)

            Dim rule As New MarriedNameRule()

            rule.Apply(context)

            Dim typeNode =
                nameNode.FindFirstChild("TYPE")

            Assert.That(
                typeNode.Value,
                [Is].EqualTo("married"))

        End Sub
    End Class

End Namespace
