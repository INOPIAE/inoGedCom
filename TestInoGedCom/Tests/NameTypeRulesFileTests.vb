Imports System.IO
Imports NUnit.Framework
Imports TestInoGedCom.Helpers
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Writer

<TestFixture>
Public Class NameTypeRulesFileTests

    <Test>
    Public Sub NameTypeRules_Should_Process_File()

        ' Arrange

        Dim baseFolder =
            Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "TestData")

        Dim inputFile =
            Path.Combine(
                baseFolder,
                "Input",
                "NameTypeRules.ged")

        Dim expectedFile =
            Path.Combine(
                baseFolder,
                "Expected",
                "NameTypeRules.ged")

        Dim parser As New Gedcom7Parser()

        Dim document =
            parser.Load(inputFile)

        Dim engine As New inoGedCom.Core.Services.RuleEngine()

        engine.AddRule(
            New MarriedNameRule())

        engine.AddRule(
            New WidowedNameRule())

        engine.AddRule(
            New DivorcedNameRule())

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
            [Is].EqualTo(5))

        Assert.That(outputLines.NormalizeGedcom(), [Is].EqualTo(expectedLines.NormalizeGedcom()))

    End Sub


End Class