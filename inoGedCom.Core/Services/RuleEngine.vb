Imports inoGedCom.Core.Interfaces
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports inoGedCom.Interfaces
Imports inoGedCom.Models

Namespace Services

    Public Class RuleEngine

        Private ReadOnly _rules As New List(Of IGedcomRule)

        Public Sub AddRule(
            rule As IGedcomRule
        )

            _rules.Add(rule)

        End Sub

        Public Function Execute(
    document As GedcomDocument
) As RuleResult

            Dim context As New RuleContext(document)

            Dim result As New RuleResult()

            For Each rule In _rules

                Dim ruleResult =
            rule.Apply(context)

                result.Changes +=
            ruleResult.Changes

                result.Messages.AddRange(
            ruleResult.Messages)

            Next

            Return result

        End Function

    End Class

End Namespace