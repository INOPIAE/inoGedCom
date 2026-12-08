Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services
Imports inoGedCom.Core.Writer
Imports NUnit.Framework




Namespace Tests

    <TestFixture>
    Public Class DivorcedNameRuleTests

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub DivorcedNameRule_Should_Convert_Gesch()

            Dim inputLines = {
        "0 @I1@ INDI",
        "1 NAME Anna /Müller gesch./",
        "2 GIVN Anna",
        "2 SURN Müller gesch.",
        "1 SEX F"
    }

            Dim parser As New Gedcom7Parser()

            Dim document =
        parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
        New DivorcedNameRule())

            Dim result =
        engine.Execute(document)

            Dim writer As New Gedcom7Writer()

            Dim outputLines =
        writer.WriteLines(document)

            Assert.That(
        result.Changes,
        [Is].EqualTo(1))

            Assert.That(
        outputLines,
        Does.Contain("2 TYPE DIVORCED"))

        End Sub

        <Test>
        Public Sub DivorcedNameRule_Should_Handle_Gesch_Without_Dot()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller gesch/",
                "2 SURN Müller gesch"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New DivorcedNameRule())

            Dim result =
                engine.Execute(document)

            Assert.That(
                result.Changes,
                [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub DivorcedNameRule_Should_Handle_GESCH()

            Dim inputLines = {
                "0 @I1@ INDI",
                "1 NAME Anna /Müller GESCH./",
                "2 SURN Müller GESCH."
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(inputLines)

            Dim engine As New RuleEngine()

            engine.AddRule(
                New DivorcedNameRule())

            Dim result =
                engine.Execute(document)

            Assert.That(
                result.Changes,
                [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub DivorcedNameRule_Should_Not_Change_Normal_Name()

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
                New DivorcedNameRule())

            Dim result =
                engine.Execute(document)

            Assert.That(
                result.Changes,
                [Is].EqualTo(0))

        End Sub

        <Test>
        Public Sub DivorcedNameRule_Should_Use_V551_Type()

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
                .Value = "Anna /Müller gesch./"
            }

            nameNode.AddChild(
                New GedcomNode With {
                    .Level = 2,
                    .Tag = "SURN",
                    .Value = "Müller gesch."
                })

            indi.AddChild(nameNode)

            doc.Records.Add(indi)

            Dim context =
                New RuleContext(doc)

            Dim rule As New DivorcedNameRule()

            rule.Apply(context)

            Dim typeNode =
                nameNode.FindFirstChild("TYPE")

            Assert.That(
                typeNode.Value,
                [Is].EqualTo("divorced"))

        End Sub
    End Class

End Namespace
