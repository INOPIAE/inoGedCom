Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports NUnit.Framework

<TestFixture>
Public Class NameTypeRuleBaseTests

    Private Class TestNameTypeRule
        Inherits NameTypeRuleBase

        Protected Overrides ReadOnly Property Pattern As String
            Get
                Return "test"
            End Get
        End Property

        Protected Overrides ReadOnly Property Gedcom7Type As String
            Get
                Return "TESTTYPE"
            End Get
        End Property

        Protected Overrides ReadOnly Property Gedcom551Type As String
            Get
                Return "testtype"
            End Get
        End Property

    End Class

    <Test>
    Public Sub Rule_Should_Set_Type_Node()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI",
            .XRefId = "@I1@"
        }

        Dim nameNode As New GedcomNode With {
            .Level = 1,
            .Tag = "NAME",
            .Value = "Anna /Müller test./"
        }

        Dim surnNode As New GedcomNode With {
            .Level = 2,
            .Tag = "SURN",
            .Value = "Müller test."
        }

        nameNode.AddChild(surnNode)

        indi.AddChild(nameNode)

        document.Records.Add(indi)

        Dim context =
            New RuleContext(document)

        Dim rule As New TestNameTypeRule()

        Dim result =
            rule.Apply(context)

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

        Dim typeNode =
            nameNode.FindFirstChild("TYPE")

        Assert.That(
            typeNode,
            [Is].Not.Null)

        Assert.That(
            typeNode.Value,
            [Is].EqualTo("TESTTYPE"))

    End Sub

    <Test>
    Public Sub Rule_Should_Use_V551_Type()

        Dim document As New GedcomDocument()

        document.Version =
            GedcomVersion.V551

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim nameNode As New GedcomNode With {
            .Level = 1,
            .Tag = "NAME",
            .Value = "Anna /Müller test./"
        }

        Dim surnNode As New GedcomNode With {
            .Level = 2,
            .Tag = "SURN",
            .Value = "Müller test."
        }

        nameNode.AddChild(surnNode)
        indi.AddChild(nameNode)
        document.Records.Add(indi)

        Dim rule As New TestNameTypeRule()

        Dim result =
            rule.Apply(
                New RuleContext(document))

        Dim typeNode =
            nameNode.FindFirstChild("TYPE")

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

        Assert.That(
            typeNode.Value,
            [Is].EqualTo("testtype"))

    End Sub

End Class