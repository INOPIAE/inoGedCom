Imports System.Linq
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services

Namespace Rules

    ''' <summary>
    ''' Zerlegt ausgewählte RESI/PLAC-Einträge mit Komma
    ''' in mehrere eigenständige RESI-Einträge.
    ''' </summary>
    ''' <remarks>
    ''' Beispiel:
    '''
    ''' Vorher:
    '''
    ''' 1 RESI
    ''' 2 PLAC Lerbach, Dorste
    '''
    ''' Nachher:
    '''
    ''' 1 RESI
    ''' 2 PLAC Lerbach
    ''' 3 _LOC @P1103@
    '''
    ''' 1 RESI
    ''' 2 PLAC Dorste
    ''' 3 _LOC @P417@
    '''
    ''' Die Regel arbeitet ausschließlich auf PLAC-Werten,
    ''' deren Mapping SplitResidence = True besitzt.
    ''' </remarks>
    Public Class SplitResidencePlacesRule
        Inherits RuleBase

        Public Overrides Function Apply(
            context As RuleContext
        ) As RuleResult

            Dim walker As New GedcomWalker()

            Dim splitVariants As New HashSet(
                Of String)(
                StringComparer.OrdinalIgnoreCase)

            For Each mapping In context.PlaceMappings

                If Not mapping.SplitResidence Then
                    Continue For
                End If

                If String.IsNullOrWhiteSpace(
                    mapping.Variante) Then

                    Continue For

                End If

                splitVariants.Add(
                    mapping.Variante.Trim())

            Next

            If splitVariants.Count = 0 Then
                Return Result
            End If

            Dim locationDictionary =
                BuildLocationDictionary(
                    context.Document,
                    walker)

            Dim residenceNodes =
                walker.FindNodes(
                    context.Document,
                    "RESI").
                ToList()

            For Each resiNode In residenceNodes

                Dim placNode =
                    resiNode.FindFirstChild(
                        "PLAC")

                If placNode Is Nothing Then
                    Continue For
                End If

                Dim placeValue =
                    If(
                        placNode.Value,
                        String.Empty).
                    Trim()

                If String.IsNullOrWhiteSpace(
                    placeValue) Then

                    Continue For

                End If

                If Not splitVariants.Contains(
                    placeValue) Then

                    Continue For

                End If

                Dim placeParts =
                    placeValue.Split(","c).
                    Select(
                        Function(x)
                            Return x.Trim()
                        End Function).
                    Where(
                        Function(x)
                            Return Not String.IsNullOrWhiteSpace(
                                x)
                        End Function).
                    ToList()

                If placeParts.Count < 2 Then
                    Continue For
                End If

                Dim parentNode =
                    resiNode.Parent

                If parentNode Is Nothing Then
                    Continue For
                End If

                Dim insertIndex =
                    parentNode.Children.
                    IndexOf(resiNode)

                For Each placePart In placeParts

                    Dim newResi As New GedcomNode With {
                        .Level = resiNode.Level,
                        .Tag = "RESI"
                    }

                    Dim newPlac As New GedcomNode With {
                        .Level = placNode.Level,
                        .Tag = "PLAC",
                        .Value = placePart
                    }

                    newResi.AddChild(
                        newPlac)

                    If locationDictionary.ContainsKey(
                        placePart) Then

                        newPlac.AddChild(
                            New GedcomNode With {
                                .Level = newPlac.Level + 1,
                                .Tag = "_LOC",
                                .Value = locationDictionary(placePart)
                            })

                    End If

                    parentNode.Children.Insert(
                        insertIndex,
                        newResi)

                    insertIndex += 1

                Next

                parentNode.Children.Remove(
                    resiNode)

                AddChange()

                Dim record =
                    resiNode.GetRootRecord()

                If record IsNot Nothing Then

                    AddMessage(
                        record,
                        $"RESI '{placeValue}' in {placeParts.Count} RESI-Einträge aufgeteilt")

                End If

            Next

            Return Result

        End Function

        ''' <summary>
        ''' Erstellt ein Dictionary aus Ortsname → _LOC-ID.
        ''' </summary>
        Private Function BuildLocationDictionary(
            document As GedcomDocument,
            walker As GedcomWalker
        ) As Dictionary(Of String, String)

            Dim result As New Dictionary(
                Of String,
                String)(
                StringComparer.OrdinalIgnoreCase)

            For Each locRecord In
                walker.FindRecords(
                    document,
                    "_LOC")

                If String.IsNullOrWhiteSpace(
                    locRecord.XRefId) Then

                    Continue For

                End If

                Dim nameNode =
                    locRecord.FindFirstChild(
                        "NAME")

                If nameNode Is Nothing Then
                    Continue For
                End If

                If String.IsNullOrWhiteSpace(
                    nameNode.Value) Then

                    Continue For

                End If

                Dim placeName =
                    nameNode.Value.Trim()

                If Not result.ContainsKey(
                    placeName) Then

                    result.Add(
                        placeName,
                        locRecord.XRefId)

                End If

            Next

            Return result

        End Function

    End Class

End Namespace