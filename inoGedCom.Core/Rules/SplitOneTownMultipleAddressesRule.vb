Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Interfaces

Namespace Rules

    ''' <summary>
    ''' Teilt RESI-Einträge eines Ortes in mehrere RESI-Einträge auf,
    ''' wenn der zugehörige PlaceMapping-Eintrag
    ''' SplitOneTownMultipleAddresses = True besitzt.
    ''' </summary>
    '''
    ''' <remarks>
    ''' Beispiel:
    '''
    ''' 1 RESI
    ''' 2 PLAC Lerbach, Marktstr. 1, Dorfplatz 4
    '''
    ''' wird zu
    '''
    ''' 1 RESI
    ''' 2 PLAC Lerbach
    ''' 2 ADDR Marktstr. 1
    '''
    ''' 1 RESI
    ''' 2 PLAC Lerbach
    ''' 2 ADDR Dorfplatz 4
    '''
    ''' Vorhandene _LOC-Knoten werden in jeden erzeugten
    ''' RESI-Knoten übernommen.
    '''
    ''' Die Regel wird nur angewendet, wenn für den Ort ein
    ''' PlaceMapping mit SplitOneTownMultipleAddresses=True
    ''' vorhanden ist.
    ''' </remarks>
    Public Class SplitOneTownMultipleAddressesRule
        Inherits RuleBase

        Public ReadOnly Property Name As String
            Get
                Return "Ein Ort / mehrere Adressen"
            End Get
        End Property

        Public ReadOnly Property Description As String
            Get
                Return "Teilt RESI-Einträge mit mehreren Adressen in mehrere RESI-Knoten auf."
            End Get
        End Property

        Public Overrides Function Apply(
            context As RuleContext
        ) As RuleResult

            Dim result As New RuleResult()

            If context Is Nothing OrElse context.Document Is Nothing Then
                Return result
            End If

            Dim residences = context.Walker.
                FindNodes(context.Document, "RESI").
                ToList()

            For Each resi In residences

                Dim placNode = resi.FindFirstChild("PLAC")

                If placNode Is Nothing Then
                    Continue For
                End If

                If String.IsNullOrWhiteSpace(placNode.Value) Then
                    Continue For
                End If

                Dim parts = placNode.Value.
                    Split(","c).
                    Select(Function(x) x.Trim()).
                    Where(Function(x) Not String.IsNullOrWhiteSpace(x)).
                    ToList()

                ' Ort + mindestens zwei Adressen
                If parts.Count < 3 Then
                    Continue For
                End If

                Dim town = parts(0).Trim()

                If context.PlaceMappings Is Nothing Then
                    Continue For
                End If

                Dim mapping = context.PlaceMappings.
                    FirstOrDefault(
                        Function(x)
                            Return String.Equals(
                                x.Variante,
                                placNode.Value,
                                StringComparison.OrdinalIgnoreCase
                            ) AndAlso
                            x.SplitOneTownMultipleAddresses
                        End Function)

                If mapping Is Nothing Then
                    Continue For
                End If

                Dim parent = resi.Parent

                If parent Is Nothing Then
                    Continue For
                End If

                Dim insertIndex =
                    parent.Children.IndexOf(resi)

                Dim locNodes =
                    resi.FindChildren("_LOC").
                    ToList()

                parent.Children.Remove(resi)

                For Each address As String In parts.Skip(1)

                    Dim newResi As New GedcomNode With {
                        .Level = resi.Level,
                        .Tag = "RESI"
                    }

                    newResi.AddChild(
                        New GedcomNode With {
                            .Level = placNode.Level,
                            .Tag = "PLAC",
                            .Value = town
                        })

                    newResi.AddChild(
                        New GedcomNode With {
                            .Level = placNode.Level,
                            .Tag = "ADDR",
                            .Value = address.Trim
                        })

                    For Each locNode In locNodes

                        newResi.AddChild(
                            New GedcomNode With {
                                .Level = locNode.Level,
                                .Tag = locNode.Tag,
                                .Value = locNode.Value
                            })

                    Next

                    parent.Children.Insert(insertIndex, newResi)
                    newResi.Parent = parent

                    insertIndex += 1

                Next

                result.Changes += 1

                Dim record = resi.GetRootRecord()

                result.Messages.Add(
                    New RuleMessage With {
                        .RecordId = If(record?.XRefId, String.Empty),
                        .Message = $"RESI aufgeteilt: {town} ({parts.Count - 1} Adressen)"
                    })

            Next

            Return result

        End Function

    End Class

End Namespace