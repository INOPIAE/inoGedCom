Imports System.Security.Cryptography
Imports System.Text
Imports inoGedCom.Core.Models

Namespace Services

    ''' <summary>
    ''' Berechnet einen SHA-256-Fingerabdruck
    ''' des aktuellen GEDCOM-Dokuments.
    ''' </summary>
    Public NotInheritable Class GedcomDocumentFingerprint

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Berechnet den Fingerabdruck aus sämtlichen
        ''' GEDCOM-Datensätzen und deren Unterknoten.
        ''' </summary>
        Public Shared Function Calculate(
            document As GedcomDocument
        ) As String

            If document Is Nothing Then
                Throw New ArgumentNullException(NameOf(document))
            End If

            Dim builder As New StringBuilder()

            For Each record In document.Records

                AppendValue(builder, record.XRefId)

                AppendNode(builder, record)

            Next

            Dim bytes =
                Encoding.UTF8.GetBytes(
                    builder.ToString())

            Dim hash =
                SHA256.HashData(bytes)

            Return Convert.ToHexString(hash)

        End Function

        Private Shared Sub AppendNode(
            builder As StringBuilder,
            node As GedcomNode
        )

            builder.Append(node.Level)
            builder.Append("|")

            AppendValue(builder, node.Tag)
            AppendValue(builder, node.Value)

            builder.Append(node.Children.Count)
            builder.AppendLine()

            For Each child In node.Children

                AppendNode(builder, child)

            Next

        End Sub

        Private Shared Sub AppendValue(
            builder As StringBuilder,
            value As String
        )

            If value Is Nothing Then

                builder.Append("-1:")

            Else

                builder.Append(value.Length)
                builder.Append(":")
                builder.Append(value)

            End If

            builder.AppendLine()

        End Sub

    End Class

End Namespace
