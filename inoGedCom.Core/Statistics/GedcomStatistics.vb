Imports inoGedCom.Core.Enums

Namespace Statistics

    Public Class GedcomStatistics

        Public Property Version As GedcomVersion = GedcomVersion.Unknown

        Public Property RecordCount As Integer

        Public Property NodeCount As Integer

        Public ReadOnly Property RecordTypes As New Dictionary(Of String, Integer)

        Public ReadOnly Property Individuals As Integer
            Get
                Return GetCount("INDI")
            End Get
        End Property

        Public ReadOnly Property Families As Integer
            Get
                Return GetCount("FAM")
            End Get
        End Property

        Public ReadOnly Property Sources As Integer
            Get
                Return GetCount("SOUR")
            End Get
        End Property

        Public Overrides Function ToString() As String

            Dim sb As New Text.StringBuilder()

            sb.AppendLine($"Version: {Version}")
            sb.AppendLine($"Records: {RecordCount}")
            sb.AppendLine($"Nodes: {NodeCount}")

            For Each item In RecordTypes

                sb.AppendLine(
                    $"{item.Key}: {item.Value}")

            Next

            Return sb.ToString()

        End Function

        Private Function GetCount(tag As String) As Integer

            If RecordTypes.ContainsKey(tag) Then
                Return RecordTypes(tag)
            End If

            Return 0

        End Function
    End Class

End Namespace