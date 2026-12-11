Imports inoGedCom.Core.Models

Namespace Rules

    ''' <summary>
    ''' Entfernt IDNO-Einträge, deren Wert mit "X" beginnt.
    ''' </summary>
    Public Class RemoveXIdnoRule
        Inherits RuleBase

        Public Overrides Function Apply(
            context As RuleContext
        ) As RuleResult

            Dim result As New RuleResult()

            If context Is Nothing OrElse
               context.Document Is Nothing Then

                Return result

            End If

            Dim idnoNodes = context.Walker.
                FindNodes(context.Document, "IDNO").
                ToList()

            For Each idno In idnoNodes

                If String.IsNullOrWhiteSpace(idno.Value) Then
                    Continue For
                End If

                If Not idno.Value.Trim().
                    StartsWith("X",
                               StringComparison.OrdinalIgnoreCase) Then

                    Continue For

                End If

                Dim parent = idno.Parent

                If parent Is Nothing Then
                    Continue For
                End If

                Dim record = idno.GetRootRecord()

                parent.Children.Remove(idno)

                result.Changes += 1

                result.Messages.Add(
                    New RuleMessage With {
                        .RecordId = If(record?.XRefId, String.Empty),
                        .Message = $"IDNO entfernt: {idno.Value}"
                    })

            Next

            Return result

        End Function

    End Class

End Namespace
