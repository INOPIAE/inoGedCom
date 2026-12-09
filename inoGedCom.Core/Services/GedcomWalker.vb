Imports inoGedCom.Core.Models

Namespace Services

    Public Class GedcomWalker

        Public Iterator Function Walk(
            document As GedcomDocument
        ) As IEnumerable(Of GedcomNode)

            For Each record In document.Records

                Yield record

                For Each node In Walk(record)

                    Yield node

                Next

            Next

        End Function

        Public Iterator Function Walk(
            root As GedcomNode
        ) As IEnumerable(Of GedcomNode)

            For Each child In root.Children

                Yield child

                For Each descendant In Walk(child)

                    Yield descendant

                Next

            Next

        End Function



        Public Iterator Function FindNodes(
    document As GedcomDocument,
    tag As String
) As IEnumerable(Of GedcomNode)

            For Each node In Walk(document)

                If String.Equals(
                    node.Tag,
                    tag,
                    StringComparison.OrdinalIgnoreCase) Then

                    Yield node

                End If

            Next

        End Function

        Public Function FindFirstNode(
    document As GedcomDocument,
    tag As String
) As GedcomNode

            Return FindNodes(
                document,
                tag).
                FirstOrDefault()

        End Function

        Public Function FindRecords(
    document As GedcomDocument,
    tag As String
) As IEnumerable(Of GedcomRecord)

            Return document.
                Records.
                Where(Function(r)
                          Return String.Equals(
                              r.Tag,
                              tag,
                              StringComparison.OrdinalIgnoreCase)
                      End Function)

        End Function

        Public Function FindRecordByXRefId(
    document As GedcomDocument,
    xrefId As String
) As GedcomRecord

            Return document.
                Records.
                FirstOrDefault(
                    Function(r)

                        Return String.Equals(
                            r.XRefId,
                            xrefId,
                            StringComparison.OrdinalIgnoreCase)

                    End Function)

        End Function

    End Class

End Namespace