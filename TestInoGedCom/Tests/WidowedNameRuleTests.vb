Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services
Imports inoGedCom.Core.Writer
Imports inoGedCom.Gedcom7.Parser
Imports inoGedCom.Gedcom7.Writer
Imports inoGedCom.Rules
Imports inoGedCom.Services
Imports NUnit.Framework
Imports NUnit.Framework.Legacy

Namespace Tests

    Public Class WidowedNameRuleTests

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub WidowedNameRule_Should_Convert_Verw()

            Dim inputLines = {
        "0 @I1@ INDI",
        "1 NAME Anna /Müller verw./",
        "2 GIVN Anna",
        "2 SURN Müller verw.",
        "1 SEX F"
    }

            Dim expectedLines = {
        "0 @I1@ INDI",
        "1 NAME Anna /Müller/",
        "2 GIVN Anna",
        "2 SURN Müller",
        "2 TYPE WIDOWED",
        "1 SEX F"
    }

            Dim parser As New Gedcom7Parser()

            Dim document =
        parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
        New WidowedNameRule())

            Dim result =
        engine.Execute(document)

            Dim writer As New Gedcom7Writer()

            Dim outputLines =
        writer.WriteLines(document)

            Assert.That(
        result.Changes,
        [Is].EqualTo(1))

            CollectionAssert.AreEqual(
        expectedLines,
        outputLines)

        End Sub

        <Test>
        Public Sub WidowedNameRule_Should_Handle_Verw_Without_Dot()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller verw/",
                "2 SURN Müller verw"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New WidowedNameRule())

            Dim result =
                engine.Execute(document)

            Assert.That(
                result.Changes,
                [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub WidowedNameRule_Should_Handle_VERW()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller VERW./",
                "2 SURN Müller VERW."
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New WidowedNameRule())

            Dim result =
                engine.Execute(document)

            Assert.That(
                result.Changes,
                [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub WidowedNameRule_Should_Not_Change_Normal_Name()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller/",
                "2 SURN Müller"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New WidowedNameRule())

            Dim result =
                engine.Execute(document)

            Assert.That(
                result.Changes,
                [Is].EqualTo(0))

        End Sub

        <Test>
        Public Sub WidowedNameRule_Should_Only_Change_Matching_Persons()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller verw./",
                "2 SURN Müller verw.",
                "0 @I2@ INDI",
                "1 NAME Peter /Schmidt/",
                "2 SURN Schmidt"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New WidowedNameRule())

            Dim result =
                engine.Execute(document)

            Assert.That(
                result.Changes,
                [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub WidowedNameRule_Should_Use_V551_Type()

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
                .Value = "Anna /Müller verw./"
            }

            nameNode.AddChild(
                New GedcomNode With {
                    .Level = 2,
                    .Tag = "SURN",
                    .Value = "Müller verw."
                })

            indi.AddChild(nameNode)

            doc.Records.Add(indi)

            Dim context =
                New RuleContext(doc)

            Dim rule As New WidowedNameRule()

            rule.Apply(context)

            Dim typeNode =
                nameNode.FindFirstChild("TYPE")

            Assert.That(
                typeNode.Value,
                [Is].EqualTo("widowed"))

        End Sub

    End Class

End Namespace
