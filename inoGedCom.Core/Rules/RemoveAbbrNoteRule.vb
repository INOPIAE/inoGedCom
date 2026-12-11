Imports inoGedCom.Core.Models

Namespace Rules

    ''' <summary>
    ''' Entfernt NOTE-Knoten, die ABBR-Informationen enthalten.
    ''' </summary>
    '''
    ''' <remarks>
    ''' Unterstützt beide Varianten:
    '''
    ''' 2 NOTE ABBR Ort,...
    '''
    ''' sowie
    '''
    ''' 2 NOTE
    ''' 3 CONT ABBR Ort,...
    '''
    ''' Beim Löschen des NOTE-Knotens werden alle untergeordneten
    ''' CONT-Knoten automatisch mit entfernt.
    ''' </remarks>
    Public Class RemoveAbbrNoteRule
        Inherits RuleBase

        Public Overrides Function Apply(
            context As RuleContext
        ) As RuleResult

            Dim result As New RuleResult()

            If context Is Nothing OrElse
               context.Document Is Nothing Then

                Return result

            End If

            Dim notes = context.Walker.
                FindNodes(context.Document, "NOTE").
                ToList()

            For Each note In notes

                Dim isAbbrNote As Boolean = False

                ' Variante:
                ' 2 NOTE ABBR ...
                If Not String.IsNullOrWhiteSpace(note.Value) Then

                    isAbbrNote =
                        note.Value.StartsWith(
                            "ABBR",
                            StringComparison.OrdinalIgnoreCase)

                End If

                ' Variante:
                ' 2 NOTE
                ' 3 CONT ABBR ...
                If Not isAbbrNote Then

                    Dim firstCont =
                        note.FindFirstChild("CONT")

                    If firstCont IsNot Nothing AndAlso
                       Not String.IsNullOrWhiteSpace(firstCont.Value) Then

                        isAbbrNote =
                            firstCont.Value.StartsWith(
                                "ABBR",
                                StringComparison.OrdinalIgnoreCase)

                    End If

                End If

                If Not isAbbrNote Then
                    Continue For
                End If

                If note.Parent Is Nothing Then
                    Continue For
                End If

                Dim record = note.GetRootRecord()

                note.Parent.Children.Remove(note)

                result.Changes += 1

                result.Messages.Add(
                    New RuleMessage With {
                        .RecordId = If(record?.XRefId, String.Empty),
                        .Message = "ABBR-Note entfernt"
                    })

            Next

            Return result

        End Function

    End Class

End Namespace
