Imports System.Runtime.CompilerServices
Imports inoGedCom.Core.Models

Namespace Extensions

    Public Module GedcomNodeExtensions

        <Extension>
        Public Function ChildValue(
            node As GedcomNode,
            tag As String
        ) As String

            Dim child =
                node.FindFirstChild(tag)

            If child Is Nothing Then
                Return String.Empty
            End If

            Return child.Value

        End Function

        <Extension>
        Public Iterator Function Descendants(
           node As GedcomNode
       ) As IEnumerable(Of GedcomNode)

            For Each child In node.Children

                Yield child

                For Each descendant In child.Descendants()

                    Yield descendant

                Next

            Next

        End Function

        <Extension>
        Public Iterator Function DescendantsByTag(
    node As GedcomNode,
    tag As String
) As IEnumerable(Of GedcomNode)

            For Each descendant In node.Descendants()

                If String.Equals(
                    descendant.Tag,
                    tag,
                    StringComparison.OrdinalIgnoreCase) Then

                    Yield descendant

                End If

            Next

        End Function
    End Module

End Namespace