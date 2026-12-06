Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Statistics

Namespace Services

    Public Class GedcomStatisticsService

        Public Function CreateStatistics(document As GedcomDocument) As GedcomStatistics

            If document Is Nothing Then
                Throw New ArgumentNullException(NameOf(document))
            End If

            Dim result As New GedcomStatistics()

            result.Version = document.Version

            result.RecordCount =
                document.Records.Count

            Dim walker As New GedcomWalker()

            Dim totalNodes = walker.Walk(document).Count()

            result.NodeCount = Math.Max(0, totalNodes - document.Records.Count)

            For Each record In document.Records

                If result.RecordTypes.ContainsKey(record.Tag) Then

                    result.RecordTypes(record.Tag) += 1

                Else

                    result.RecordTypes.Add(record.Tag, 1)

                End If

            Next

            Return result

        End Function

    End Class

End Namespace