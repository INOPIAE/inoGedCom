Imports System
Imports System.Collections.Generic
Imports System.Linq

Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services

Imports NUnit.Framework

<TestFixture>
Public Class GedcomNodeTransformationRuleTests

    ' ============================================================
    ' Hilfsmethoden
    ' ============================================================

    ''' <summary>
    ''' Erstellt ein GEDCOM-Dokument mit einer Person
    ''' und einem IDNO-Knoten.
    ''' </summary>
    Private Function CreateDocument(
        idnoValue As String
    ) As GedcomDocument

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = idnoValue
        }

        indi.AddChild(idno)

        document.Records.Add(indi)

        Return document

    End Function

    ''' <summary>
    ''' Erstellt eine aktivierte IDNO-Regeldefinition.
    ''' </summary>
    Private Function CreateDefinition(
        pattern As String,
        actionType As NodeActionType,
        Optional replacement As String = ""
    ) As NodeRuleDefinition

        Return New NodeRuleDefinition With {
            .IsEnabled = True,
            .TargetTag = "IDNO",
            .SearchPattern = pattern,
            .MatchType = NodeMatchType.Equals,
            .ActionType = actionType,
            .IgnoreCase = True,
            .ReplacementValue = replacement
        }

    End Function

    ''' <summary>
    ''' Führt einen Kontrolllauf aus und bestätigt
    ''' dessen Ergebnis für die Tests.
    ''' </summary>
    Private Function CreateConfirmedPreview(
        document As GedcomDocument,
        definition As NodeRuleDefinition
    ) As NodeRulePreviewResult

        Dim service As New NodeRulePreviewService()

        Dim preview =
            service.Analyze(document, definition)

        preview.IsConfirmed = True

        Return preview

    End Function

    ''' <summary>
    ''' Liefert den ersten IDNO-Knoten eines Dokuments.
    ''' </summary>
    Private Function GetIdno(
        document As GedcomDocument
    ) As GedcomNode

        Return document.Records(0).
            FindFirstChild("IDNO")

    End Function

    ' ============================================================
    ' Test 1: Ohne Bestätigung keine Ausführung
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Unconfirmed_Preview()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim previewService As New NodeRulePreviewService()

        Dim preview =
            previewService.Analyze(
                document,
                definition)

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            GetIdno(document),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Test 2: Bestätigtes Löschen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Delete_Confirmed_Idno()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.That(
            GetIdno(document),
            [Is].Null)

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

        Assert.That(
            result.Messages.Count,
            [Is].EqualTo(1))

    End Sub

    ' ============================================================
    ' Test 3: Löschen einschließlich Unterknoten
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Delete_Idno_With_All_Children()

        Dim document =
            CreateDocument("ABC-12345")

        Dim idno =
            GetIdno(document)

        Dim typeNode As New GedcomNode With {
            .Level = 2,
            .Tag = "TYPE",
            .Value = "GEDBAS"
        }

        Dim noteNode As New GedcomNode With {
            .Level = 2,
            .Tag = "NOTE",
            .Value = "Externe Kennung"
        }

        Dim contNode As New GedcomNode With {
            .Level = 3,
            .Tag = "CONT",
            .Value = "Importiert aus Altdaten"
        }

        noteNode.AddChild(contNode)

        idno.AddChild(typeNode)
        idno.AddChild(noteNode)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(
            preview.Items(0).ChildNodeCount,
            [Is].EqualTo(3))

        Assert.That(
            preview.TotalDeleteNodeCount,
            [Is].EqualTo(4))

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.That(
            GetIdno(document),
            [Is].Null)

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

        Assert.That(
            result.Messages(0).Message,
            Does.Contain("3 Unterknoten"))

    End Sub

    ' ============================================================
    ' Test 4: Leeren erhält Unterknoten
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Clear_Value_And_Keep_Children()

        Dim document =
            CreateDocument("ABC-12345")

        Dim idno =
            GetIdno(document)

        Dim typeNode As New GedcomNode With {
            .Level = 2,
            .Tag = "TYPE",
            .Value = "GEDBAS"
        }

        idno.AddChild(typeNode)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Clear)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.That(
            idno.Value,
            [Is].EqualTo(String.Empty))

        Assert.That(
            idno.FindFirstChild("TYPE"),
            [Is].SameAs(typeNode))

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    ' ============================================================
    ' Test 5: Ersetzen erhält Unterknoten
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Replace_Value_And_Keep_Children()

        Dim document =
            CreateDocument("ABC-12345")

        Dim idno =
            GetIdno(document)

        Dim typeNode As New GedcomNode With {
            .Level = 2,
            .Tag = "TYPE",
            .Value = "GEDBAS"
        }

        idno.AddChild(typeNode)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Replace,
                "XYZ-{1}")

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.That(
            idno.Value,
            [Is].EqualTo("XYZ-12345"))

        Assert.That(
            idno.FindFirstChild("TYPE"),
            [Is].SameAs(typeNode))

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    ' ============================================================
    ' Test 6: Verändertes Dokument ablehnen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Outdated_Preview()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim idno =
            GetIdno(document)

        idno.Value =
            "ABC-99999"

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            idno.Value,
            [Is].EqualTo("ABC-99999"))

        Assert.That(
            GetIdno(document),
            [Is].SameAs(idno))

    End Sub

    ' ============================================================
    ' Test 7: Neuer Unterknoten macht Vorschau ungültig
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Preview_After_Child_Added()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim idno =
            GetIdno(document)

        idno.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "NOTE",
                .Value = "Nachträglich ergänzt"
            })

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            GetIdno(document),
            [Is].SameAs(idno))

        Assert.That(
            idno.FindFirstChild("NOTE"),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Test 8: Veränderte Regelkonfiguration ablehnen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Changed_Rule_Definition()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        definition.SearchPattern =
            "*"

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            GetIdno(document),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Test 9: Veränderte Aktion ablehnen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Changed_Action()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Clear)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        definition.ActionType =
            NodeActionType.Delete

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            GetIdno(document).Value,
            [Is].EqualTo("ABC-12345"))

    End Sub

    ' ============================================================
    ' Test 10: Deaktivierte Regel ablehnen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Disabled_Rule()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        definition.IsEnabled =
            False

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            GetIdno(document),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Test 11: Nicht ausgewählte Treffer bleiben erhalten
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Ignore_Unselected_Items()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno1 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-111"
        }

        Dim idno2 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-222"
        }

        indi.AddChild(idno1)
        indi.AddChild(idno2)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(
            preview.Items.Count,
            [Is].EqualTo(2))

        preview.Items(1).IsSelected =
            False

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.That(
            indi.Children.Contains(idno1),
            [Is].False)

        Assert.That(
            indi.Children.Contains(idno2),
            [Is].True)

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    ' ============================================================
    ' Test 12: Keine ausgewählten Treffer
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Do_Nothing_When_No_Items_Selected()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        preview.Items(0).IsSelected =
            False

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

        Assert.That(
            GetIdno(document),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Test 13: Doppelte Knotenauswahl ablehnen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Duplicate_Target_Nodes()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim duplicateItem As New NodeRulePreviewItem With {
            .RecordId = preview.Items(0).RecordId,
            .Tag = preview.Items(0).Tag,
            .OriginalValue = preview.Items(0).OriginalValue,
            .NewValue = preview.Items(0).NewValue,
            .ActionType = preview.Items(0).ActionType,
            .TargetNode = preview.Items(0).TargetNode,
            .IsSelected = True
        }

        preview.Items.Add(duplicateItem)

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            GetIdno(document),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Test 14: Zweite Ausführung verhindern
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Second_Execution()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Clear)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim rule As New GedcomNodeTransformationRule()

        Dim firstResult =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.That(
            firstResult.Changes,
            [Is].EqualTo(1))

        Assert.That(
            preview.IsConfirmed,
            [Is].False)

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

    End Sub

    ' ============================================================
    ' Test 15: Nothing-Dokument
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Nothing_Document()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of ArgumentNullException)(
            Sub()
                rule.ExecuteConfirmed(
                    Nothing,
                    definition,
                    preview)
            End Sub)

    End Sub

    ' ============================================================
    ' Test 16: Nothing-Regeldefinition
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Nothing_Definition()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of ArgumentNullException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    Nothing,
                    preview)
            End Sub)

    End Sub

    ' ============================================================
    ' Test 17: Nothing-Vorschau
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Nothing_Preview()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of ArgumentNullException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    Nothing)
            End Sub)

    End Sub

    ' ============================================================
    ' Test 18: Falsche Knotenreferenz ablehnen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Node_Not_In_Document()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        preview.Items(0).TargetNode =
            New GedcomNode With {
                .Level = 1,
                .Tag = "IDNO",
                .Value = "ABC-12345"
            }

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            GetIdno(document),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Test 19: Geänderten Originalwert ablehnen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Modified_Preview_OriginalValue()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        preview.Items(0).OriginalValue =
            "ABC-99999"

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            GetIdno(document),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Test 20: Geänderte Vorschauaktion ablehnen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Modified_Preview_Action()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        preview.Items(0).ActionType =
            NodeActionType.Clear

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        Assert.That(
            GetIdno(document),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Test 21: Nicht passender IDNO bleibt erhalten
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Keep_NonMatching_Idno()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim matchingIdno As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-123"
        }

        Dim otherIdno As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "XYZ-456"
        }

        indi.AddChild(matchingIdno)
        indi.AddChild(otherIdno)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.That(
            indi.Children.Contains(matchingIdno),
            [Is].False)

        Assert.That(
            indi.Children.Contains(otherIdno),
            [Is].True)

        Assert.That(
            result.Changes,
            [Is].EqualTo(1))

    End Sub

    ' ============================================================
    ' Test 22: Mehrere IDNO-Knoten löschen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Delete_Multiple_Matching_Idno_Nodes()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        indi.AddChild(
            New GedcomNode With {
                .Level = 1,
                .Tag = "IDNO",
                .Value = "ABC-111"
            })

        indi.AddChild(
            New GedcomNode With {
                .Level = 1,
                .Tag = "IDNO",
                .Value = "ABC-222"
            })

        indi.AddChild(
            New GedcomNode With {
                .Level = 1,
                .Tag = "IDNO",
                .Value = "XYZ-333"
            })

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(
            preview.MatchCount,
            [Is].EqualTo(2))

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Dim remainingIdno =
            indi.FindChildren("IDNO")

        Assert.That(
            remainingIdno.Count,
            [Is].EqualTo(1))

        Assert.That(
            remainingIdno(0).Value,
            [Is].EqualTo("XYZ-333"))

        Assert.That(
            result.Changes,
            [Is].EqualTo(2))

    End Sub

    ' ============================================================
    ' Test 23: Manipulierten Ersetzungswert ablehnen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Modified_Replacement_Value()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Replace,
                "XYZ-{1}")

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(
            preview.Items(0).NewValue,
            [Is].EqualTo("XYZ-12345"))

        ' Manipulation nach dem Kontrolllauf
        preview.Items(0).NewValue =
            "MANIPULIERT"

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
            Sub()
                rule.ExecuteConfirmed(
                    document,
                    definition,
                    preview)
            End Sub)

        ' Originalwert muss unverändert bleiben
        Assert.That(
            GetIdno(document).Value,
            [Is].EqualTo("ABC-12345"))

    End Sub

    ' ============================================================
    ' Test 24:
    ' Nachträglich eingefügten Vorschautreffer ablehnen
    '
    ' Ein IDNO-Knoten, der beim ursprünglichen Kontrolllauf
    ' nicht gefunden wurde, darf nicht nachträglich in die
    ' Trefferliste eingefügt und gelöscht werden.
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Reject_Inserted_Preview_Item()

        ' GEDCOM-Dokument erstellen

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
        .Level = 0,
        .Tag = "INDI",
        .XRefId = "@I123@"
    }

        ' Dieser IDNO-Knoten entspricht dem Suchmuster.

        Dim matchingIdno As New GedcomNode With {
        .Level = 1,
        .Tag = "IDNO",
        .Value = "ABC-123"
    }

        ' Dieser IDNO-Knoten entspricht NICHT dem Suchmuster.

        Dim otherIdno As New GedcomNode With {
        .Level = 1,
        .Tag = "IDNO",
        .Value = "XYZ-456"
    }

        indi.AddChild(matchingIdno)
        indi.AddChild(otherIdno)

        document.Records.Add(indi)

        ' Regeldefinition erstellen.
        ' Nur IDNO-Werte mit ABC-* sollen gelöscht werden.

        Dim definition =
        CreateDefinition(
            "ABC-*",
            NodeActionType.Delete)

        ' Kontrolllauf durchführen und bestätigen.

        Dim preview =
        CreateConfirmedPreview(
            document,
            definition)

        ' Es darf nur ein Treffer vorhanden sein.

        Assert.That(
        preview.MatchCount,
        [Is].EqualTo(1))

        Assert.That(
        preview.Items(0).OriginalValue,
        [Is].EqualTo("ABC-123"))

        Assert.That(
        preview.Items(0).TargetNode,
        [Is].SameAs(matchingIdno))

        ' --------------------------------------------------------
        ' Manipulation:
        '
        ' Der zweite IDNO-Knoten wurde nicht durch den
        ' Kontrolllauf gefunden.
        '
        ' Trotzdem wird er nachträglich als zusätzlicher
        ' Löschkandidat in die Vorschau eingefügt.
        ' --------------------------------------------------------

        Dim manipulatedItem As New NodeRulePreviewItem With {
        .RecordId = "@I123@",
        .Tag = "IDNO",
        .OriginalValue = "XYZ-456",
        .NewValue = String.Empty,
        .ActionType = NodeActionType.Delete,
        .ChildNodeCount = 0,
        .GedcomPreview = "1 IDNO XYZ-456",
        .TargetNode = otherIdno,
        .IsSelected = True
    }

        preview.Items.Add(manipulatedItem)

        ' Die manipulierte Vorschau enthält jetzt zwei Treffer.

        Assert.That(
        preview.Items.Count,
        [Is].EqualTo(2))

        ' --------------------------------------------------------
        ' Ausführung versuchen.
        '
        ' Die Ausführungsregel muss die manipulierte
        ' Trefferliste erkennen und vollständig ablehnen.
        ' --------------------------------------------------------

        Dim rule As New GedcomNodeTransformationRule()

        Assert.Throws(Of InvalidOperationException)(
        Sub()
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)
        End Sub)

        ' --------------------------------------------------------
        ' Sicherstellen, dass KEIN Knoten gelöscht wurde.
        ' --------------------------------------------------------

        Assert.That(
        indi.Children.Contains(matchingIdno),
        [Is].True)

        Assert.That(
        indi.Children.Contains(otherIdno),
        [Is].True)

        ' Beide IDNO-Knoten müssen weiterhin vorhanden sein.

        Dim remainingIdno =
        indi.FindChildren("IDNO")

        Assert.That(
        remainingIdno.Count,
        [Is].EqualTo(2))

        ' Die ursprünglichen Werte müssen unverändert sein.

        Assert.That(
        matchingIdno.Value,
        [Is].EqualTo("ABC-123"))

        Assert.That(
        otherIdno.Value,
        [Is].EqualTo("XYZ-456"))

        ' Auch die Parent-Referenzen müssen erhalten bleiben.

        Assert.That(
        matchingIdno.Parent,
        [Is].SameAs(indi))

        Assert.That(
        otherIdno.Parent,
        [Is].SameAs(indi))

    End Sub

    ' ============================================================
    ' Test 25: Auswahl darf nach Kontrolllauf geändert werden
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Allow_Changing_Selection()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        ' Benutzer wählt den Treffer ab.
        preview.Items(0).IsSelected = False

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.That(
            result.Changes,
            [Is].EqualTo(0))

        Assert.That(
            GetIdno(document),
            [Is].Not.Null)

    End Sub

    ' ============================================================
    ' Integrationstest:
    ' Rollback nach Fehler während ExecuteConfirmed()
    '
    ' Ablauf:
    ' 1. Drei IDNO-Knoten erstellen.
    ' 2. Kontrolllauf durchführen.
    ' 3. Ausführung bestätigen.
    ' 4. Ersten IDNO-Knoten löschen.
    ' 5. Absichtlich eine Ausnahme auslösen.
    ' 6. Automatischen Rollback prüfen.
    '
    ' Erwartung:
    ' - Alle IDNO-Knoten bleiben erhalten.
    ' - Ursprüngliche Reihenfolge bleibt erhalten.
    ' - Alle Parent-Referenzen bleiben korrekt.
    ' - Unterknoten bleiben erhalten.
    ' - Keine teilweise Löschung bleibt bestehen.
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Rollback_After_Forced_Exception()

        ' =========================================
        ' 1. GEDCOM-Dokument vorbereiten
        ' =========================================

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno1 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-111"
        }

        Dim idno2 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-222"
        }

        Dim idno3 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-333"
        }

        ' Unterknoten anlegen.

        Dim typeNode As New GedcomNode With {
            .Level = 2,
            .Tag = "TYPE",
            .Value = "GEDBAS"
        }

        idno1.AddChild(typeNode)

        ' Ursprüngliche Reihenfolge.

        indi.AddChild(idno1)
        indi.AddChild(idno2)
        indi.AddChild(idno3)

        document.Records.Add(indi)

        ' =========================================
        ' 2. Regeldefinition erstellen
        ' =========================================

        Dim definition As New NodeRuleDefinition With {
            .IsEnabled = True,
            .TargetTag = "IDNO",
            .SearchPattern = "ABC-*",
            .MatchType = NodeMatchType.Equals,
            .ActionType = NodeActionType.Delete,
            .IgnoreCase = True
        }

        ' =========================================
        ' 3. Kontrolllauf durchführen
        ' =========================================

        Dim previewService As New NodeRulePreviewService()

        Dim preview =
            previewService.Analyze(
                document,
                definition)

        Assert.That(
            preview.MatchCount,
            [Is].EqualTo(3))

        Assert.That(
            preview.TotalDeleteNodeCount,
            [Is].EqualTo(4))

        ' =========================================
        ' 4. Ausführung bestätigen
        ' =========================================

        preview.IsConfirmed = True

        ' =========================================
        ' 5. Fehler nach erster Änderung erzwingen
        ' =========================================

        Dim rule As New GedcomNodeTransformationRule()

        Dim changeCountBeforeFailure As Integer = 0

        rule.AfterChangeForTesting =
            Sub(changeCount)

                changeCountBeforeFailure = changeCount

                If changeCount = 1 Then

                    Throw New InvalidOperationException(
                        "Simulierter Fehler nach erster Löschung.")

                End If

            End Sub

        ' =========================================
        ' 6. Ausführung starten
        ' =========================================

        Dim exception =
            Assert.Throws(Of InvalidOperationException)(
                Sub()
                    rule.ExecuteConfirmed(
                        document,
                        definition,
                        preview)
                End Sub)

        ' =========================================
        ' 7. Ausnahme überprüfen
        ' =========================================

        Assert.That(
            exception.Message,
            Does.Contain(
                "Simulierter Fehler"))

        Assert.That(
            changeCountBeforeFailure,
            [Is].EqualTo(1))

        ' =========================================
        ' 8. Rollback überprüfen
        ' =========================================

        ' Alle drei IDNO-Knoten müssen
        ' wieder vorhanden sein.

        Assert.That(
            indi.Children.Count,
            [Is].EqualTo(3))

        Assert.That(
            indi.Children.Contains(idno1),
            [Is].True)

        Assert.That(
            indi.Children.Contains(idno2),
            [Is].True)

        Assert.That(
            indi.Children.Contains(idno3),
            [Is].True)

        ' =========================================
        ' 9. Ursprüngliche Reihenfolge prüfen
        ' =========================================

        Assert.That(
            indi.Children(0),
            [Is].SameAs(idno1))

        Assert.That(
            indi.Children(1),
            [Is].SameAs(idno2))

        Assert.That(
            indi.Children(2),
            [Is].SameAs(idno3))

        ' =========================================
        ' 10. Ursprüngliche Werte prüfen
        ' =========================================

        Assert.That(
            idno1.Value,
            [Is].EqualTo("ABC-111"))

        Assert.That(
            idno2.Value,
            [Is].EqualTo("ABC-222"))

        Assert.That(
            idno3.Value,
            [Is].EqualTo("ABC-333"))

        ' =========================================
        ' 11. Parent-Referenzen prüfen
        ' =========================================

        Assert.That(
            idno1.Parent,
            [Is].SameAs(indi))

        Assert.That(
            idno2.Parent,
            [Is].SameAs(indi))

        Assert.That(
            idno3.Parent,
            [Is].SameAs(indi))

        ' =========================================
        ' 12. Unterknoten prüfen
        ' =========================================

        Assert.That(
            idno1.Children.Count,
            [Is].EqualTo(1))

        Assert.That(
            idno1.FindFirstChild("TYPE"),
            [Is].SameAs(typeNode))

        Assert.That(
            typeNode.Parent,
            [Is].SameAs(idno1))

        ' =========================================
        ' 13. Dokument-Fingerabdruck prüfen
        ' =========================================

        Assert.That(
            previewService.IsPreviewCurrent(
                document,
                preview),
            [Is].True)

    End Sub

    ' ============================================================
    ' Clear: Mehrere IDNO-Werte erfolgreich leeren
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Clear_Multiple_Idno_Values()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno1 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-111"
        }

        Dim idno2 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-222"
        }

        Dim idno3 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "XYZ-333"
        }

        indi.AddChild(idno1)
        indi.AddChild(idno2)
        indi.AddChild(idno3)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Clear)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(preview.MatchCount, [Is].EqualTo(2))

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.Multiple(
            Sub()
                Assert.That(idno1.Value, [Is].EqualTo(""))
                Assert.That(idno2.Value, [Is].EqualTo(""))
                Assert.That(idno3.Value, [Is].EqualTo("XYZ-333"))

                Assert.That(indi.Children.Count, [Is].EqualTo(3))
                Assert.That(result.Changes, [Is].EqualTo(2))
                Assert.That(result.Messages.Count, [Is].EqualTo(2))
                Assert.That(preview.IsConfirmed, [Is].False)
            End Sub)

    End Sub

    ' ============================================================
    ' Clear: Nicht ausgewählte Treffer bleiben unverändert
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Clear_Only_Selected_Items()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno1 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-111"
        }

        Dim idno2 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-222"
        }

        indi.AddChild(idno1)
        indi.AddChild(idno2)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Clear)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(preview.MatchCount, [Is].EqualTo(2))

        ' Zweiten Treffer abwählen.
        preview.Items(1).IsSelected = False

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.Multiple(
            Sub()
                Assert.That(idno1.Value, [Is].EqualTo(""))
                Assert.That(idno2.Value, [Is].EqualTo("ABC-222"))

                Assert.That(result.Changes, [Is].EqualTo(1))
                Assert.That(preview.IsConfirmed, [Is].False)
            End Sub)

    End Sub

    ' ============================================================
    ' Replace: Mehrere Werte mit {1} ersetzen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Replace_Multiple_Idno_Values()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno1 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-111"
        }

        Dim idno2 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-222"
        }

        Dim idno3 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "XYZ-333"
        }

        indi.AddChild(idno1)
        indi.AddChild(idno2)
        indi.AddChild(idno3)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Replace,
                "NEW-{1}")

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(preview.MatchCount, [Is].EqualTo(2))

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.Multiple(
            Sub()
                Assert.That(idno1.Value, [Is].EqualTo("NEW-111"))
                Assert.That(idno2.Value, [Is].EqualTo("NEW-222"))
                Assert.That(idno3.Value, [Is].EqualTo("XYZ-333"))

                Assert.That(indi.Children.Count, [Is].EqualTo(3))
                Assert.That(result.Changes, [Is].EqualTo(2))
                Assert.That(result.Messages.Count, [Is].EqualTo(2))
                Assert.That(preview.IsConfirmed, [Is].False)
            End Sub)

    End Sub

    ' ============================================================
    ' Replace: Unterknoten bleiben vollständig erhalten
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Replace_And_Preserve_Child_Hierarchy()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-123"
        }

        Dim typeNode As New GedcomNode With {
            .Level = 2,
            .Tag = "TYPE",
            .Value = "GEDBAS"
        }

        Dim noteNode As New GedcomNode With {
            .Level = 2,
            .Tag = "NOTE",
            .Value = "Externe Kennung"
        }

        Dim contNode As New GedcomNode With {
            .Level = 3,
            .Tag = "CONT",
            .Value = "Importiert aus Altdaten"
        }

        noteNode.AddChild(contNode)

        idno.AddChild(typeNode)
        idno.AddChild(noteNode)

        indi.AddChild(idno)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Replace,
                "NEW-{1}")

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(
            preview.Items(0).ChildNodeCount,
            [Is].EqualTo(3))

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.Multiple(
            Sub()
                Assert.That(idno.Value, [Is].EqualTo("NEW-123"))

                Assert.That(idno.Children.Count, [Is].EqualTo(2))

                Assert.That(
                    idno.FindFirstChild("TYPE"),
                    [Is].SameAs(typeNode))

                Assert.That(
                    idno.FindFirstChild("NOTE"),
                    [Is].SameAs(noteNode))

                Assert.That(
                    noteNode.FindFirstChild("CONT"),
                    [Is].SameAs(contNode))

                Assert.That(typeNode.Parent, [Is].SameAs(idno))
                Assert.That(noteNode.Parent, [Is].SameAs(idno))
                Assert.That(contNode.Parent, [Is].SameAs(noteNode))

                Assert.That(result.Changes, [Is].EqualTo(1))
                Assert.That(preview.IsConfirmed, [Is].False)
            End Sub)

    End Sub

    ' ============================================================
    ' DELETE: Mehrere passende IDNO-Knoten löschen
    '
    ' Erwartung:
    ' - ABC-111 und ABC-222 werden gelöscht.
    ' - XYZ-333 bleibt erhalten.
    ' - Änderungen werden committed.
    ' - Vorschau wird entwertet.
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Delete_Multiple_Idno_Nodes()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno1 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-111"
        }

        Dim idno2 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-222"
        }

        Dim idno3 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "XYZ-333"
        }

        indi.AddChild(idno1)
        indi.AddChild(idno2)
        indi.AddChild(idno3)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(
            preview.MatchCount,
            [Is].EqualTo(2))

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.Multiple(
            Sub()

                Assert.That(
                    indi.Children.Contains(idno1),
                    [Is].False)

                Assert.That(
                    indi.Children.Contains(idno2),
                    [Is].False)

                Assert.That(
                    indi.Children.Contains(idno3),
                    [Is].True)

                Assert.That(
                    indi.Children.Count,
                    [Is].EqualTo(1))

                Assert.That(
                    indi.Children(0),
                    [Is].SameAs(idno3))

                Assert.That(
                    result.Changes,
                    [Is].EqualTo(2))

                Assert.That(
                    result.Messages.Count,
                    [Is].EqualTo(2))

                Assert.That(
                    preview.IsConfirmed,
                    [Is].False)

            End Sub)

    End Sub

    ' ============================================================
    ' DELETE: Nur ausgewählte Treffer löschen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Delete_Only_Selected_Items()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno1 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-111"
        }

        Dim idno2 As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-222"
        }

        indi.AddChild(idno1)
        indi.AddChild(idno2)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(
            preview.MatchCount,
            [Is].EqualTo(2))

        ' Zweiten Treffer abwählen.
        preview.Items(1).IsSelected = False

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.Multiple(
            Sub()

                Assert.That(
                    indi.Children.Contains(idno1),
                    [Is].False)

                Assert.That(
                    indi.Children.Contains(idno2),
                    [Is].True)

                Assert.That(
                    idno2.Value,
                    [Is].EqualTo("ABC-222"))

                Assert.That(
                    result.Changes,
                    [Is].EqualTo(1))

                Assert.That(
                    preview.IsConfirmed,
                    [Is].False)

            End Sub)

    End Sub

    ' ============================================================
    ' DELETE: Vollständigen Teilbaum entfernen
    ' ============================================================

    <Test>
    Public Sub Execute_Should_Delete_Complete_Subtree()

        Dim document As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Level = 0,
            .Tag = "INDI",
            .XRefId = "@I123@"
        }

        Dim idno As New GedcomNode With {
            .Level = 1,
            .Tag = "IDNO",
            .Value = "ABC-123"
        }

        Dim typeNode As New GedcomNode With {
            .Level = 2,
            .Tag = "TYPE",
            .Value = "GEDBAS"
        }

        Dim noteNode As New GedcomNode With {
            .Level = 2,
            .Tag = "NOTE",
            .Value = "Externe Kennung"
        }

        Dim contNode As New GedcomNode With {
            .Level = 3,
            .Tag = "CONT",
            .Value = "Importiert aus Altdaten"
        }

        noteNode.AddChild(contNode)

        idno.AddChild(typeNode)
        idno.AddChild(noteNode)

        indi.AddChild(idno)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeActionType.Delete)

        Dim preview =
            CreateConfirmedPreview(
                document,
                definition)

        Assert.That(
            preview.Items(0).ChildNodeCount,
            [Is].EqualTo(3))

        Assert.That(
            preview.TotalDeleteNodeCount,
            [Is].EqualTo(4))

        Dim rule As New GedcomNodeTransformationRule()

        Dim result =
            rule.ExecuteConfirmed(
                document,
                definition,
                preview)

        Assert.Multiple(
            Sub()

                Assert.That(
                    indi.FindFirstChild("IDNO"),
                    [Is].Null)

                Assert.That(
                    indi.Children.Contains(idno),
                    [Is].False)

                Assert.That(
                    idno.Parent,
                    [Is].Null)

                Assert.That(
                    result.Changes,
                    [Is].EqualTo(1))

                Assert.That(
                    result.Messages(0).Message,
                    Does.Contain("3 Unterknoten"))

            End Sub)

    End Sub

End Class
