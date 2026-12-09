Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Rules
Imports inoGedCom.Core.Services

Namespace Rules

    ''' <summary>
    ''' Entfernt abschließende ",,," aus PLAC-Werten und ergänzt
    ''' fehlende _LOC-Referenzen anhand vorhandener Ortsdefinitionen.
    ''' </summary>
    ''' <remarks>
    ''' Beispiel:
    '''
    ''' <![CDATA[
    ''' 0 @P1103@ _LOC
    ''' 1 NAME Lerbach
    '''
    ''' 1 DEAT
    ''' 2 PLAC Lerbach,,,
    ''' ]]>
    '''
    ''' wird zu:
    '''
    ''' <![CDATA[
    ''' 1 DEAT
    ''' 2 PLAC Lerbach
    ''' 3 _LOC @P1103@
    ''' ]]>
    '''
    ''' Die Regel verarbeitet ausschließlich PLAC-Werte,
    ''' die exakt mit ",,," enden.
    ''' </remarks>
    Public Class PlaceCleanupRule
        Inherits RuleBase

        Public Overrides Function Apply(
            context As RuleContext
        ) As RuleResult

            Dim walker As New GedcomWalker()

            Dim placeDictionary =
                BuildLocationNameDictionary(
                    context.Document,
                    walker)

            For Each placNode In
                walker.FindNodes(
                    context.Document,
                    "PLAC")

                If String.IsNullOrWhiteSpace(
                    placNode.Value) Then

                    Continue For

                End If

                Dim originalValue =
                    placNode.Value.Trim()

                Dim normalizedValue =
                    originalValue

                Dim changedPlace As Boolean = False

                If originalValue.EndsWith(",,,") Then

                    normalizedValue =
                        originalValue.Substring(
                            0,
                            originalValue.Length - 3).Trim()

                    placNode.Value =
                        normalizedValue

                    changedPlace = True

                    AddChange()

                    Dim record =
                        placNode.GetRootRecord()

                    If record IsNot Nothing Then

                        AddMessage(
                            record,
                            $"PLAC '{originalValue}' → '{normalizedValue}' bereinigt")

                    End If

                End If

                Dim locNode =
                    placNode.FindFirstChild("_LOC")

                If locNode IsNot Nothing Then

                    Continue For

                End If

                If Not placeDictionary.ContainsKey(
                    normalizedValue) Then

                    Continue For

                End If

                Dim locId =
                    placeDictionary(normalizedValue)

                placNode.AddChild(
                    New GedcomNode With {
                        .Level = placNode.Level + 1,
                        .Tag = "_LOC",
                        .Value = locId
                    })

                AddChange()

                Dim rootRecord =
                    placNode.GetRootRecord()

                If rootRecord IsNot Nothing Then

                    AddMessage(
                        rootRecord,
                        $"_LOC {locId} für PLAC '{normalizedValue}' ergänzt")

                End If

            Next

            Return Result

        End Function

        ''' <summary>
        ''' Erstellt ein Nachschlagewerk aus Ortsname → _LOC-XRefId.
        ''' </summary>
        Private Function BuildLocationNameDictionary(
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

                Dim locId =
                    If(
                        locRecord.XRefId,
                        String.Empty).Trim()

                If String.IsNullOrWhiteSpace(
                    locId) Then

                    Continue For

                End If

                Dim nameNode =
                    locRecord.FindFirstChild("NAME")

                If nameNode Is Nothing Then

                    Continue For

                End If

                Dim locationName =
                    If(
                        nameNode.Value,
                        String.Empty).Trim()

                If String.IsNullOrWhiteSpace(
                    locationName) Then

                    Continue For

                End If

                If Not result.ContainsKey(
                    locationName) Then

                    result.Add(
                        locationName,
                        locId)

                End If

            Next

            Return result

        End Function

    End Class

End Namespace
