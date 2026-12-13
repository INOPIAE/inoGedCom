Imports inoGedCom.Core.Enums

Namespace Models

    ''' <summary>
    ''' Beschreibt einen Treffer einer GEDCOM-Knotenregel
    ''' einschließlich aller Unterknoten.
    ''' </summary>
    Public Class NodeRulePreviewItem

        ''' <summary>
        ''' XRef-ID des übergeordneten Datensatzes.
        ''' </summary>
        Public Property RecordId As String = ""

        ''' <summary>
        ''' GEDCOM-Tag des gefundenen Knotens.
        ''' </summary>
        Public Property Tag As String = ""

        ''' <summary>
        ''' Ursprünglicher Knotenwert.
        ''' </summary>
        Public Property OriginalValue As String = ""

        ''' <summary>
        ''' Geplanter neuer Wert.
        ''' </summary>
        Public Property NewValue As String = ""

        ''' <summary>
        ''' Geplante Aktion.
        ''' </summary>
        Public Property ActionType As NodeActionType

        ''' <summary>
        ''' Vollständige GEDCOM-Darstellung
        ''' einschließlich aller Unterknoten.
        ''' </summary>
        Public Property GedcomPreview As String = ""

        ''' <summary>
        ''' Anzahl aller untergeordneten Knoten.
        ''' </summary>
        Public Property ChildNodeCount As Integer

        ''' <summary>
        ''' Kennzeichnet, ob der Treffer später
        ''' verarbeitet werden soll.
        ''' </summary>
        Public Property IsSelected As Boolean = True

        ''' <summary>
        ''' Referenz auf den beim Kontrolllauf gefundenen Knoten.
        ''' Wird nicht serialisiert.
        ''' </summary>
        <System.Xml.Serialization.XmlIgnore>
        Public Property TargetNode As GedcomNode


    End Class

End Namespace
