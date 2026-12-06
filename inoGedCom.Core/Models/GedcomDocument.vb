Imports inoGedCom.Core.Enums

Namespace Models

    Public Class GedcomDocument

        Public Property Version As GedcomVersion = GedcomVersion.Unknown

        Public ReadOnly Property Records As New List(Of GedcomRecord)

    End Class

End Namespace