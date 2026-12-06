Imports inoGedCom.Core.Models

Namespace Interfaces

    Public Interface IGedcomWriter

        Sub Save(
            document As GedcomDocument,
            fileName As String
        )

    End Interface

End Namespace