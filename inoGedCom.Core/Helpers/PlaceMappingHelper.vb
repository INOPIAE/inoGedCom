Imports inoGedCom.Core.Models

Namespace Helpers

    Public NotInheritable Class PlaceMappingHelper

        Private Sub New()
        End Sub

        Public Shared Function IsCorrectionRequired(variante As String, korrekturwert As String) As Boolean

            If String.IsNullOrWhiteSpace(variante) Then
                Return False
            End If

            If String.IsNullOrWhiteSpace(korrekturwert) Then
                Return False
            End If

            Return Not String.Equals(variante, korrekturwert, StringComparison.OrdinalIgnoreCase)

        End Function

        Public Shared Function IsReplacementRequired(korrekturwert As String, ersetzungswert As String) As Boolean

            If String.IsNullOrWhiteSpace(korrekturwert) Then
                Return False
            End If

            If String.IsNullOrWhiteSpace(ersetzungswert) Then
                Return False
            End If

            Return Not String.Equals(korrekturwert, ersetzungswert, StringComparison.OrdinalIgnoreCase)

        End Function

    End Class

End Namespace
