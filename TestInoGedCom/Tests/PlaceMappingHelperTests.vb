Imports inoGedCom.Core.Helpers
Imports inoGedCom.Core.Models
Imports NUnit.Framework

<TestFixture>
Public Class PlaceMappingHelperTests

    <Test>
    Public Sub Should_Return_True_For_Real_Correction()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                "0sterode",
                "Osterode")

        Assert.That(
            result,
            [Is].True)

    End Sub

    <Test>
    Public Sub Should_Return_True_For_Address_Correction()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                "Bad Lauterberg Hauptstraße 67",
                "Bad Lauterberg, Hauptstraße 67")

        Assert.That(
            result,
            [Is].True)

    End Sub

    <Test>
    Public Sub Should_Return_False_For_Empty_Correction()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                "Osterode",
                String.Empty)

        Assert.That(
            result,
            [Is].False)

    End Sub

    <Test>
    Public Sub Should_Return_False_For_Nothing_Correction()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                "Osterode",
                Nothing)

        Assert.That(
            result,
            [Is].False)

    End Sub

    <Test>
    Public Sub Should_Return_False_For_Whitespace_Correction()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                "Osterode",
                "   ")

        Assert.That(
            result,
            [Is].False)

    End Sub

    <Test>
    Public Sub Should_Return_False_For_Unchanged_Value()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                "Osterode",
                "Osterode")

        Assert.That(
            result,
            [Is].False)

    End Sub

    <Test>
    Public Sub Should_Return_False_For_Unchanged_Value_Ignoring_Case()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                "Osterode",
                "OSTERODE")

        Assert.That(
            result,
            [Is].False)

    End Sub

    <Test>
    Public Sub Should_Return_False_For_Nothing_Variante()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                Nothing,
                "Osterode")

        Assert.That(
            result,
            [Is].False)

    End Sub

    <Test>
    Public Sub Should_Return_False_For_Whitespace_Variante()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                "   ",
                "Osterode")

        Assert.That(
            result,
            [Is].False)

    End Sub

    <Test>
    Public Sub Should_Return_False_For_Both_Nothing()

        Dim result =
            PlaceMappingHelper.IsCorrectionRequired(
                Nothing,
                Nothing)

        Assert.That(
            result,
            [Is].False)

    End Sub

    <Test>
    Public Sub Should_Filter_Correctable_Mappings()

        Dim mappings As New List(Of PlaceMapping) From {
            New PlaceMapping With {
                .Variante = "0sterode",
                .Korrekturwert = "Osterode"
            },
            New PlaceMapping With {
                .Variante = "Osterode",
                .Korrekturwert = ""
            },
            New PlaceMapping With {
                .Variante = "Dorste",
                .Korrekturwert = "Dorste"
            },
            New PlaceMapping With {
                .Variante = "Förste",
                .Korrekturwert = Nothing
            }
        }

        Dim result =
            mappings.
            Where(
                Function(x)

                    Return PlaceMappingHelper.
                        IsCorrectionRequired(
                            x.Variante,
                            x.Korrekturwert)

                End Function).
            ToList()

        Assert.That(
            result.Count,
            [Is].EqualTo(1))

        Assert.That(
            result(0).Variante,
            [Is].EqualTo("0sterode"))

    End Sub


End Class
