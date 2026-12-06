Namespace Rules

    Public Class MarriedNameRule
        Inherits NameTypeRuleBase

        Protected Overrides ReadOnly Property Pattern As String
            Get
                Return "geb"
            End Get
        End Property

        Protected Overrides ReadOnly Property GedcomNameType As String
            Get
                Return "MARRIED"
            End Get
        End Property

    End Class

End Namespace