Imports System.Text.RegularExpressions
Imports inoGedCom.Core.Models

Namespace Rules

    Public MustInherit Class NameTypeRuleBase
        Inherits RuleBase

        Protected MustOverride ReadOnly Property Pattern As String

        Protected MustOverride ReadOnly Property GedcomNameType As String

        Public Overrides Function Apply(
            context As RuleContext
        ) As RuleResult

            For Each indi In
                context.Walker.FindRecords(
                    context.Document,
                    "INDI")

                For Each nameNode In indi.FindChildren("NAME")

                    Dim surnNode =
                        nameNode.FindFirstChild("SURN")

                    If surnNode Is Nothing Then
                        Continue For
                    End If

                    Dim surname =
                        surnNode.Value.Trim()

                    Dim regexPattern =
                        $"\s+{Regex.Escape(Pattern)}\.?$"

                    If Not Regex.IsMatch(
                        surname,
                        regexPattern,
                        RegexOptions.IgnoreCase) Then

                        Continue For

                    End If

                    surname =
                        Regex.Replace(
                            surname,
                            regexPattern,
                            "",
                            RegexOptions.IgnoreCase)

                    surnNode.Value =
                        surname.Trim()

                    If Not String.IsNullOrWhiteSpace(
                        nameNode.Value) Then

                        nameNode.Value =
                            Regex.Replace(
                                nameNode.Value,
                                $"\s+{Regex.Escape(Pattern)}\.?/",
                                "/",
                                RegexOptions.IgnoreCase)

                        nameNode.Value =
                            nameNode.Value.Trim()

                    End If

                    Dim typeNode =
                        EnsureTypeNode(nameNode)

                    typeNode.Value =
                        GedcomNameType

                    AddChange()

                    AddMessage(
                        indi,
                        $"Nachname '{surname}' als {GedcomNameType} gekennzeichnet")

                Next

            Next

            Return Result

        End Function

    End Class

End Namespace