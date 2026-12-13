Imports System
Imports System.Collections.Generic
Imports inoGedCom.Core.Models

Namespace Rules

    ''' <summary>
    ''' Verwaltet eine Transaktion für Änderungen
    ''' an einem GEDCOM-Knotenbaum.
    ''' </summary>
    ''' <remarks>
    ''' Unterstützte Operationen:
    '''
    ''' - SetValue:
    '''   Ändert einen Knotenwert.
    '''
    ''' - RemoveNode:
    '''   Entfernt einen Knoten einschließlich
    '''   seiner Unterstruktur aus dem Baum.
    '''
    ''' - Commit:
    '''   Übernimmt sämtliche Änderungen endgültig.
    '''
    ''' - Rollback:
    '''   Stellt den ursprünglichen Zustand wieder her.
    '''
    ''' - Dispose:
    '''   Führt automatisch einen Rollback aus,
    '''   falls kein Commit erfolgt ist.
    '''
    ''' Die Transaktion arbeitet mit einem Undo-Journal.
    ''' Die Änderungen werden unmittelbar ausgeführt.
    ''' </remarks>
    Public NotInheritable Class GedcomNodeTransaction
        Implements IDisposable

        ' =====================================================
        ' Felder
        ' =====================================================

        ''' <summary>
        ''' Speichert die Rücksetzoperationen.
        ''' Stack stellt die umgekehrte Reihenfolge sicher.
        ''' </summary>
        Private ReadOnly _undoActions As New Stack(Of Action)()

        ''' <summary>
        ''' Kennzeichnet eine erfolgreich abgeschlossene
        ''' Transaktion.
        ''' </summary>
        Private _committed As Boolean = False

        ''' <summary>
        ''' Kennzeichnet eine bereits zurückgesetzte
        ''' Transaktion.
        ''' </summary>
        Private _rolledBack As Boolean = False

        ''' <summary>
        ''' Kennzeichnet, ob Dispose bereits ausgeführt wurde.
        ''' </summary>
        Private _disposed As Boolean = False

        ' =====================================================
        ' Eigenschaften
        ' =====================================================

        ''' <summary>
        ''' True, wenn die Transaktion bestätigt wurde.
        ''' </summary>
        Public ReadOnly Property IsCommitted As Boolean
            Get
                Return _committed
            End Get
        End Property

        ''' <summary>
        ''' True, wenn die Transaktion zurückgesetzt wurde.
        ''' </summary>
        Public ReadOnly Property IsRolledBack As Boolean
            Get
                Return _rolledBack
            End Get
        End Property

        ''' <summary>
        ''' Anzahl der gespeicherten Rücksetzoperationen.
        ''' </summary>
        Public ReadOnly Property PendingUndoCount As Integer
            Get
                Return _undoActions.Count
            End Get
        End Property

        ' =====================================================
        ' SetValue
        ' =====================================================

        ''' <summary>
        ''' Ändert den Wert eines GEDCOM-Knotens.
        ''' Der ursprüngliche Wert wird für einen
        ''' möglichen Rollback gespeichert.
        ''' </summary>
        Public Sub SetValue(
            node As GedcomNode,
            newValue As String
        )

            EnsureActive()

            If node Is Nothing Then
                Throw New ArgumentNullException(NameOf(node))
            End If

            Dim oldValue As String = node.Value

            ' Keine Änderung erforderlich.
            If String.Equals(
                oldValue,
                newValue,
                StringComparison.Ordinal) Then

                Return

            End If

            ' Rücksetzoperation vor der Änderung speichern.
            _undoActions.Push(
                Sub()
                    node.Value = oldValue
                End Sub)

            ' Neuen Wert setzen.
            node.Value = newValue

        End Sub

        ' =====================================================
        ' RemoveNode
        ' =====================================================

        ''' <summary>
        ''' Entfernt einen GEDCOM-Knoten aus seinem Parent.
        '''
        ''' Die ursprüngliche Position wird gespeichert,
        ''' damit der Knoten bei einem Rollback an exakt
        ''' derselben Stelle wieder eingefügt werden kann.
        '''
        ''' Die Unterknoten bleiben am entfernten Objekt
        ''' erhalten und werden beim Rollback mit
        ''' wiederhergestellt.
        ''' </summary>
        Public Sub RemoveNode(
            node As GedcomNode
        )

            EnsureActive()

            If node Is Nothing Then
                Throw New ArgumentNullException(NameOf(node))
            End If

            Dim parent As GedcomNode = node.Parent

            If parent Is Nothing Then

                Throw New InvalidOperationException(
                    "Ein GEDCOM-Wurzelknoten kann nicht " &
                    "mit RemoveNode entfernt werden.")

            End If

            Dim originalIndex As Integer =
                parent.Children.IndexOf(node)

            If originalIndex < 0 Then

                Throw New InvalidOperationException(
                    "Der Knoten befindet sich nicht " &
                    "in der Children-Collection seines Parents.")

            End If

            ' ---------------------------------------------
            ' Rücksetzoperation registrieren.
            '
            ' Beim Rollback wird der Knoten wieder an
            ' seiner ursprünglichen Position eingefügt.
            ' ---------------------------------------------

            _undoActions.Push(
                Sub()

                    ' Verhindert ein doppeltes Einfügen.
                    If parent.Children.Contains(node) Then

                        Throw New InvalidOperationException(
                            "Rollback fehlgeschlagen: " &
                            "Der Knoten ist bereits im Parent vorhanden.")

                    End If

                    ' Ursprüngliche Position wiederherstellen.
                    parent.Children.Insert(
                        originalIndex,
                        node)

                    ' Parent-Referenz wiederherstellen.
                    node.Parent = parent

                End Sub)

            ' ---------------------------------------------
            ' Knoten entfernen.
            ' ---------------------------------------------

            If Not parent.Children.Remove(node) Then

                Throw New InvalidOperationException(
                    "Der GEDCOM-Knoten konnte nicht entfernt werden.")

            End If

            ' Parent-Referenz des entfernten Knotens lösen.
            node.Parent = Nothing

        End Sub

        ' =====================================================
        ' Commit
        ' =====================================================

        ''' <summary>
        ''' Bestätigt sämtliche Änderungen endgültig.
        '''
        ''' Nach Commit kann kein Rollback mehr
        ''' durchgeführt werden.
        ''' </summary>
        Public Sub Commit()

            EnsureActive()

            _committed = True

            ' Undo-Journal wird nicht mehr benötigt.
            _undoActions.Clear()

        End Sub

        ' =====================================================
        ' Rollback
        ' =====================================================

        ''' <summary>
        ''' Macht sämtliche Änderungen in umgekehrter
        ''' Reihenfolge rückgängig.
        '''
        ''' Bei einem Fehler wird eine Ausnahme ausgelöst.
        ''' </summary>
        Public Sub Rollback()

            If _disposed Then

                Throw New ObjectDisposedException(
                    NameOf(GedcomNodeTransaction))

            End If

            If _committed Then

                Throw New InvalidOperationException(
                    "Eine bereits bestätigte Transaktion " &
                    "kann nicht zurückgesetzt werden.")

            End If

            ' Mehrfacher Rollback ist wirkungslos.
            If _rolledBack Then
                Return
            End If

            ' ---------------------------------------------
            ' Rücksetzoperationen ausführen.
            ' ---------------------------------------------

            While _undoActions.Count > 0

                ' Peek statt Pop:
                ' Eine fehlgeschlagene Undo-Aktion bleibt
                ' dadurch im Journal erhalten.
                Dim undoAction As Action =
                    _undoActions.Peek()

                Try

                    undoAction()

                    ' Erst nach erfolgreichem Undo entfernen.
                    _undoActions.Pop()

                Catch ex As Exception

                    Throw New InvalidOperationException(
                        "Rollback der GEDCOM-Transaktion " &
                        "fehlgeschlagen. " &
                        "Das Dokument befindet sich möglicherweise " &
                        "in einem teilweise veränderten Zustand.",
                        ex)

                End Try

            End While

            _rolledBack = True

        End Sub

        ' =====================================================
        ' Dispose
        ' =====================================================

        ''' <summary>
        ''' Führt automatisch einen Rollback aus,
        ''' wenn die Transaktion nicht bestätigt wurde.
        ''' </summary>
        Public Sub Dispose() Implements IDisposable.Dispose

            If _disposed Then
                Return
            End If

            Try

                If Not _committed AndAlso
                   Not _rolledBack Then

                    Rollback()

                End If

            Finally

                _disposed = True

            End Try

        End Sub

        ' =====================================================
        ' EnsureActive
        ' =====================================================

        ''' <summary>
        ''' Stellt sicher, dass die Transaktion
        ''' noch aktiv ist.
        ''' </summary>
        Private Sub EnsureActive()

            If _disposed Then

                Throw New ObjectDisposedException(
                    NameOf(GedcomNodeTransaction))

            End If

            If _committed Then

                Throw New InvalidOperationException(
                    "Die Transaktion wurde bereits bestätigt.")

            End If

            If _rolledBack Then

                Throw New InvalidOperationException(
                    "Die Transaktion wurde bereits zurückgesetzt.")

            End If

        End Sub

    End Class

End Namespace
