Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions

Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models

Namespace Services

    ''' <summary>
    ''' Führt einen lesenden Kontrolllauf für
    ''' generische GEDCOM-Knotenregeln durch.
    ''' </summary>
    ''' <remarks>
    ''' Der Service verändert niemals das GEDCOM-Dokument.
    '''
    ''' Er unterstützt:
    '''
    ''' - Suche nach GEDCOM-Tags
    ''' - Beginnt mit
    ''' - Enthält
    ''' - Endet mit
    ''' - Entspricht
    ''' - Platzhalter * und ?
    ''' - Vorschau aller Unterknoten
    ''' - Berechnung geplanter Ersetzungen
    ''' - Zählung geplanter Löschungen
    '''
    ''' Die eigentliche Transformation erfolgt später
    ''' durch eine separate Regel.
    ''' </remarks>
    Public Class NodeRulePreviewService

        ''' <summary>
        ''' Analysiert ein GEDCOM-Dokument anhand
        ''' einer konfigurierten Knotenregel.
        ''' </summary>
        ''' <param name="document">
        ''' Das zu untersuchende GEDCOM-Dokument.
        ''' </param>
        ''' <param name="definition">
        ''' Die Such- und Aktionskonfiguration.
        ''' </param>
        ''' <returns>
        ''' Das Ergebnis des Kontrolllaufs.
        ''' </returns>
        Public Function Analyze(
            document As GedcomDocument,
            definition As NodeRuleDefinition
        ) As NodeRulePreviewResult

            If document Is Nothing Then
                Throw New ArgumentNullException(
                    NameOf(document))
            End If

            If definition Is Nothing Then
                Throw New ArgumentNullException(
                    NameOf(definition))
            End If

            Dim result As New NodeRulePreviewResult With {
                .DocumentFingerprint =
                    GedcomDocumentFingerprint.Calculate(document),
                .RuleFingerprint =
                    CalculateRuleFingerprint(definition)
            }

            If Not definition.IsEnabled Then
                Return result
            End If

            If String.IsNullOrWhiteSpace(
                definition.TargetTag) Then

                Throw New ArgumentException(
                    "Das GEDCOM-Tag darf nicht leer sein.")
            End If

            If String.IsNullOrWhiteSpace(
                definition.SearchPattern) Then

                Throw New ArgumentException(
                    "Das Suchmuster darf nicht leer sein.")
            End If

            Dim walker As New GedcomWalker()

            ' Snapshot erzeugen.
            ' Der Kontrolllauf selbst verändert
            ' keine Knoten.
            Dim nodes =
                walker.FindNodes(
                    document,
                    definition.TargetTag).
                ToList()

            Dim regex =
                BuildSearchRegex(definition)

            If definition.ActionType = NodeActionType.Replace Then

                Dim captureCount = regex.GetGroupNumbers().Count() - 1

                ValidateReplacementPlaceholders(definition.ReplacementValue, captureCount)

            End If

            For Each node In nodes

                If node Is Nothing Then
                    Continue For
                End If

                Dim originalValue =
                    If(node.Value, String.Empty)

                Dim match =
                    regex.Match(originalValue)

                If Not match.Success Then
                    Continue For
                End If

                Dim previewItem As New NodeRulePreviewItem With {
                    .TargetNode = node
                }

                Dim record =
                    node.GetRootRecord()

                If record IsNot Nothing Then

                    previewItem.RecordId =
                        If(record.XRefId, String.Empty)

                End If

                previewItem.Tag =
                    If(node.Tag, String.Empty)

                previewItem.OriginalValue =
                    originalValue

                previewItem.ActionType =
                    definition.ActionType

                previewItem.ChildNodeCount =
                    CountChildNodes(node)

                previewItem.GedcomPreview =
                    BuildGedcomPreview(node)

                Select Case definition.ActionType

                    Case NodeActionType.Clear

                        previewItem.NewValue = ""

                    Case NodeActionType.Delete

                        previewItem.NewValue = ""

                    Case NodeActionType.Replace

                        previewItem.NewValue =
                            BuildReplacementValue(
                                definition.ReplacementValue,
                                match)

                End Select

                result.Items.Add(previewItem)

            Next

            Return result

        End Function

        ''' <summary>
        ''' Erstellt einen regulären Ausdruck
        ''' aus dem Suchmuster.
        ''' </summary>
        ''' <remarks>
        ''' Unterstützte Platzhalter:
        '''
        ''' * = beliebig viele Zeichen
        ''' ? = genau ein Zeichen
        '''
        ''' Jeder Platzhalter erzeugt eine
        ''' Capture-Gruppe.
        ''' </remarks>
        Private Function BuildSearchRegex(
            definition As NodeRuleDefinition
        ) As Regex

            Dim pattern =
                Regex.Escape(
                    definition.SearchPattern)

            ' Platzhalter umwandeln.
            pattern =
                pattern.Replace(
                    "\*",
                    "(.*?)")

            pattern =
                pattern.Replace(
                    "\?",
                    "(.)")

            Select Case definition.MatchType

                Case NodeMatchType.StartsWith

                    pattern = "^" & pattern

                Case NodeMatchType.EndsWith

                    pattern = pattern & "$"

                Case NodeMatchType.Equals

                    pattern = "^" & pattern & "$"

                Case NodeMatchType.Contains

                    ' Keine zusätzlichen Anker.

            End Select

            Dim options =
                RegexOptions.CultureInvariant

            If definition.IgnoreCase Then

                options =
                    options Or
                    RegexOptions.IgnoreCase

            End If

            Return New Regex(
                pattern,
                options,
                TimeSpan.FromSeconds(2))

        End Function

        ''' <summary>
        ''' Erstellt den geplanten Ersetzungswert
        ''' anhand der Capture-Gruppen.
        ''' </summary>
        ''' <remarks>
        ''' Beispiel:
        '''
        ''' Suchmuster:
        ''' https://example.org/person/*
        '''
        ''' Ersetzung:
        ''' https://archive.example.org/person/{1}
        '''
        ''' Ergebnis:
        ''' https://archive.example.org/person/12345
        ''' </remarks>
        Private Function BuildReplacementValue(
            replacement As String,
            match As Match
        ) As String

            Dim result =
                If(replacement, String.Empty)

            For i As Integer =
                match.Groups.Count - 1 To 1 Step -1

                result =
                    result.Replace(
                        "{" & i.ToString() & "}",
                        match.Groups(i).Value)

            Next

            Return result

        End Function

        ''' <summary>
        ''' Zählt alle Unterknoten rekursiv.
        ''' </summary>
        Private Function CountChildNodes(
            node As GedcomNode
        ) As Integer

            Dim count As Integer = 0

            For Each child In node.Children

                count += 1

                count +=
                    CountChildNodes(child)

            Next

            Return count

        End Function

        ''' <summary>
        ''' Erstellt eine vollständige GEDCOM-Darstellung
        ''' des Knotens einschließlich aller Unterknoten.
        ''' </summary>
        Private Function BuildGedcomPreview(
            node As GedcomNode
        ) As String

            Dim builder As New StringBuilder()

            AppendNode(
                builder,
                node)

            Return builder.ToString().TrimEnd()

        End Function

        ''' <summary>
        ''' Schreibt einen GEDCOM-Knoten und seine
        ''' Unterknoten rekursiv in die Vorschau.
        ''' </summary>
        Private Sub AppendNode(
            builder As StringBuilder,
            node As GedcomNode
        )

            builder.Append(
                node.Level)

            builder.Append(" ")

            builder.Append(
                node.Tag)

            If Not String.IsNullOrEmpty(
                node.Value) Then

                builder.Append(" ")

                builder.Append(
                    node.Value)

            End If

            builder.AppendLine()

            For Each child In node.Children

                AppendNode(
                    builder,
                    child)

            Next

        End Sub

        ''' <summary>
        ''' Prüft, ob alle Platzhalter im Ersetzungswert
        ''' auf tatsächlich vorhandene Capture-Gruppen verweisen.
        ''' </summary>
        ''' <exception cref="ArgumentException">
        ''' Wird ausgelöst, wenn ein Platzhalter ungültig ist.
        ''' </exception>
        Private Sub ValidateReplacementPlaceholders(
            replacement As String,
            captureCount As Integer
        )

            If String.IsNullOrEmpty(replacement) Then
                Return
            End If

            Dim matches =
                Regex.Matches(
                    replacement,
                    "\{(\d+)\}")

            For Each placeholder As Match In matches

                Dim index As Integer

                If Not Integer.TryParse(
                    placeholder.Groups(1).Value,
                    index) Then

                    Throw New ArgumentException(
                        $"Ungültiger Ersetzungsplatzhalter: {placeholder.Value}")

                End If

                If index < 1 OrElse index > captureCount Then

                    Throw New ArgumentException(
                        $"Der Platzhalter {placeholder.Value} ist ungültig. " &
                        $"Das Suchmuster enthält nur {captureCount} Capture-Gruppen.")

                End If

            Next

        End Sub

        ''' <summary>
        ''' Prüft, ob das GEDCOM-Dokument seit dem
        ''' Kontrolllauf unverändert geblieben ist.
        ''' </summary>
        Public Function IsPreviewCurrent(
            document As GedcomDocument,
            preview As NodeRulePreviewResult
        ) As Boolean

            If document Is Nothing OrElse
               preview Is Nothing Then

                Return False

            End If

            If String.IsNullOrWhiteSpace(
                preview.DocumentFingerprint) Then

                Return False

            End If

            Dim currentFingerprint =
                GedcomDocumentFingerprint.Calculate(document)

            Return String.Equals(
                currentFingerprint,
                preview.DocumentFingerprint,
                StringComparison.Ordinal)

        End Function

        ''' <summary>
        ''' Berechnet einen SHA-256-Fingerabdruck
        ''' der vollständigen Regelkonfiguration.
        ''' </summary>
        Public Function CalculateRuleFingerprint(
            definition As NodeRuleDefinition
        ) As String

            If definition Is Nothing Then
                Throw New ArgumentNullException(NameOf(definition))
            End If

            Dim builder As New System.Text.StringBuilder()

            AppendFingerprintValue(
                builder,
                definition.TargetTag)

            AppendFingerprintValue(
                builder,
                definition.MatchType.ToString())

            AppendFingerprintValue(
                builder,
                definition.SearchPattern)

            AppendFingerprintValue(
                builder,
                definition.IgnoreCase.ToString())

            AppendFingerprintValue(
                builder,
                definition.ActionType.ToString())

            AppendFingerprintValue(
                builder,
                definition.ReplacementValue)

            AppendFingerprintValue(
                builder,
                definition.IsEnabled.ToString())

            Dim bytes =
                System.Text.Encoding.UTF8.GetBytes(
                    builder.ToString())

            Return Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(bytes))

        End Function

        Private Sub AppendFingerprintValue(
            builder As System.Text.StringBuilder,
            value As String
        )

            If value Is Nothing Then

                builder.AppendLine("-1:")

            Else

                builder.Append(value.Length)
                builder.Append(":")
                builder.AppendLine(value)

            End If

        End Sub
    End Class

End Namespace

