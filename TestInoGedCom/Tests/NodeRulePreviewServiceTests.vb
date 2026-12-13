Imports System
Imports System.Linq
Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Services
Imports NUnit.Framework

<TestFixture>
Public Class NodeRulePreviewServiceTests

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
    ''' Erstellt eine Regeldefinition für IDNO.
    ''' </summary>
    Private Function CreateDefinition(
        pattern As String,
        matchType As NodeMatchType,
        Optional actionType As NodeActionType =
            NodeActionType.Delete
    ) As NodeRuleDefinition

        Return New NodeRuleDefinition With {
            .IsEnabled = True,
            .TargetTag = "IDNO",
            .SearchPattern = pattern,
            .MatchType = matchType,
            .ActionType = actionType,
            .IgnoreCase = True,
            .ReplacementValue = ""
        }

    End Function

    ' ============================================================
    ' Test 1: Beginnt mit
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Find_StartsWith()

        Dim document =
            CreateDocument(
                "https://example.org/person/12345")

        Dim definition =
            CreateDefinition(
                "https://example.org/*",
                NodeMatchType.StartsWith)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Assert.That(
            result.Items.Count,
            [Is].EqualTo(1))

        Assert.That(
            result.Items(0).RecordId,
            [Is].EqualTo("@I123@"))

        Assert.That(
            result.Items(0).Tag,
            [Is].EqualTo("IDNO"))

        Assert.That(
            result.Items(0).OriginalValue,
            [Is].EqualTo(
                "https://example.org/person/12345"))

    End Sub

    ' ============================================================
    ' Test 2: Enthält
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Find_Contains()

        Dim document =
            CreateDocument(
                "https://gedbas.example.org/person/123")

        Dim definition =
            CreateDefinition(
                "gedbas",
                NodeMatchType.Contains)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Assert.That(
            result.Items(0).RecordId,
            [Is].EqualTo("@I123@"))

    End Sub

    ' ============================================================
    ' Test 3: Endet mit
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Find_EndsWith()

        Dim document =
            CreateDocument(
                "https://example.org/person/123.html")

        Dim definition =
            CreateDefinition(
                "*.html",
                NodeMatchType.EndsWith)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Assert.That(
            result.Items(0).Tag,
            [Is].EqualTo("IDNO"))

    End Sub

    ' ============================================================
    ' Test 4: Exakter Vergleich
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Find_Equals()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-12345",
                NodeMatchType.Equals)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Assert.That(
            result.Items(0).OriginalValue,
            [Is].EqualTo("ABC-12345"))

    End Sub

    ' ============================================================
    ' Test 5: Kein Treffer
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Not_Find_NonMatching_Value()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "XYZ-*",
                NodeMatchType.StartsWith)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(0))

        Assert.That(
            result.Items,
            [Is].Empty)

        Assert.That(
            result.TotalDeleteNodeCount,
            [Is].EqualTo(0))

    End Sub

    ' ============================================================
    ' Test 6: Platzhalter *
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Support_Asterisk_Wildcard()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

    End Sub

    ' ============================================================
    ' Test 7: Platzhalter ?
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Support_QuestionMark_Wildcard()

        Dim document =
            CreateDocument("ABC-12-98765")

        Dim definition =
            CreateDefinition(
                "ABC-??-*",
                NodeMatchType.Equals)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

    End Sub

    ' ============================================================
    ' Test 8: ? muss genau ein Zeichen sein
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Reject_Too_Many_Characters()

        Dim document =
            CreateDocument("ABC-123-98765")

        Dim definition =
            CreateDefinition(
                "ABC-??-*",
                NodeMatchType.Equals)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(0))

    End Sub

    ' ============================================================
    ' Test 9: Groß-/Kleinschreibung ignorieren
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Ignore_Case()

        Dim document =
            CreateDocument("GEDBAS-12345")

        Dim definition =
            CreateDefinition(
                "gedbas-*",
                NodeMatchType.Equals)

        definition.IgnoreCase = True

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

    End Sub

    ' ============================================================
    ' Test 10: Groß-/Kleinschreibung beachten
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Respect_Case()

        Dim document =
            CreateDocument("GEDBAS-12345")

        Dim definition =
            CreateDefinition(
                "gedbas-*",
                NodeMatchType.Equals)

        definition.IgnoreCase = False

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(0))

    End Sub

    ' ============================================================
    ' Test 11: Verschachtelte Unterknoten
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Include_All_Child_Nodes()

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
                NodeMatchType.Equals)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Dim item = result.Items(0)

        Assert.That(
            item.ChildNodeCount,
            [Is].EqualTo(3))

        Assert.That(
            result.ChildNodeCount,
            [Is].EqualTo(3))

        Assert.That(
            item.GedcomPreview,
            Does.Contain("1 IDNO ABC-123"))

        Assert.That(
            item.GedcomPreview,
            Does.Contain("2 TYPE GEDBAS"))

        Assert.That(
            item.GedcomPreview,
            Does.Contain("2 NOTE Externe Kennung"))

        Assert.That(
            item.GedcomPreview,
            Does.Contain(
                "3 CONT Importiert aus Altdaten"))

    End Sub

    ' ============================================================
    ' Test 12: Löschanzahl berechnen
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Calculate_Delete_Node_Count()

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

        idno.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "TYPE",
                .Value = "GEDBAS"
            })

        idno.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "NOTE",
                .Value = "Test"
            })

        indi.AddChild(idno)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals,
                NodeActionType.Delete)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Assert.That(
            result.ChildNodeCount,
            [Is].EqualTo(2))

        Assert.That(
            result.TotalDeleteNodeCount,
            [Is].EqualTo(3))

    End Sub

    ' ============================================================
    ' Test 13: Vorschau verändert Dokument nicht
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Not_Modify_Document()

        Dim document =
            CreateDocument("ABC-12345")

        Dim indi = document.Records(0)

        Dim idno =
            indi.FindFirstChild("IDNO")

        Dim originalValue =
            idno.Value

        Dim originalChildCount =
            indi.Children.Count

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals,
                NodeActionType.Delete)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Assert.That(
            idno.Value,
            [Is].EqualTo(originalValue))

        Assert.That(
            indi.Children.Count,
            [Is].EqualTo(originalChildCount))

        Assert.That(
            indi.FindFirstChild("IDNO"),
            [Is].SameAs(idno))

    End Sub

    ' ============================================================
    ' Test 14: Deaktivierte Regel
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Ignore_Disabled_Rule()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals)

        definition.IsEnabled = False

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(0))

        Assert.That(
            result.Items,
            [Is].Empty)

    End Sub

    ' ============================================================
    ' Test 15: Leeres Suchmuster
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Reject_Empty_SearchPattern()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "",
                NodeMatchType.Contains)

        Dim service As New NodeRulePreviewService()

        Assert.Throws(Of ArgumentException)(
            Sub()
                service.Analyze(document, definition)
            End Sub)

    End Sub

    ' ============================================================
    ' Test 16: Nothing-Dokument
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Reject_Nothing_Document()

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals)

        Dim service As New NodeRulePreviewService()

        Assert.Throws(Of ArgumentNullException)(
            Sub()
                service.Analyze(Nothing, definition)
            End Sub)

    End Sub

    ' ============================================================
    ' Test 17: Nothing-Regeldefinition
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Reject_Nothing_Definition()

        Dim document =
            CreateDocument("ABC-12345")

        Dim service As New NodeRulePreviewService()

        Assert.Throws(Of ArgumentNullException)(
            Sub()
                service.Analyze(document, Nothing)
            End Sub)

    End Sub

    ' ============================================================
    ' Test 18: Ersetzung mit Platzhalter {1}
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Preview_Replacement_With_Capture()

        Dim document =
            CreateDocument(
                "https://example.org/person/12345")

        Dim definition =
            CreateDefinition(
                "https://example.org/person/*",
                NodeMatchType.Equals,
                NodeActionType.Replace)

        definition.ReplacementValue =
            "https://archive.example.org/person/{1}"

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Assert.That(
            result.Items(0).NewValue,
            [Is].EqualTo(
                "https://archive.example.org/person/12345"))

        Assert.That(
            document.Records(0).
                FindFirstChild("IDNO").
                Value,
            [Is].EqualTo(
                "https://example.org/person/12345"))

    End Sub

    ' ============================================================
    ' Test 19: Mehrere IDNO-Treffer
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Find_Multiple_Idno_Nodes()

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
                NodeMatchType.Equals)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(2))

        Assert.That(
            result.Items.All(
                Function(x)
                    Return x.OriginalValue.StartsWith("ABC-")
                End Function),
            [Is].True)

        Assert.That(
            result.TotalDeleteNodeCount,
            [Is].EqualTo(2))

    End Sub

    ' ============================================================
    ' Test 20: Leeren erhält Unterknoten
    ' ============================================================

    <Test>
    Public Sub Analyze_Should_Preview_Clear_Without_Deleting_Children()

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

        idno.AddChild(typeNode)
        indi.AddChild(idno)

        document.Records.Add(indi)

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals,
                NodeActionType.Clear)

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Assert.That(
            result.Items(0).NewValue,
            [Is].EqualTo(String.Empty))

        Assert.That(
            result.Items(0).ChildNodeCount,
            [Is].EqualTo(1))

        Assert.That(
            result.TotalDeleteNodeCount,
            [Is].EqualTo(0))

        ' Der Kontrolllauf darf weder den Wert
        ' noch die Unterknoten verändern.

        Assert.That(
            idno.Value,
            [Is].EqualTo("ABC-123"))

        Assert.That(
            idno.FindFirstChild("TYPE"),
            [Is].SameAs(typeNode))

    End Sub

    <Test>
    Public Sub Analyze_Should_Reject_Invalid_Replacement_Placeholder()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals,
                NodeActionType.Replace)

        definition.ReplacementValue =
            "XYZ-{3}"

        Dim service As New NodeRulePreviewService()

        Assert.Throws(Of ArgumentException)(
            Sub()
                service.Analyze(document, definition)
            End Sub)

    End Sub

    <Test>
    Public Sub Analyze_Should_Accept_Valid_Replacement_Placeholder()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals,
                NodeActionType.Replace)

        definition.ReplacementValue =
            "XYZ-{1}"

        Dim service As New NodeRulePreviewService()

        Dim result =
            service.Analyze(document, definition)

        Assert.That(
            result.MatchCount,
            [Is].EqualTo(1))

        Assert.That(
            result.Items(0).NewValue,
            [Is].EqualTo("XYZ-12345"))

    End Sub

    <Test>
    Public Sub Preview_Should_Remain_Valid_When_Document_Is_Unchanged()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals,
                NodeActionType.Delete)

        Dim service As New NodeRulePreviewService()

        Dim preview =
            service.Analyze(document, definition)

        Assert.That(
            service.IsPreviewCurrent(document, preview),
            [Is].True)

    End Sub


    <Test>
    Public Sub Preview_Should_Be_Invalid_After_Value_Change()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals,
                NodeActionType.Delete)

        Dim service As New NodeRulePreviewService()

        Dim preview =
            service.Analyze(document, definition)

        Dim idno =
            document.Records(0).
            FindFirstChild("IDNO")

        idno.Value =
            "ABC-99999"

        Assert.That(
            service.IsPreviewCurrent(document, preview),
            [Is].False)

    End Sub

    <Test>
    Public Sub Preview_Should_Be_Invalid_After_Child_Added()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals,
                NodeActionType.Delete)

        Dim service As New NodeRulePreviewService()

        Dim preview =
            service.Analyze(document, definition)

        Dim idno =
            document.Records(0).
            FindFirstChild("IDNO")

        idno.AddChild(
            New GedcomNode With {
                .Level = 2,
                .Tag = "TYPE",
                .Value = "GEDBAS"
            })

        Assert.That(
            service.IsPreviewCurrent(document, preview),
            [Is].False)

    End Sub


    <Test>
    Public Sub Preview_Should_Be_Invalid_After_Node_Removed()

        Dim document =
            CreateDocument("ABC-12345")

        Dim definition =
            CreateDefinition(
                "ABC-*",
                NodeMatchType.Equals,
                NodeActionType.Delete)

        Dim service As New NodeRulePreviewService()

        Dim preview =
            service.Analyze(document, definition)

        Dim indi =
            document.Records(0)

        Dim idno =
            indi.FindFirstChild("IDNO")

        indi.Children.Remove(idno)

        Assert.That(
            service.IsPreviewCurrent(document, preview),
            [Is].False)

    End Sub

End Class
