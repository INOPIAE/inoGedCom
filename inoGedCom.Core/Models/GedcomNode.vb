Namespace Models

    Public Class GedcomNode

        Public Property Level As Integer

        Public Property Tag As String = String.Empty

        Public Property Value As String = String.Empty

        Public Property Parent As GedcomNode

        Public ReadOnly Property Children As New List(Of GedcomNode)

        Public Sub AddChild(child As GedcomNode)

            child.Parent = Me

            Children.Add(child)

        End Sub

        Public Function FindChildren(
            tag As String
        ) As List(Of GedcomNode)

            Return Children.
                Where(Function(c)
                          Return String.Equals(
                              c.Tag,
                              tag,
                              StringComparison.OrdinalIgnoreCase)
                      End Function).
                ToList()

        End Function

        Public Function FindFirstChild(
            tag As String
        ) As GedcomNode

            Return Children.
                FirstOrDefault(Function(c)
                                   Return String.Equals(
                                       c.Tag,
                                       tag,
                                       StringComparison.OrdinalIgnoreCase)
                               End Function)

        End Function

        Public Overrides Function ToString() As String

            Return $"{Level} {Tag} {Value}"

        End Function

    End Class

End Namespace