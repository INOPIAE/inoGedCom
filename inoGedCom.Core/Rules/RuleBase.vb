Imports inoGedCom.Core.Interfaces
Imports inoGedCom.Core.Models


Namespace Rules

    Public MustInherit Class RuleBase
        Implements IGedcomRule

        Protected ReadOnly Property Result As New RuleResult()

        Public MustOverride Function Apply(
            context As RuleContext
        ) As RuleResult Implements IGedcomRule.Apply

        Protected Sub AddChange()

            Result.Changes += 1

        End Sub

        Protected Sub AddMessage(
            record As GedcomRecord,
            message As String
        )

            Dim recordId As String = ""

            If record IsNot Nothing Then
                recordId = record.XRefId
            End If

            Result.Messages.Add(
                New RuleMessage With {
                    .RecordId = recordId,
                    .Message = message
                })

        End Sub

        Protected Function FindTypeNode(
            nameNode As GedcomNode
        ) As GedcomNode

            Return nameNode.
                FindFirstChild("TYPE")

        End Function

        Protected Function EnsureTypeNode(
            nameNode As GedcomNode
        ) As GedcomNode

            Dim typeNode =
                FindTypeNode(nameNode)

            If typeNode IsNot Nothing Then
                Return typeNode
            End If

            typeNode = New GedcomNode With {
                .Level = nameNode.Level + 1,
                .Tag = "TYPE"
            }

            nameNode.AddChild(typeNode)

            Return typeNode

        End Function

    End Class

End Namespace
