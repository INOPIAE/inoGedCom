Imports System
Imports System.Collections.Generic
Imports System.Linq

Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Services

Namespace Rules

    ''' <summary>
    ''' Führt zuvor geprüfte und ausdrücklich bestätigte
    ''' GEDCOM-Knotentransformationen aus.
    ''' </summary>
    ''' <remarks>
    ''' Unterstützte Aktionen:
    '''
    ''' Clear:
    ''' Leert ausschließlich den Knotenwert.
    ''' Vorhandene Unterknoten bleiben erhalten.
    '''
    ''' Delete:
    ''' Entfernt den Knoten einschließlich seiner
    ''' vollständigen Unterstruktur.
    '''
    ''' Replace:
    ''' Ersetzt ausschließlich den Knotenwert.
    ''' Vorhandene Unterknoten bleiben erhalten.
    '''
    ''' Die Regel darf niemals ohne gültigen Kontrolllauf
    ''' und ausdrückliche Bestätigung ausgeführt werden.
    '''
    ''' Die Ausführung erfolgt ausschließlich über
    ''' ExecuteConfirmed().
    ''' </remarks>
    Public Class GedcomNodeTransformationRule

        Private ReadOnly _previewService As New NodeRulePreviewService()

        ''' <summary>
        ''' Optionaler Test-Hook.
        ''' Wird nach jeder erfolgreich ausgeführten
        ''' Knotenänderung aufgerufen.
        '''
        ''' Standardmäßig Nothing.
        ''' </summary>
        Friend Property AfterChangeForTesting As Action(Of Integer)

        ''' <summary>
        ''' Führt die zuvor geprüften und bestätigten
        ''' GEDCOM-Knotenänderungen aus.
        ''' </summary>
        ''' <param name="document">
        ''' Das zu verarbeitende GEDCOM-Dokument.
        ''' </param>
        ''' <param name="definition">
        ''' Die unveränderte Regelkonfiguration.
        ''' </param>
        ''' <param name="preview">
        ''' Das Ergebnis des vorherigen Kontrolllaufs.
        ''' </param>
        ''' <returns>
        ''' Ein RuleResult mit der Anzahl der Änderungen
        ''' und den zugehörigen Protokollmeldungen.
        ''' </returns>
        Public Function ExecuteConfirmed(
            document As GedcomDocument,
            definition As NodeRuleDefinition,
            preview As NodeRulePreviewResult
        ) As RuleResult

            ' =========================================
            ' 1. Parameter prüfen
            ' =========================================

            If document Is Nothing Then
                Throw New ArgumentNullException(NameOf(document))
            End If

            If definition Is Nothing Then
                Throw New ArgumentNullException(NameOf(definition))
            End If

            If preview Is Nothing Then
                Throw New ArgumentNullException(NameOf(preview))
            End If

            ' =========================================
            ' 2. Bestätigung prüfen
            ' =========================================

            If Not preview.IsConfirmed Then

                Throw New InvalidOperationException(
                    "Die Ausführung wurde nicht bestätigt. " &
                    "Bitte prüfen und bestätigen Sie die Änderungen.")

            End If

            ' =========================================
            ' 3. Dokument-Fingerabdruck prüfen
            ' =========================================

            If Not _previewService.IsPreviewCurrent(
                document,
                preview) Then

                Throw New InvalidOperationException(
                    "Das GEDCOM-Dokument wurde seit dem " &
                    "Kontrolllauf verändert. " &
                    "Bitte führen Sie einen neuen Kontrolllauf durch.")

            End If

            ' =========================================
            ' 4. Regelkonfiguration prüfen
            ' =========================================

            Dim currentRuleFingerprint =
                _previewService.CalculateRuleFingerprint(definition)

            If Not String.Equals(
                currentRuleFingerprint,
                preview.RuleFingerprint,
                StringComparison.Ordinal) Then

                Throw New InvalidOperationException(
                    "Die Regelkonfiguration wurde seit dem " &
                    "Kontrolllauf verändert. " &
                    "Bitte führen Sie einen neuen Kontrolllauf durch.")

            End If

            ' =========================================
            ' 5. Aktivierte Regel prüfen
            ' =========================================

            If Not definition.IsEnabled Then

                Throw New InvalidOperationException(
                    "Die Regel ist deaktiviert.")

            End If

            ' =========================================
            ' 5a. Unterstützte Aktion prüfen
            ' =========================================

            If Not [Enum].IsDefined(
                GetType(NodeActionType),
                definition.ActionType) Then

                Throw New InvalidOperationException(
                    "Die konfigurierte Knotenaktion ist ungültig.")

            End If

            ' =========================================
            ' 5b. Vorschau auf Manipulation prüfen
            ' =========================================

            ValidatePreviewItems(
                document,
                definition,
                preview)

            ' =========================================
            ' 6. Ausgewählte Treffer bestimmen
            ' =========================================

            Dim selectedItems =
                preview.Items.
                    Where(Function(x) x.IsSelected).
                    ToList()

            Dim result As New RuleResult()

            If selectedItems.Count = 0 Then

                ' Auch eine Ausführung ohne ausgewählte
                ' Treffer verbraucht die Bestätigung.

                preview.IsConfirmed = False

                Return result

            End If

            ' =========================================
            ' 7. Alle Treffer vorab validieren
            ' =========================================

            Dim walker As New GedcomWalker()

            Dim existingNodes =
                walker.Walk(document).
                    ToList()

            Dim existingNodeSet As New HashSet(Of GedcomNode)(
                existingNodes)

            Dim selectedNodeSet As New HashSet(Of GedcomNode)()

            For Each item In selectedItems

                If item Is Nothing Then

                    Throw New InvalidOperationException(
                        "Die Vorschau enthält einen ungültigen Treffer.")

                End If

                Dim node =
                    item.TargetNode

                If node Is Nothing Then

                    Throw New InvalidOperationException(
                        "Ein Vorschautreffer besitzt keine Knotenreferenz.")

                End If

                If Not existingNodeSet.Contains(node) Then

                    Throw New InvalidOperationException(
                        "Ein Knoten aus dem Kontrolllauf existiert " &
                        "nicht mehr im GEDCOM-Dokument.")

                End If

                If Not selectedNodeSet.Add(node) Then

                    Throw New InvalidOperationException(
                        "Ein GEDCOM-Knoten wurde mehrfach ausgewählt.")

                End If

                If Not String.Equals(
                    If(node.Tag, String.Empty),
                    item.Tag,
                    StringComparison.OrdinalIgnoreCase) Then

                    Throw New InvalidOperationException(
                        "Der GEDCOM-Tag eines Treffers hat sich verändert.")

                End If

                If Not String.Equals(
                    If(node.Value, String.Empty),
                    item.OriginalValue,
                    StringComparison.Ordinal) Then

                    Throw New InvalidOperationException(
                        "Der ursprüngliche Knotenwert stimmt " &
                        "nicht mehr mit dem Kontrolllauf überein.")

                End If

                If item.ActionType <> definition.ActionType Then

                    Throw New InvalidOperationException(
                        "Die geplante Aktion stimmt nicht mehr " &
                        "mit der Regelkonfiguration überein.")

                End If

                If definition.ActionType = NodeActionType.Delete Then

                    If node.Parent Is Nothing Then

                        Throw New InvalidOperationException(
                            "Ein GEDCOM-Wurzelknoten darf nicht " &
                            "durch diese Regel gelöscht werden.")

                    End If

                    If Not node.Parent.Children.Contains(node) Then

                        Throw New InvalidOperationException(
                            "Der zu löschende Knoten ist nicht mehr " &
                            "im übergeordneten Knoten vorhanden.")

                    End If

                End If

            Next

            ' =========================================
            ' 8. Verschachtelte Löschungen verhindern
            ' =========================================

            If definition.ActionType = NodeActionType.Delete Then

                For Each item In selectedItems

                    Dim current =
                        item.TargetNode.Parent

                    While current IsNot Nothing

                        If selectedNodeSet.Contains(current) Then

                            Throw New InvalidOperationException(
                                "Ein ausgewählter Knoten liegt innerhalb " &
                                "eines anderen ausgewählten Löschknotens.")

                        End If

                        current = current.Parent

                    End While

                Next

            End If

            ' =========================================
            ' 9. Änderungen transaktional ausführen
            ' =========================================

            Using transaction As New GedcomNodeTransaction()

                For Each item In selectedItems

                    Dim node =
                        item.TargetNode

                    Dim record =
                        node.GetRootRecord()

                    Dim recordId As String = ""

                    If record IsNot Nothing Then

                        recordId =
                            If(record.XRefId, String.Empty)

                    End If

                    Select Case definition.ActionType

            ' ---------------------------------
            ' CLEAR
            ' ---------------------------------

                        Case NodeActionType.Clear

                            If String.IsNullOrEmpty(node.Value) Then
                                Continue For
                            End If

                            Dim originalValue =
                                node.Value

                            ' Wertänderung im Undo-Journal registrieren.
                            transaction.SetValue(
                                node,
                                String.Empty)

                            result.Changes += 1

                            result.Messages.Add(
                                New RuleMessage With {
                                    .RecordId = recordId,
                                    .Message =
                                        $"{node.Tag}: Wert '{originalValue}' geleert"
                                })

            ' ---------------------------------
            ' DELETE
            ' ---------------------------------

                        Case NodeActionType.Delete

                            Dim originalValue =
                                If(node.Value, String.Empty)

                            Dim deletedNodeCount =
                                CountNodes(node)

                            ' Knoten einschließlich Unterstruktur
                            ' transaktional entfernen.
                            '
                            ' Die ursprüngliche Position wird
                            ' für einen möglichen Rollback gespeichert.
                            transaction.RemoveNode(node)

                            result.Changes += 1

                            result.Messages.Add(
                                New RuleMessage With {
                                    .RecordId = recordId,
                                    .Message =
                                        $"{node.Tag} '{originalValue}' einschließlich " &
                                        $"{deletedNodeCount - 1} Unterknoten gelöscht"
                                })

            ' ---------------------------------
            ' REPLACE
            ' ---------------------------------

                        Case NodeActionType.Replace

                            Dim originalValue =
                                If(node.Value, String.Empty)

                            Dim newValue =
                                If(item.NewValue, String.Empty)

                            If String.Equals(
                                originalValue,
                                newValue,
                                StringComparison.Ordinal) Then

                                Continue For

                            End If

                            ' Ersetzung im Undo-Journal registrieren.
                            transaction.SetValue(
                                node,
                                newValue)

                            result.Changes += 1

                            result.Messages.Add(
                                New RuleMessage With {
                                    .RecordId = recordId,
                                    .Message =
                                        $"{node.Tag}: '{originalValue}' → '{newValue}'"
                                })

                        Case Else

                            Throw New InvalidOperationException(
                                "Unbekannte Knotenaktion.")

                    End Select

                    ' -----------------------------------------
                    ' Test-Hook:
                    ' Nach erfolgreicher Änderung aufrufen.
                    ' -----------------------------------------

                    AfterChangeForTesting?.Invoke(
                        result.Changes)
                Next

                ' =========================================
                ' 10. Transaktion bestätigen
                ' =========================================

                ' Commit erfolgt ausschließlich dann,
                ' wenn alle Änderungen erfolgreich waren.
                transaction.Commit()

            End Using

            ' =========================================
            ' 11. Vorschau entwerten
            ' =========================================

            preview.IsConfirmed = False

            Return result
        End Function

        ''' <summary>
        ''' Prüft, ob die Trefferliste seit dem Kontrolllauf
        ''' verändert oder manipuliert wurde.
        ''' </summary>
        ''' <remarks>
        ''' Ein neuer lesender Kontrolllauf wird erstellt
        ''' und mit der gespeicherten Vorschau verglichen.
        '''
        ''' Die Auswahl IsSelected darf sich ändern.
        ''' Alle übrigen Trefferinformationen müssen
        ''' unverändert geblieben sein.
        ''' </remarks>
        Private Sub ValidatePreviewItems(
            document As GedcomDocument,
            definition As NodeRuleDefinition,
            preview As NodeRulePreviewResult
        )

            Dim currentPreview =
                _previewService.Analyze(
                    document,
                    definition)

            ' Trefferanzahl vergleichen.

            If preview.Items.Count <> currentPreview.Items.Count Then

                Throw New InvalidOperationException(
                    "Die Trefferliste wurde seit dem " &
                    "Kontrolllauf verändert. " &
                    "Bitte führen Sie einen neuen Kontrolllauf durch.")

            End If

            ' Alle Treffer vergleichen.

            For i As Integer = 0 To preview.Items.Count - 1

                Dim originalItem =
                    preview.Items(i)

                Dim currentItem =
                    currentPreview.Items(i)

                If originalItem Is Nothing OrElse
                   currentItem Is Nothing Then

                    Throw New InvalidOperationException(
                        "Die Vorschau enthält einen ungültigen Treffer.")

                End If

                ' Knotenreferenz prüfen.

                If Not Object.ReferenceEquals(
                    originalItem.TargetNode,
                    currentItem.TargetNode) Then

                    Throw New InvalidOperationException(
                        "Die Knotenreferenz eines Vorschautreffers " &
                        "wurde verändert.")

                End If

                ' Datensatz-ID prüfen.

                If Not String.Equals(
                    originalItem.RecordId,
                    currentItem.RecordId,
                    StringComparison.Ordinal) Then

                    Throw New InvalidOperationException(
                        "Die Datensatz-ID eines Vorschautreffers " &
                        "wurde verändert.")

                End If

                ' GEDCOM-Tag prüfen.

                If Not String.Equals(
                    originalItem.Tag,
                    currentItem.Tag,
                    StringComparison.Ordinal) Then

                    Throw New InvalidOperationException(
                        "Der GEDCOM-Tag eines Vorschautreffers " &
                        "wurde verändert.")

                End If

                ' Originalwert prüfen.

                If Not String.Equals(
                    originalItem.OriginalValue,
                    currentItem.OriginalValue,
                    StringComparison.Ordinal) Then

                    Throw New InvalidOperationException(
                        "Der Originalwert eines Vorschautreffers " &
                        "wurde verändert.")

                End If

                ' Aktion prüfen.

                If originalItem.ActionType <> currentItem.ActionType Then

                    Throw New InvalidOperationException(
                        "Die geplante Aktion eines Vorschautreffers " &
                        "wurde verändert.")

                End If

                ' Ersetzungswert prüfen.

                If Not String.Equals(
                    originalItem.NewValue,
                    currentItem.NewValue,
                    StringComparison.Ordinal) Then

                    Throw New InvalidOperationException(
                        "Der Ersetzungswert eines Vorschautreffers " &
                        "wurde verändert.")

                End If

                ' Unterknotenanzahl prüfen.

                If originalItem.ChildNodeCount <>
                   currentItem.ChildNodeCount Then

                    Throw New InvalidOperationException(
                        "Die Anzahl der Unterknoten eines " &
                        "Vorschautreffers wurde verändert.")

                End If

                ' Vollständige GEDCOM-Unterstruktur prüfen.

                If Not String.Equals(
                    originalItem.GedcomPreview,
                    currentItem.GedcomPreview,
                    StringComparison.Ordinal) Then

                    Throw New InvalidOperationException(
                        "Die GEDCOM-Unterstruktur eines " &
                        "Vorschautreffers wurde verändert.")

                End If

            Next

        End Sub

        ''' <summary>
        ''' Zählt einen Knoten einschließlich seiner
        ''' vollständigen Unterstruktur.
        ''' </summary>
        Private Function CountNodes(
            node As GedcomNode
        ) As Integer

            Dim count As Integer = 1

            For Each child In node.Children

                count += CountNodes(child)

            Next

            Return count

        End Function

    End Class

End Namespace
