Imports System.IO
Imports inoGedCom.Core.Interfaces
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Services

Namespace Parser

    Public Class Gedcom7Parser
        Implements IGedcomParser

        Public Function Parse(
    lines As IEnumerable(Of String)
) As GedcomDocument

            Dim document As New GedcomDocument()

            Dim nodeStack As New Dictionary(Of Integer, GedcomNode)

            For Each line In lines

                If String.IsNullOrWhiteSpace(line) Then
                    Continue For
                End If

                Dim parts = line.Split(" "c)

                If parts.Length < 2 Then
                    Continue For
                End If

                Dim level As Integer

                If Not Integer.TryParse(parts(0), level) Then
                    Continue For
                End If

                ' Record-Zeile
                If level = 0 Then

                    Dim record As GedcomRecord

                    ' Variante:
                    ' 0 @I1@ INDI

                    If parts.Length >= 3 AndAlso parts(1).StartsWith("@") Then

                        record = New GedcomRecord With {
                            .Level = 0,
                            .XRefId = parts(1),
                            .Tag = parts(2)
                        }

                    Else

                        ' Variante:
                        ' 0 HEAD
                        ' 0 TRLR

                        record = New GedcomRecord With {
                            .Level = 0,
                            .Tag = parts(1)
                        }

                    End If

                    document.Records.Add(record)

                    nodeStack.Clear()
                    nodeStack(0) = record

                    Continue For

                End If

                Dim tag As String = parts(1)

                Dim value As String = ""

                If parts.Length > 2 Then
                    value = String.Join(" ", parts.Skip(2))
                End If

                Dim node As New GedcomNode With {
            .Level = level,
            .Tag = tag,
            .Value = value
        }

                If nodeStack.ContainsKey(level - 1) Then

                    nodeStack(level - 1).AddChild(node)

                End If

                nodeStack(level) = node

                ' Tiefere Ebenen entfernen
                Dim keysToRemove =
            nodeStack.Keys.
                Where(Function(k) k > level).
                ToList()

                For Each key In keysToRemove
                    nodeStack.Remove(key)
                Next

            Next

            Dim detector As New GedcomVersionDetector()

            document.Version = detector.Detect(document)

            Return document

        End Function

        Public Function Load(
            fileName As String
        ) As GedcomDocument _
            Implements IGedcomParser.Load

            Dim lines =
                File.ReadAllLines(fileName)

            Return Parse(lines)

        End Function

    End Class

End Namespace