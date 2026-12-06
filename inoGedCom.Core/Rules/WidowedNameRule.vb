
Namespace Rules

    Public Class WidowedNameRule
        Inherits NameTypeRuleBase

        Protected Overrides ReadOnly Property Pattern As String
            Get
                Return "verw"
            End Get
        End Property

        Protected Overrides ReadOnly Property GedcomNameType As String
            Get
                Return "WIDOWED"
            End Get
        End Property

    End Class

End Namespace
