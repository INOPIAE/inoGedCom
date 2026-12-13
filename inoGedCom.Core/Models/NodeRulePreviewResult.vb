Namespace Models

    ''' <summary>
    ''' Gesamtergebnis eines Kontrolllaufs.
    ''' </summary>
    Public Class NodeRulePreviewResult

        ''' <summary>
        ''' Alle gefundenen Treffer.
        ''' </summary>
        Public ReadOnly Property Items As New List(
            Of NodeRulePreviewItem)

        ''' <summary>
        ''' Anzahl gefundener Hauptknoten.
        ''' </summary>
        Public ReadOnly Property MatchCount As Integer

            Get
                Return Items.Count
            End Get

        End Property

        ''' <summary>
        ''' Anzahl aller Unterknoten.
        ''' </summary>
        Public ReadOnly Property ChildNodeCount As Integer

            Get
                Return Items.Sum(
                    Function(x) x.ChildNodeCount)
            End Get

        End Property

        ''' <summary>
        ''' Anzahl aller Knoten, die bei einer
        ''' Löschaktion entfernt würden.
        ''' </summary>
        Public ReadOnly Property TotalDeleteNodeCount As Integer

            Get

                Return Items.
                    Where(
                        Function(x)
                            Return x.ActionType =
                                Enums.NodeActionType.Delete
                        End Function).
                    Sum(
                        Function(x)
                            Return 1 + x.ChildNodeCount
                        End Function)

            End Get

        End Property

        ''' <summary>
        ''' SHA-256-Fingerabdruck des GEDCOM-Dokuments
        ''' zum Zeitpunkt des Kontrolllaufs.
        ''' </summary>
        Public Property DocumentFingerprint As String = ""

        ''' <summary>
        ''' Fingerabdruck der Regelkonfiguration
        ''' zum Zeitpunkt des Kontrolllaufs.
        ''' </summary>
        Public Property RuleFingerprint As String = ""

        ''' <summary>
        ''' Kennzeichnet, ob der Benutzer die
        ''' Ausführung ausdrücklich bestätigt hat.
        ''' </summary>
        Public Property IsConfirmed As Boolean = False

    End Class

End Namespace
