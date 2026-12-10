Imports System.IO
Imports System.Xml.Serialization
Imports inoGedCom.Core.Models

Namespace Services

    Public Class PlaceMappingService

        Public Sub SaveMappings(
            mappings As IEnumerable(Of PlaceMapping),
            fileName As String)

            Dim data As New PlaceMappingCollection()

            data.Mappings.AddRange(
                mappings)

            Dim serializer As New XmlSerializer(
                GetType(PlaceMappingCollection))

            Using stream =
                File.Create(fileName)

                serializer.Serialize(
                    stream,
                    data)

            End Using

        End Sub

        Public Function LoadMappings(
            fileName As String
        ) As List(Of PlaceMapping)

            If Not File.Exists(fileName) Then

                Return New List(Of PlaceMapping)

            End If

            Dim serializer As New XmlSerializer(
                GetType(PlaceMappingCollection))

            Using stream =
                File.OpenRead(fileName)

                Dim data =
                    DirectCast(
                        serializer.Deserialize(stream),
                        PlaceMappingCollection)

                Return data.Mappings

            End Using

        End Function

        Public Sub MergeSaveMappings(mappings As IEnumerable(Of PlaceMapping), fileName As String)

            Dim existingMappings = LoadMappings(fileName)

            Dim merged As New Dictionary(Of String, PlaceMapping)(StringComparer.OrdinalIgnoreCase)

            ' Vorhandene Einträge laden

            For Each mapping In existingMappings

                If String.IsNullOrWhiteSpace(mapping.Variante) Then

                    Continue For

                End If

                If Not merged.ContainsKey(mapping.Variante) Then

                    merged.Add(mapping.Variante, mapping)

                End If

            Next

            ' Neue Einträge aus dem Grid übernehmen

            For Each mapping In mappings

                If String.IsNullOrWhiteSpace(mapping.Variante) Then

                    Continue For

                End If

                ' Unbearbeitete Einträge nicht speichern

                If String.IsNullOrWhiteSpace(mapping.Korrekturwert) AndAlso
                   String.IsNullOrWhiteSpace(mapping.Ersetzungswert) Then

                    Continue For

                End If

                merged(mapping.Variante) = mapping

            Next

            SaveMappings(
                merged.Values.
                    OrderBy(Function(x) x.Variante).
                    ToList(),
                fileName)

        End Sub

    End Class

End Namespace
