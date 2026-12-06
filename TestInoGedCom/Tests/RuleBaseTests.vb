Imports NUnit.Framework
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules

<TestFixture>
Public Class RuleBaseTests

    Private Class TestRule
        Inherits RuleBase

        Public Overrides Function Apply(
            context As RuleContext
        ) As RuleResult

            AddChange()

            Return Result

        End Function

        Public Function GetResult() As RuleResult

            Return Result

        End Function

        Public Function TestEnsureTypeNode(
            nameNode As GedcomNode
        ) As GedcomNode

            Return EnsureTypeNode(nameNode)

        End Function

        Public Function TestFindTypeNode(
            nameNode As GedcomNode
        ) As GedcomNode

            Return FindTypeNode(nameNode)

        End Function

        Public Sub TestAddMessage(
            record As GedcomRecord,
            message As String
        )

            AddMessage(
                record,
                message)

        End Sub

    End Class

    <Test>
    Public Sub AddChange_Should_Increment_Changes()

        Dim rule As New TestRule()

        Dim context As New RuleContext(
            New GedcomDocument())

        Dim result =
            rule.Apply(context)

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    <Test>
    Public Sub AddMessage_Should_Add_Message()

        Dim rule As New TestRule()

        Dim record As New GedcomRecord With {
            .XRefId = "@I1@",
            .Tag = "INDI"
        }

        rule.TestAddMessage(
            record,
            "Testmeldung")

        Dim result =
            rule.GetResult()

        Assert.That(
            result.Messages.Count,
            [Is].EqualTo(1))

        Assert.That(
            result.Messages(0).RecordId,
            [Is].EqualTo("@I1@"))

        Assert.That(
            result.Messages(0).Message,
            [Is].EqualTo("Testmeldung"))

    End Sub

    <Test>
    Public Sub FindTypeNode_Should_Return_Existing_Node()

        Dim rule As New TestRule()

        Dim nameNode As New GedcomNode With {
            .Tag = "NAME"
        }

        Dim typeNode As New GedcomNode With {
            .Tag = "TYPE",
            .Value = "MARRIED"
        }

        nameNode.AddChild(typeNode)

        Dim result =
            rule.TestFindTypeNode(nameNode)

        Assert.That(
            result,
            [Is].SameAs(typeNode))

    End Sub

    <Test>
    Public Sub FindTypeNode_Should_Return_Nothing()

        Dim rule As New TestRule()

        Dim nameNode As New GedcomNode With {
            .Tag = "NAME"
        }

        Dim result =
            rule.TestFindTypeNode(nameNode)

        Assert.That(
            result,
            [Is].Null)

    End Sub

    <Test>
    Public Sub EnsureTypeNode_Should_Create_Node()

        Dim rule As New TestRule()

        Dim nameNode As New GedcomNode With {
            .Level = 1,
            .Tag = "NAME"
        }

        Dim typeNode =
            rule.TestEnsureTypeNode(nameNode)

        Assert.That(
            typeNode,
            [Is].Not.Null)

        Assert.That(
            typeNode.Tag,
            [Is].EqualTo("TYPE"))

        Assert.That(
            typeNode.Level,
            [Is].EqualTo(2))

        Assert.That(
            nameNode.Children.Count,
            [Is].EqualTo(1))

        Assert.That(
            nameNode.Children(0),
            [Is].SameAs(typeNode))

    End Sub

    <Test>
    Public Sub EnsureTypeNode_Should_Return_Existing_Node()

        Dim rule As New TestRule()

        Dim nameNode As New GedcomNode With {
            .Level = 1,
            .Tag = "NAME"
        }

        Dim existingType As New GedcomNode With {
            .Level = 2,
            .Tag = "TYPE",
            .Value = "MARRIED"
        }

        nameNode.AddChild(existingType)

        Dim result =
            rule.TestEnsureTypeNode(nameNode)

        Assert.That(
            result,
            [Is].SameAs(existingType))

        Assert.That(
            nameNode.Children.Count,
            [Is].EqualTo(1))

    End Sub

End Class