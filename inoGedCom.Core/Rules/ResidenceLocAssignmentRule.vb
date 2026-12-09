Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services

Namespace Rules

    ''' <summary>
    ''' Ergänzt fehlende GEDCOM-_LOC-Referenzen bei RESI/PLAC-Einträgen.
    ''' </summary>
    ''' <remarks>
    ''' Die Regel wertet ausschließlich Wohnorte (RESI) aus.
    '''
    ''' Unterstützter Fall:
    '''
    ''' <![CDATA[
    ''' 0 @P1103@ _LOC
    ''' 1 NAME Aarhaus
    '''
    ''' 1 RESI
    ''' 2 PLAC Aarhaus
    ''' ]]>
    '''
    ''' wird zu:
    '''
    ''' <![CDATA[
    ''' 1 RESI
    ''' 2 PLAC Aarhaus
    ''' 3 _LOC @P1103@
    ''' ]]>
    '''
    ''' Voraussetzungen:
    ''' - Der RESI-Knoten enthält genau einen PLAC-Knoten.
    ''' - Der PLAC-Wert entspricht exakt dem NAME-Wert eines _LOC-Datensatzes.
    ''' - Der PLAC-Knoten besitzt noch keinen _LOC-Unterknoten.
    '''
    ''' Sicherheitsregeln:
    ''' - Vorhandene _LOC-Knoten werden niemals geändert.
    ''' - Vorhandene _LOC-Knoten werden niemals überschrieben.
    ''' - Existiert keine passende _LOC-Definition, bleibt der Datensatz unverändert.
    ''' - Die Regel erzeugt keine neuen _LOC-Datensätze.
    '''
    ''' Nicht Bestandteil dieser Regel:
    ''' - Mehrstufige Ortsangaben:
    '''   PLAC Dorste, Auf der Meyerbreite
    '''   PLAC Förste, Dorste
    '''   PLAC Hattorf, Dorste, Kamschlacken
    '''
    ''' - Ortsnormalisierung
    ''' - GOV-Zuordnung
    ''' - Fuzzy-Matching
    ''' - Schreibweisenkorrekturen
    ''' - Behandlung von PLAC-Werten mit leeren Hierarchiestufen
    '''   (z. B. "Dorste,,,")
    '''
    ''' Diese Fälle werden durch zukünftige Ortsanalyse- und
    ''' Ortsnormalisierungsregeln behandelt.
    ''' </remarks>
    Public Class ResidenceLocAssignmentRule
        Inherits RuleBase

        ''' <summary>
        ''' Ergänzt fehlende _LOC-Referenzen an RESI/PLAC-Knoten,
        ''' wenn eine eindeutige passende Ortsdefinition vorhanden ist.
        ''' </summary>
        ''' <param name="context">
        ''' Enthält das zu verarbeitende GEDCOM-Dokument und die
        ''' für die Regelausführung benötigten Dienste.
        ''' </param>
        ''' <returns>
        ''' Ein <see cref="RuleResult"/>, das die Anzahl der vorgenommenen
        ''' Änderungen sowie die erzeugten Meldungen enthält.
        ''' </returns>
        ''' <remarks>
        ''' Die Regel durchsucht alle RESI-Knoten des Dokuments.
        '''
        ''' Für jeden RESI-Knoten wird geprüft:
        ''' - Existiert ein PLAC-Knoten?
        ''' - Besitzt der PLAC-Knoten bereits einen _LOC-Knoten?
        ''' - Existiert eine _LOC-Definition mit identischem NAME-Wert?
        '''
        ''' Wird eine passende Ortsdefinition gefunden, wird ein fehlender
        ''' _LOC-Knoten ergänzt.
        '''
        ''' Beispiel:
        '''
        ''' <![CDATA[
        ''' 0 @P1103@ _LOC
        ''' 1 NAME Aarhaus
        '''
        ''' 1 RESI
        ''' 2 PLAC Aarhaus
        ''' ]]>
        '''
        ''' wird zu:
        '''
        ''' <![CDATA[
        ''' 1 RESI
        ''' 2 PLAC Aarhaus
        ''' 3 _LOC @P1103@
        ''' ]]>
        '''
        ''' Vorhandene _LOC-Knoten bleiben unverändert.
        ''' Existiert keine passende Ortsdefinition, wird keine Änderung
        ''' vorgenommen.
        '''
        ''' Die Regel wertet ausschließlich exakte Namensübereinstimmungen aus.
        ''' Mehrstufige oder normalisierte Ortsangaben werden nicht berücksichtigt.
        ''' </remarks>
        Public Overrides Function Apply(context As RuleContext) As RuleResult

            Dim walker As New GedcomWalker()

            Dim placeDictionary = BuildLocationNameDictionary(context.Document, walker)

            For Each resiNode In walker.FindNodes(context.Document, "RESI")

                Dim placNode = resiNode.FindFirstChild("PLAC")

                If placNode Is Nothing Then
                    Continue For
                End If

                ' Bereits ein _LOC vorhanden?
                If placNode.FindFirstChild("_LOC") IsNot Nothing Then
                    Continue For
                End If

                Dim placeName = If(placNode.Value, String.Empty).Trim()

                If String.IsNullOrWhiteSpace(placeName) Then

                    Continue For

                End If

                If Not placeDictionary.ContainsKey(placeName) Then

                    Continue For

                End If

                Dim locId = placeDictionary(placeName)

                placNode.AddChild(
                    New GedcomNode With {
                        .Level = placNode.Level + 1,
                        .Tag = "_LOC",
                        .Value = locId
                    })

                AddChange()

                Dim record =
                    placNode.GetRootRecord()

                If record IsNot Nothing Then

                    AddMessage(record, $"_LOC {locId} für RESI/PLAC '{placeName}' ergänzt")

                End If

            Next

            Return Result

        End Function

        ''' <summary>
        ''' Erstellt ein Nachschlagewerk aus Ortsname → _LOC-XRefId.
        ''' </summary>
        ''' <remarks>
        ''' Beispiel:
        '''
        ''' <![CDATA[
        ''' 0 @P417@ _LOC
        ''' 1 NAME Dorste
        ''' ]]>
        '''
        ''' ergibt:
        '''
        ''' Dorste -> @P417@
        '''
        ''' Bei mehrfach vorhandenen Ortsdefinitionen wird die erste
        ''' gefundene Definition verwendet.
        ''' </remarks>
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
