Imports inoGedCom.Core.Models
Imports inoGedCom.Models

Namespace Interfaces

    Public Interface IGedcomParser

        Function Load(
            fileName As String
        ) As GedcomDocument

    End Interface

End Namespace