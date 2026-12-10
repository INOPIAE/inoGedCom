Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services

Namespace Rules

    Public Class PlaceCorrectionRule
        Inherits RuleBase

        Public Overrides Function Apply(
            context As RuleContext
        ) As RuleResult

            Dim walker As New GedcomWalker()

            Dim mappings As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

            If context.PlaceMappings Is Nothing Then
                Throw New InvalidOperationException("PlaceMappings ist Nothing")
            End If


            For Each mapping In context.PlaceMappings

                If String.IsNullOrWhiteSpace(mapping.Variante) Then

                    Continue For

                End If

                If Not mappings.ContainsKey(mapping.Variante) Then

                    mappings.Add(mapping.Variante, mapping.Korrekturwert)

                End If

            Next


            For Each placNode In
                walker.FindNodes(
                    context.Document,
                    "PLAC").ToList()

                Dim currentValue =
                    If(
                        placNode.Value,
                        String.Empty).
                    Trim()

                If Not mappings.ContainsKey(
                    currentValue) Then

                    Continue For

                End If

                Dim correctedValue =
                    mappings(currentValue)

                If String.Equals(
                    currentValue,
                    correctedValue,
                    StringComparison.Ordinal) Then

                    Continue For

                End If

                placNode.Value =
                    correctedValue

                AddChange()

                Dim record =
                    placNode.GetRootRecord()

                If record IsNot Nothing Then

                    AddMessage(
                        record,
                        $"PLAC '{currentValue}' → '{correctedValue}' korrigiert")

                End If

            Next

            Return Result

        End Function

    End Class

End Namespace
