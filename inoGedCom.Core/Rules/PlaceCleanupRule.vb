Imports System.Text.RegularExpressions
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services
Imports System.Linq

Namespace Rules

    ''' <summary>
    ''' Bereinigt PLAC-Werte und ergänzt fehlende _LOC-Referenzen.
    ''' </summary>
    ''' <remarks>
    ''' Unterstützte Fälle:
    '''
    ''' PLAC Lerbach,,,
    '''     -> PLAC Lerbach
    '''
    ''' PLAC Lerbach, Hs.Nr. 18
    '''     -> PLAC Lerbach
    '''     -> ADDR Hs.Nr. 18
    '''     -> _LOC ergänzen
    '''
    ''' Die Regel ergänzt nur dann einen _LOC-Knoten,
    ''' wenn eine passende _LOC-Definition existiert.
    '''
    ''' Mehrstufige Ortsangaben wie
    ''' "Dorste, Auf der Meyerbreite"
    ''' werden bewusst nicht behandelt.
    ''' </remarks>
    Public Class PlaceCleanupRule
        Inherits RuleBase

        Public Overrides Function Apply(context As RuleContext) As RuleResult

            Dim walker As New GedcomWalker()

            ' Ortsdefinitionen (_LOC) als Dictionary aufbauen:
            '
            ' Lerbach -> @P1103@
            ' Dorste  -> @P417@
            '
            ' Wird später sowohl für die _LOC-Ergänzung
            ' als auch für die Ortsbereinigung verwendet.
            Dim placeDictionary = BuildLocationNameDictionary(context.Document, walker)

            Dim placeNodes = walker.FindNodes(context.Document, "PLAC").ToList()

            For Each placNode In placeNodes

                If String.IsNullOrWhiteSpace(placNode.Value) Then

                    Continue For

                End If

                Dim originalValue = placNode.Value.Trim()

                Dim normalizedPlace = originalValue

                ' Wird gefüllt wenn ein
                ' RESI-Ort mit Hausnummer erkannt wurde.
                '
                ' Beispiel:
                ' Lerbach, Hs.Nr. 18
                Dim addressPart As String = Nothing

                ' ------------------------------------------------
                ' Fall 1:
                '
                ' PLAC Lerbach,,,
                '
                ' =>
                '
                ' PLAC Lerbach
                ' ------------------------------------------------

                If normalizedPlace.EndsWith(",,,") Then

                    normalizedPlace = normalizedPlace.Substring(0, normalizedPlace.Length - 3).Trim()

                    placNode.Value = normalizedPlace

                    AddChange()

                    Dim record = placNode.GetRootRecord()

                    If record IsNot Nothing Then

                        AddMessage(record, $"PLAC '{originalValue}' → '{normalizedPlace}' bereinigt")

                    End If

                End If

                ' ------------------------------------------------
                ' Fall 2:
                '
                ' RESI
                '   PLAC Lerbach, Hs.Nr. 18
                '
                ' =>
                '
                ' RESI
                '   PLAC Lerbach
                '   ADDR Hs.Nr. 18
                '
                ' Nur wenn der hintere Teil mindestens
                ' eine Ziffer enthält.
                '
                ' Dadurch werden Ortshierarchien wie
                '
                ' Dorste, Auf der Meyerbreite
                '
                ' bewusst NICHT verändert.
                ' ------------------------------------------------

                If placNode.Parent IsNot Nothing AndAlso
                    String.Equals(placNode.Parent.Tag, "RESI", StringComparison.OrdinalIgnoreCase) Then

                    Dim parts = normalizedPlace.Split(","c)

                    If parts.Length = 2 Then

                        Dim placePart = parts(0).Trim()

                        Dim candidateAddress = parts(1).Trim()

                        If ContainsDigit(candidateAddress) Then

                            normalizedPlace = placePart

                            addressPart = candidateAddress

                            If placNode.Value <> placePart Then

                                placNode.Value = placePart

                                AddChange()

                                Dim record = placNode.GetRootRecord()

                                If record IsNot Nothing Then

                                    AddMessage(
                                record,
                                $"PLAC '{originalValue}' → '{placePart}' bereinigt")

                                End If

                            End If

                        End If

                    End If

                End If

                ' ------------------------------------------------
                ' Fehlendes ADDR ergänzen
                '
                ' Aus:
                '   PLAC Lerbach, Hs.Nr. 18
                '
                ' Wird:
                '   PLAC Lerbach
                '   ADDR Hs.Nr. 18
                ' ------------------------------------------------

                If Not String.IsNullOrWhiteSpace(addressPart) Then

                    Dim existingAddress = placNode.Parent.FindFirstChild("ADDR")

                    ' Vorhandene ADDR-Angaben niemals überschreiben
                    If existingAddress Is Nothing Then

                        placNode.Parent.AddChild(New GedcomNode With {
                        .Level = placNode.Level,
                        .Tag = "ADDR",
                        .Value = addressPart
                    })

                        AddChange()

                        Dim record = placNode.GetRootRecord()

                        If record IsNot Nothing Then

                            AddMessage(record, $"ADDR '{addressPart}' ergänzt")

                        End If

                    End If

                End If

                ' ------------------------------------------------
                ' _LOC ergänzen
                '
                ' Nur wenn:
                ' - noch kein _LOC vorhanden ist
                ' - eine passende Ortsdefinition existiert
                ' ------------------------------------------------

                If placNode.FindFirstChild("_LOC") IsNot Nothing Then

                    Continue For

                End If

                If Not placeDictionary.ContainsKey(normalizedPlace) Then

                    Continue For

                End If

                Dim locId = placeDictionary(normalizedPlace)

                placNode.AddChild(New GedcomNode With {
                        .Level = placNode.Level + 1,
                        .Tag = "_LOC",
                        .Value = locId
                    })

                AddChange()

                Dim rootRecord = placNode.GetRootRecord()

                If rootRecord IsNot Nothing Then

                    AddMessage(rootRecord, $"_LOC {locId} für PLAC '{normalizedPlace}' ergänzt")

                End If

            Next

            Return Result

        End Function

        Private Function ContainsDigit(value As String) As Boolean

            Return Regex.IsMatch(value, "\d")

        End Function

        Private Function BuildLocationNameDictionary(document As GedcomDocument, walker As GedcomWalker) As Dictionary(Of String, String)

            Dim result As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

            For Each locRecord In walker.FindRecords(document, "_LOC")

                Dim locId = If(locRecord.XRefId, String.Empty).Trim()

                If String.IsNullOrWhiteSpace(locId) Then

                    Continue For

                End If

                Dim nameNode = locRecord.FindFirstChild("NAME")

                If nameNode Is Nothing Then

                    Continue For

                End If

                Dim locationName = If(nameNode.Value, String.Empty).Trim()

                If String.IsNullOrWhiteSpace(locationName) Then

                    Continue For

                End If

                If Not result.ContainsKey(locationName) Then

                    result.Add(locationName, locId)

                End If

            Next

            Return result

        End Function

    End Class

End Namespace
