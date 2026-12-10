Imports System.Linq
Imports System.Text.RegularExpressions
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services

Namespace Rules

    ''' <summary>
    ''' Bereinigt führende, nachgestellte und doppelte Leerzeichen
    ''' in ausgewählten GEDCOM-Feldern.
    ''' </summary>
    ''' <remarks>
    ''' Verarbeitete Tags:
    ''' - NAME
    ''' - PLAC
    ''' - ADDR
    '''
    ''' Beispiele:
    '''
    ''' " Osterode "
    ''' -> "Osterode"
    '''
    ''' "Bad   Lauterberg"
    ''' -> "Bad Lauterberg"
    '''
    ''' "Hans    Joachim   /Müller/"
    ''' -> "Hans Joachim /Müller/"
    '''
    ''' NOTE-, TEXT-, CONT- und CONC-Inhalte werden
    ''' bewusst nicht verändert.
    ''' </remarks>
    Public Class WhitespaceCleanupRule
        Inherits RuleBase

        Private Shared ReadOnly SupportedTags As String() =
        {
            "NAME",
            "PLAC",
            "ADDR"
        }

        ''' <summary>
        ''' Bereinigt Leerzeichen in NAME-, PLAC- und ADDR-Knoten.
        ''' </summary>
        Public Overrides Function Apply(context As RuleContext) As RuleResult

            Dim walker As New GedcomWalker()

            ' Snapshot erzeugen, damit die Iteration stabil bleibt,
            ' auch wenn spätere Regeln den Baum verändern.
            Dim nodes = walker.Walk(context.Document).ToList()

            For Each node In nodes

                If node Is Nothing Then
                    Continue For
                End If

                If Not SupportedTags.Contains(node.Tag, StringComparer.OrdinalIgnoreCase) Then

                    Continue For

                End If

                Dim originalValue = If(node.Value, String.Empty)

                Dim cleanedValue = NormalizeWhitespace(originalValue)

                If String.Equals(originalValue, cleanedValue, StringComparison.Ordinal) Then

                    Continue For

                End If

                node.Value = cleanedValue

                AddChange()

                Dim record = node.GetRootRecord()

                If record IsNot Nothing Then

                    AddMessage(record, $"{node.Tag}: '{originalValue}' → '{cleanedValue}'")

                End If

            Next

            Return Result

        End Function

        ''' <summary>
        ''' Entfernt führende und nachgestellte Leerzeichen und
        ''' reduziert mehrere Leerzeichen auf ein einzelnes.
        ''' </summary>
        Private Function NormalizeWhitespace(value As String) As String

            If String.IsNullOrWhiteSpace(value) Then

                Return value

            End If

            Return Regex.Replace(value.Trim(), "\s+", " ")

        End Function

    End Class

End Namespace