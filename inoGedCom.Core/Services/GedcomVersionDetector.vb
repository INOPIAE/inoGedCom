Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models

Namespace Services

    Public Class GedcomVersionDetector

        Public Function Detect(
            document As GedcomDocument
        ) As GedcomVersion

            Dim head =
                document.Records.
                FirstOrDefault(Function(r)
                                   Return String.Equals(
                                       r.Tag,
                                       "HEAD",
                                       StringComparison.OrdinalIgnoreCase)
                               End Function)

            If head Is Nothing Then
                Return GedcomVersion.Unknown
            End If

            Dim gedc =
                head.FindFirstChild("GEDC")

            If gedc Is Nothing Then
                Return GedcomVersion.Unknown
            End If

            Dim vers =
                gedc.FindFirstChild("VERS")

            If vers Is Nothing Then
                Return GedcomVersion.Unknown
            End If

            Select Case vers.Value.Trim()

                Case "7.0"
                    Return GedcomVersion.V70

                Case "5.5"
                    Return GedcomVersion.V55

                Case "5.5.1"
                    Return GedcomVersion.V551

                Case Else
                    Return GedcomVersion.Unknown

            End Select

        End Function

    End Class

End Namespace
