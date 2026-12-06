Imports System.Runtime.CompilerServices

Namespace Helpers

    Public Module GedcomTestHelpers

        <Extension>
        Public Function NormalizeGedcom(
            lines As IEnumerable(Of String)
        ) As String()

            Return lines.
                Select(Function(line)

                           If line Is Nothing Then
                               Return String.Empty
                           End If

                           Return line.TrimEnd()

                       End Function).
                Where(Function(line)

                          Return Not String.IsNullOrWhiteSpace(line)

                      End Function).
                ToArray()

        End Function

    End Module

End Namespace
