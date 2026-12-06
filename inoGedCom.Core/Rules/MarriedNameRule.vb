Imports System.Text.RegularExpressions
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules

Namespace Rules

    Public Class MarriedNameRule
        Inherits RuleBase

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

                    If Not Regex.IsMatch(
                        surname,
                        "\s+geb\.?$",
                        RegexOptions.IgnoreCase) Then

                        Continue For

                    End If

                    surname =
                        Regex.Replace(
                            surname,
                            "\s+geb\.?$",
                            "",
                            RegexOptions.IgnoreCase)

                    surnNode.Value =
                        surname.Trim()

                    If Not String.IsNullOrWhiteSpace(
                        nameNode.Value) Then

                        nameNode.Value =
                            Regex.Replace(
                                nameNode.Value,
                                "\s+geb\.?/",
                                "/",
                                RegexOptions.IgnoreCase)

                        nameNode.Value =
                            nameNode.Value.Trim()

                    End If

                    Dim typeNode =
                        EnsureTypeNode(nameNode)

                    typeNode.Value = "MARRIED"

                    AddChange()

                    AddMessage(
                        indi,
                        $"Nachname '{surname}' als MARRIED gekennzeichnet")

                Next

            Next

            Return Result

        End Function

    End Class

End Namespace
