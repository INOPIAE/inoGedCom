Imports System.Text.RegularExpressions
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Services
Imports inoGedCom.Core.Rules

Public Class RuleAnalyzer

    Public Function Analyze(
        document As GedcomDocument
    ) As List(Of RuleAnalysisResult)

        Dim results As New List(Of RuleAnalysisResult)

        results.Add(
            AnalyzeRule(
                document,
                "MarriedNameRule",
                "geb"))

        results.Add(
            AnalyzeRule(
                document,
                "WidowedNameRule",
                "verw"))

        results.Add(
            AnalyzeRule(
                document,
                "DivorcedNameRule",
                "gesch"))

        Return results

    End Function

    Private Function AnalyzeRule(
        document As GedcomDocument,
        ruleName As String,
        pattern As String
    ) As RuleAnalysisResult

        Dim count As Integer = 0

        Dim walker As New GedcomWalker()

        For Each indi In
            walker.FindRecords(
                document,
                "INDI")

            For Each nameNode In
                indi.FindChildren("NAME")

                Dim surnNode =
                    nameNode.FindFirstChild("SURN")

                If surnNode Is Nothing Then
                    Continue For
                End If

                If Regex.IsMatch(
                    surnNode.Value,
                    "\s+" &
                    Regex.Escape(pattern) &
                    "\.?$",
                    RegexOptions.IgnoreCase) Then

                    count += 1

                End If

            Next

        Next

        Return New RuleAnalysisResult With {
            .RuleName = ruleName,
            .MatchCount = count
        }

    End Function

End Class