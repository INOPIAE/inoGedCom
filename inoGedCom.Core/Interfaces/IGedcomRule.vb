Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules

Namespace Interfaces

    Public Interface IGedcomRule

        Function Apply(
        context As RuleContext
    ) As RuleResult

    End Interface

End Namespace