Imports System.Xml.Serialization

Namespace Models

    <XmlRoot("PlaceMappings")>
    Public Class PlaceMappingCollection

        <XmlElement("PlaceMapping")>
        Public Property Mappings As New List(Of PlaceMapping)

    End Class

End Namespace