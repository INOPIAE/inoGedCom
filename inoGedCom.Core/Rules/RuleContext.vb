Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Services

Namespace Rules

    Public Class RuleContext

        Public Property Document As GedcomDocument

        Public Property PlaceMappings As List(Of PlaceMapping)

        Public Property Walker As GedcomWalker

        Public Sub New(
            document As GedcomDocument
        )

            Me.Document = document
            Me.Walker = New GedcomWalker()

        End Sub

    End Class

End Namespace
