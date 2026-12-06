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

<TestFixture>
Public Class NameTypeRuleIntegrationTests

    <Test>
    Public Sub MarriedNameRule_Should_Set_Married_Type()

        Dim inputLines = {
            "0 @I1@ INDI",
            "1 NAME Anna /Müller geb./",
            "2 SURN Müller geb."
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(inputLines)

        Dim engine As New RuleEngine()

        engine.AddRule(
            New MarriedNameRule())

        Dim result =
            engine.Execute(document)

        Dim writer As New Gedcom7Writer()

        Dim output =
            writer.WriteLines(document)

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

        CollectionAssert.Contains(
            output,
            "2 TYPE MARRIED")

    End Sub

    <Test>
    Public Sub WidowedNameRule_Should_Set_Widowed_Type()

        Dim inputLines = {
            "0 @I1@ INDI",
            "1 NAME Anna /Müller verw./",
            "2 SURN Müller verw."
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

        Dim output =
            writer.WriteLines(document)

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

        CollectionAssert.Contains(
            output,
            "2 TYPE WIDOWED")

    End Sub

    <Test>
    Public Sub Multiple_NameTypeRules_Should_Work_Together()

        Dim inputLines = {
            "0 @I1@ INDI",
            "1 NAME Anna /Müller geb./",
            "2 SURN Müller geb.",
            "0 @I2@ INDI",
            "1 NAME Berta /Schmidt verw./",
            "2 SURN Schmidt verw."
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(inputLines)

        Dim engine As New RuleEngine()

        engine.AddRule(
            New MarriedNameRule())

        engine.AddRule(
            New WidowedNameRule())

        Dim result =
            engine.Execute(document)

        Dim writer As New Gedcom7Writer()

        Dim output =
            writer.WriteLines(document)

        Assert.That(
            result.Changes,
            [Is].EqualTo(2))

        CollectionAssert.Contains(
            output,
            "2 TYPE MARRIED")

        CollectionAssert.Contains(
            output,
            "2 TYPE WIDOWED")

    End Sub

    <Test>
    Public Sub AlreadyTyped_Name_Should_Not_Be_Changed_Again()

        Dim inputLines = {
            "0 @I1@ INDI",
            "1 NAME Anna /Müller/",
            "2 SURN Müller",
            "2 TYPE MARRIED"
        }

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Parse(inputLines)

        Dim engine As New RuleEngine()

        engine.AddRule(
            New MarriedNameRule())

        Dim result =
            engine.Execute(document)

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

    End Sub

End Class

