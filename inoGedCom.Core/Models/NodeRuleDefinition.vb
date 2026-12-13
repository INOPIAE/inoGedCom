Imports inoGedCom.Core.Enums

Namespace Models

    ''' <summary>
    ''' Konfiguration einer generischen
    ''' GEDCOM-Knotenregel.
    ''' </summary>
    Public Class NodeRuleDefinition

        ''' <summary>
        ''' Kennzeichnet, ob die Regel aktiviert ist.
        ''' </summary>
        Public Property IsEnabled As Boolean = True

        ''' <summary>
        ''' GEDCOM-Tag, das durchsucht werden soll.
        ''' Zunächst IDNO.
        ''' </summary>
        Public Property TargetTag As String = "IDNO"

        ''' <summary>
        ''' Art des Suchvergleichs.
        ''' </summary>
        Public Property MatchType As NodeMatchType =
            NodeMatchType.Contains

        ''' <summary>
        ''' Suchmuster mit Platzhaltern.
        '''
        ''' * = beliebig viele Zeichen
        ''' ? = genau ein Zeichen
        ''' </summary>
        Public Property SearchPattern As String = ""

        ''' <summary>
        ''' Groß-/Kleinschreibung ignorieren.
        ''' </summary>
        Public Property IgnoreCase As Boolean = True

        ''' <summary>
        ''' Geplante Aktion.
        ''' </summary>
        Public Property ActionType As NodeActionType =
            NodeActionType.Delete

        ''' <summary>
        ''' Neuer Wert bei einer Ersetzung.
        ''' Unterstützt {1}, {2} usw.
        ''' </summary>
        Public Property ReplacementValue As String = ""

    End Class

End Namespace
