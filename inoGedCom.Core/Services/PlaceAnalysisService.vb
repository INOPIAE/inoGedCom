Imports System.IO
Imports System.Text
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Services
Imports inoGedCom.Core.Statistics

Public Class PlaceAnalysisService

    Public Function Analyze(document As GedcomDocument) As List(Of PlaceVariantInfo)

        Dim result As New Dictionary(Of String, PlaceVariantInfo)

        Dim locDefinitions = BuildLocationDictionary(document)

        Dim walker As New GedcomWalker()

        For Each node In walker.FindNodes(document, "PLAC")

            Dim variante As String = If(node.Value, String.Empty).Trim()

            Dim locId As String = ""

            Dim locNode = node.FindFirstChild("_LOC")


            If locNode IsNot Nothing Then
                locId = If(locNode.Value, String.Empty).Trim()
            End If

            Dim ortsdefinition As String = ""

            If locId <> "" AndAlso locDefinitions.ContainsKey(locId) Then

                ortsdefinition = locDefinitions(locId).Name

            End If

            Dim istResiMitKomma = IsResidencePlaceVariant(node)

            Dim key = $"{variante}|{locId}"

            If result.ContainsKey(key) Then

                result(key).Anzahl += 1

                If istResiMitKomma Then

                    result(key).IstResiMitKomma = True

                End If

            Else

                result.Add(
            key,
            New PlaceVariantInfo With {
                .Variante = variante,
                .LocId = locId,
                .Ortsdefinition = ortsdefinition,
                .Anzahl = 1,
                .IstResiMitKomma = istResiMitKomma,
                .NurDefinition = False
            })

            End If

        Next

        ' Nicht verwendete _LOC-Definitionen ergänzen
        For Each location In locDefinitions

            Dim exists = result.Values.Any(Function(x) x.LocId = location.Key)

            If Not exists Then

                result.Add(
                    Guid.NewGuid().ToString(),
                    New PlaceVariantInfo With {
                        .Variante = "",
                        .LocId = location.Key,
                        .Ortsdefinition = location.Value.Name,
                        .Anzahl = 0,
                        .IstResiMitKomma = False,
                        .NurDefinition = True
                    })

            End If

        Next

        'Return result.Values.
        '    OrderByDescending(Function(x) x.Anzahl).
        '    ThenBy(Function(x) x.Ortsdefinition).
        '    ThenBy(Function(x) x.Variante).
        '    ToList()

        Return result.Values.ToList()
    End Function

    Private Function BuildLocationDictionary(document As GedcomDocument) As Dictionary(Of String, PlaceDefinition)

        Dim result As New Dictionary(Of String, PlaceDefinition)(StringComparer.OrdinalIgnoreCase)

        Dim walker As New GedcomWalker()

        For Each locRecord In walker.FindRecords(document, "_LOC")

            Dim locId = If(locRecord.XRefId, String.Empty).Trim()


            If String.IsNullOrWhiteSpace(locId) Then

                Continue For

            End If

            Dim definition As New PlaceDefinition With {.LocId = locId}

            Dim nameNode = locRecord.FindFirstChild("NAME")

            If nameNode IsNot Nothing Then

                definition.Name = If(nameNode.Value, String.Empty).Trim()

            End If

            If Not result.ContainsKey(locId) Then

                result.Add(locId, definition)

            End If

        Next

        Return result

    End Function

    Private Function IsResidencePlaceVariant(placeNode As GedcomNode) As Boolean

        If placeNode Is Nothing Then
            Return False
        End If

        If placeNode.Parent Is Nothing Then
            Return False
        End If

        If Not String.Equals(placeNode.Parent.Tag, "RESI", StringComparison.OrdinalIgnoreCase) Then

            Return False

        End If

        Return placeNode.Value.Contains(",")

    End Function

    Public Sub ExportCsv(variants As IEnumerable(Of PlaceVariantInfo), fileName As String
)

        Using writer As New StreamWriter(fileName, False, Encoding.UTF8)

            writer.WriteLine("Variante;LocId;Ortsdefinition;Anzahl;IstResiMitKomma;NurDefinition")

            For Each item In variants

                writer.WriteLine(
                    $"""{item.Variante}"";" &
                    $"""{item.LocId}"";" &
                    $"""{item.Ortsdefinition}"";" &
                    $"{item.Anzahl};" &
                    $"{item.IstResiMitKomma};" &
                    $"{item.NurDefinition}")

            Next

        End Using

    End Sub
End Class
