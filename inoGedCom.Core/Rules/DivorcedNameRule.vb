Imports inoGedCom.Core.Rules

Namespace Rules

    Public Class DivorcedNameRule
        Inherits NameTypeRuleBase

        Protected Overrides ReadOnly Property Pattern As String
            Get
                Return "gesch"
            End Get
        End Property

        Protected Overrides ReadOnly Property Gedcom7Type As String
            Get
                Return "DIVORCED"
            End Get
        End Property

        Protected Overrides ReadOnly Property Gedcom551Type As String
            Get
                Return "divorced"
            End Get
        End Property

    End Class

End Namespace
