Imports inoGedCom.Core.Enums

Namespace Statistics

    Public Class GedcomStatistics

        Public Property Version As GedcomVersion = GedcomVersion.Unknown

        Public Property RecordCount As Integer

        Public Property NodeCount As Integer

        Public ReadOnly Property RecordTypes As New Dictionary(Of String, Integer)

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

    End Class

End Namespace