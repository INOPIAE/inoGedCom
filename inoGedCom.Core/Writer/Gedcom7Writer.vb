Imports inoGedCom.Core.Interfaces
Imports inoGedCom.Core.Models
Imports System.IO

Namespace Writer

    Public Class Gedcom7Writer
        Implements IGedcomWriter

        Public Sub Save(document As GedcomDocument, fileName As String) Implements IGedcomWriter.Save

            Dim lines = WriteLines(document)

            File.WriteAllLines(fileName, lines)

        End Sub


        Public Function WriteLines(document As GedcomDocument) As List(Of String)

            Dim result As New List(Of String)

            For Each record In document.Records

                WriteRecord(record, result)

            Next

            Return result

        End Function

        Private Sub WriteRecord(record As GedcomRecord, output As List(Of String))

            If String.IsNullOrWhiteSpace(record.XRefId) Then

                output.Add($"0 {record.Tag}")

            Else

                output.Add($"0 {record.XRefId} {record.Tag}")

            End If

            For Each child In record.Children

                WriteNode(child, output)

            Next

        End Sub

        Private Sub WriteNode(node As GedcomNode, output As List(Of String))

            Dim line As String = $"{node.Level} {node.Tag}"

            If Not String.IsNullOrWhiteSpace(node.Value) Then

                line &= $" {node.Value}"

            End If

            output.Add(line)

            For Each child In node.Children

                WriteNode(child, output)

            Next

        End Sub

    End Class

End Namespace