Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports NUnit.Framework

Namespace Tests

    Public Class GedcomNodeTransactionTests

        <SetUp>
        Public Sub Setup()
        End Sub

        ' ============================================================
        ' Test: Rollback nach erzwungenem Fehler
        '
        ' Ablauf:
        ' 1. Ersten IDNO-Wert ändern
        ' 2. Zweiten IDNO-Knoten löschen
        ' 3. Absichtlich eine Ausnahme auslösen
        ' 4. Automatischen Rollback prüfen
        '
        ' Erwartung:
        ' - Ursprünglicher Wert wiederhergestellt
        ' - Gelöschter Knoten wieder vorhanden
        ' - Ursprüngliche Reihenfolge erhalten
        ' - Parent-Referenzen korrekt
        ' - Unterknoten vollständig erhalten
        ' ============================================================

        <Test>
        Public Sub Should_Rollback_All_Changes_After_Forced_Exception()

            ' ---------------------------------------------
            ' GEDCOM-Knoten vorbereiten
            ' ---------------------------------------------

            Dim parent As New GedcomNode With {
        .Level = 0,
        .Tag = "INDI"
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

            Dim typeNode As New GedcomNode With {
        .Level = 2,
        .Tag = "TYPE",
        .Value = "GEDBAS"
    }

            Dim idno3 As New GedcomNode With {
        .Level = 1,
        .Tag = "IDNO",
        .Value = "ABC-333"
    }

            ' Unterknoten zu IDNO 2 hinzufügen.
            idno2.AddChild(typeNode)

            ' Ursprüngliche Reihenfolge:
            ' IDNO 1
            ' IDNO 2
            ' IDNO 3

            parent.AddChild(idno1)
            parent.AddChild(idno2)
            parent.AddChild(idno3)

            ' ---------------------------------------------
            ' Transaktion mit absichtlichem Fehler
            ' ---------------------------------------------

            Dim exception =
        Assert.Throws(Of InvalidOperationException)(
            Sub()

                Using transaction As New GedcomNodeTransaction()

                    ' Erste Änderung:
                    ' Wert von IDNO 1 ersetzen.

                    transaction.SetValue(
                        idno1,
                        "XYZ-999")

                    ' Zweite Änderung:
                    ' IDNO 2 einschließlich Unterknoten entfernen.

                    transaction.RemoveNode(idno2)

                    ' Prüfen, ob beide Änderungen
                    ' tatsächlich ausgeführt wurden.

                    Assert.That(
                        idno1.Value,
                        [Is].EqualTo("XYZ-999"))

                    Assert.That(
                        parent.Children.Contains(idno2),
                        [Is].False)

                    ' Dritte Operation:
                    ' Absichtlich einen Fehler auslösen.

                    Throw New InvalidOperationException(
                        "Simulierter Fehler während der Transformation.")

                    ' Commit wird nicht erreicht.
                    ' Beim Verlassen des Using-Blocks
                    ' wird automatisch Rollback ausgeführt.

                    transaction.Commit()

                End Using

            End Sub)

            ' ---------------------------------------------
            ' Ausnahme überprüfen
            ' ---------------------------------------------

            Assert.That(
        exception.Message,
        [Is].EqualTo(
            "Simulierter Fehler während der Transformation."))

            ' ---------------------------------------------
            ' Ursprüngliche Werte überprüfen
            ' ---------------------------------------------

            Assert.That(
        idno1.Value,
        [Is].EqualTo("ABC-111"))

            Assert.That(
        idno2.Value,
        [Is].EqualTo("ABC-222"))

            Assert.That(
        idno3.Value,
        [Is].EqualTo("ABC-333"))

            ' ---------------------------------------------
            ' Alle Knoten müssen wieder vorhanden sein
            ' ---------------------------------------------

            Assert.That(
        parent.Children.Count,
        [Is].EqualTo(3))

            Assert.That(
        parent.Children.Contains(idno1),
        [Is].True)

            Assert.That(
        parent.Children.Contains(idno2),
        [Is].True)

            Assert.That(
        parent.Children.Contains(idno3),
        [Is].True)

            ' ---------------------------------------------
            ' Ursprüngliche Reihenfolge prüfen
            ' ---------------------------------------------

            Assert.That(
        parent.Children(0),
        [Is].SameAs(idno1))

            Assert.That(
        parent.Children(1),
        [Is].SameAs(idno2))

            Assert.That(
        parent.Children(2),
        [Is].SameAs(idno3))

            ' ---------------------------------------------
            ' Parent-Referenzen prüfen
            ' ---------------------------------------------

            Assert.That(
        idno1.Parent,
        [Is].SameAs(parent))

            Assert.That(
        idno2.Parent,
        [Is].SameAs(parent))

            Assert.That(
        idno3.Parent,
        [Is].SameAs(parent))

            ' ---------------------------------------------
            ' Unterknoten prüfen
            ' ---------------------------------------------

            Assert.That(
        idno2.Children.Count,
        [Is].EqualTo(1))

            Assert.That(
        idno2.FindFirstChild("TYPE"),
        [Is].SameAs(typeNode))

            Assert.That(
        typeNode.Parent,
        [Is].SameAs(idno2))

        End Sub

        ' ============================================================
        ' Test: Commit übernimmt alle Änderungen dauerhaft
        '
        ' Ablauf:
        ' 1. Ersten IDNO-Wert ändern
        ' 2. Zweiten IDNO-Knoten mit Unterknoten löschen
        ' 3. Commit ausführen
        ' 4. Using-Block verlassen
        '
        ' Erwartung:
        ' - Geänderter Wert bleibt erhalten
        ' - Gelöschter Knoten bleibt entfernt
        ' - Andere Knoten bleiben unverändert
        ' - Kein automatischer Rollback
        ' ============================================================

        <Test>
        Public Sub Should_Keep_All_Changes_After_Commit()

            ' ---------------------------------------------
            ' GEDCOM-Knoten vorbereiten
            ' ---------------------------------------------

            Dim parent As New GedcomNode With {
                .Level = 0,
                .Tag = "INDI"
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

            Dim typeNode As New GedcomNode With {
                .Level = 2,
                .Tag = "TYPE",
                .Value = "GEDBAS"
            }

            Dim idno3 As New GedcomNode With {
                .Level = 1,
                .Tag = "IDNO",
                .Value = "ABC-333"
            }

            idno2.AddChild(typeNode)

            parent.AddChild(idno1)
            parent.AddChild(idno2)
            parent.AddChild(idno3)

            ' ---------------------------------------------
            ' Transaktion ausführen
            ' ---------------------------------------------

            Dim transaction As New GedcomNodeTransaction()

            Using transaction

                ' Erste Änderung:
                ' Wert ersetzen.

                transaction.SetValue(
                    idno1,
                    "XYZ-999")

                ' Zweite Änderung:
                ' IDNO 2 einschließlich Unterknoten entfernen.

                transaction.RemoveNode(idno2)

                ' Änderungen vor Commit überprüfen.

                Assert.That(
                    idno1.Value,
                    [Is].EqualTo("XYZ-999"))

                Assert.That(
                    parent.Children.Contains(idno2),
                    [Is].False)

                Assert.That(
                    transaction.PendingUndoCount,
                    [Is].EqualTo(2))

                ' -----------------------------------------
                ' Änderungen endgültig übernehmen
                ' -----------------------------------------

                transaction.Commit()

                Assert.That(
                    transaction.IsCommitted,
                    [Is].True)

                Assert.That(
                    transaction.IsRolledBack,
                    [Is].False)

                Assert.That(
                    transaction.PendingUndoCount,
                    [Is].EqualTo(0))

            End Using

            ' ---------------------------------------------
            ' Nach Dispose:
            ' Änderungen müssen erhalten bleiben.
            ' ---------------------------------------------

            Assert.That(
                transaction.IsCommitted,
                [Is].True)

            Assert.That(
                transaction.IsRolledBack,
                [Is].False)

            ' ---------------------------------------------
            ' Wertänderung bleibt erhalten
            ' ---------------------------------------------

            Assert.That(
                idno1.Value,
                [Is].EqualTo("XYZ-999"))

            ' ---------------------------------------------
            ' Gelöschter Knoten bleibt entfernt
            ' ---------------------------------------------

            Assert.That(
                parent.Children.Contains(idno2),
                [Is].False)

            Assert.That(
                idno2.Parent,
                [Is].Null)

            ' ---------------------------------------------
            ' Übrige Knoten bleiben unverändert
            ' ---------------------------------------------

            Assert.That(
                parent.Children.Count,
                [Is].EqualTo(2))

            Assert.That(
                parent.Children(0),
                [Is].SameAs(idno1))

            Assert.That(
                parent.Children(1),
                [Is].SameAs(idno3))

            Assert.That(
                idno3.Value,
                [Is].EqualTo("ABC-333"))

            ' ---------------------------------------------
            ' Parent-Referenzen überprüfen
            ' ---------------------------------------------

            Assert.That(
                idno1.Parent,
                [Is].SameAs(parent))

            Assert.That(
                idno3.Parent,
                [Is].SameAs(parent))

            ' ---------------------------------------------
            ' Unterstruktur des entfernten Knotens
            ' bleibt am Knotenobjekt erhalten.
            ' ---------------------------------------------

            Assert.That(
                idno2.Children.Count,
                [Is].EqualTo(1))

            Assert.That(
                idno2.FindFirstChild("TYPE"),
                [Is].SameAs(typeNode))

            Assert.That(
                typeNode.Parent,
                [Is].SameAs(idno2))

        End Sub

        ' ============================================================
        ' Test: Doppelten Commit verhindern
        '
        ' Ablauf:
        ' 1. Knotenwert ändern
        ' 2. Commit erfolgreich ausführen
        ' 3. Commit erneut aufrufen
        '
        ' Erwartung:
        ' - Erster Commit erfolgreich
        ' - Zweiter Commit löst InvalidOperationException aus
        ' - Erster Commit bleibt gültig
        ' - Änderungen bleiben erhalten
        ' - Undo-Journal bleibt leer
        ' ============================================================

        <Test>
        Public Sub Should_Reject_Double_Commit()

            ' GEDCOM-Knoten vorbereiten.

            Dim node As New GedcomNode With {
                .Level = 1,
                .Tag = "IDNO",
                .Value = "ABC-123"
            }

            Dim transaction As New GedcomNodeTransaction()

            Using transaction

                ' Wert ändern.

                transaction.SetValue(
                    node,
                    "XYZ-999")

                Assert.That(
                    transaction.PendingUndoCount,
                    [Is].EqualTo(1))

                ' Ersten Commit ausführen.

                transaction.Commit()

                Assert.That(
                    transaction.IsCommitted,
                    [Is].True)

                Assert.That(
                    transaction.PendingUndoCount,
                    [Is].EqualTo(0))

                ' Zweiter Commit muss abgelehnt werden.

                Assert.Throws(Of InvalidOperationException)(
                    Sub()
                        transaction.Commit()
                    End Sub)

                ' Erster Commit muss weiterhin gültig sein.

                Assert.That(
                    transaction.IsCommitted,
                    [Is].True)

                Assert.That(
                    transaction.IsRolledBack,
                    [Is].False)

                Assert.That(
                    transaction.PendingUndoCount,
                    [Is].EqualTo(0))

            End Using

            ' Nach Dispose muss die Änderung erhalten bleiben.

            Assert.That(
                node.Value,
                [Is].EqualTo("XYZ-999"))

            Assert.That(
                transaction.IsCommitted,
                [Is].True)

            Assert.That(
                transaction.IsRolledBack,
                [Is].False)

        End Sub

        ' ============================================================
        ' Test: Rollback nach Commit verhindern
        '
        ' Ablauf:
        ' 1. IDNO-Wert ändern
        ' 2. Commit erfolgreich ausführen
        ' 3. Rollback versuchen
        '
        ' Erwartung:
        ' - Commit erfolgreich
        ' - Rollback löst InvalidOperationException aus
        ' - Änderungen bleiben erhalten
        ' - Transaktion bleibt bestätigt
        ' - Undo-Journal bleibt leer
        ' ============================================================

        <Test>
        Public Sub Should_Reject_Rollback_After_Commit()

            ' GEDCOM-Knoten vorbereiten.

            Dim node As New GedcomNode With {
                .Level = 1,
                .Tag = "IDNO",
                .Value = "ABC-123"
            }

            Dim transaction As New GedcomNodeTransaction()

            Using transaction

                ' Ursprünglichen Wert ändern.

                transaction.SetValue(
                    node,
                    "XYZ-999")

                Assert.That(
                    node.Value,
                    [Is].EqualTo("XYZ-999"))

                Assert.That(
                    transaction.PendingUndoCount,
                    [Is].EqualTo(1))

                ' Änderungen endgültig bestätigen.

                transaction.Commit()

                Assert.That(
                    transaction.IsCommitted,
                    [Is].True)

                Assert.That(
                    transaction.IsRolledBack,
                    [Is].False)

                Assert.That(
                    transaction.PendingUndoCount,
                    [Is].EqualTo(0))

                ' Rollback nach Commit muss abgelehnt werden.

                Dim exception =
                    Assert.Throws(Of InvalidOperationException)(
                        Sub()
                            transaction.Rollback()
                        End Sub)

                Assert.That(
                    exception.Message,
                    Does.Contain("bereits bestätigte Transaktion"))

                ' Die Änderung muss weiterhin bestehen.

                Assert.That(
                    node.Value,
                    [Is].EqualTo("XYZ-999"))

                Assert.That(
                    transaction.IsCommitted,
                    [Is].True)

                Assert.That(
                    transaction.IsRolledBack,
                    [Is].False)

            End Using

            ' Auch nach Dispose bleibt der neue Wert erhalten.

            Assert.That(
                node.Value,
                [Is].EqualTo("XYZ-999"))

            Assert.That(
                transaction.IsCommitted,
                [Is].True)

            Assert.That(
                transaction.IsRolledBack,
                [Is].False)

            Assert.That(
                transaction.PendingUndoCount,
                [Is].EqualTo(0))

        End Sub
    End Class

End Namespace
