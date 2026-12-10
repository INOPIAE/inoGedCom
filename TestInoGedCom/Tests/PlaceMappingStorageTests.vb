Imports System.IO
Imports NUnit.Framework
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Services

<TestFixture>
Public Class PlaceMappingServiceTests

    Private Function CreateTempFile() As String
        Return Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.xml")
    End Function

    <Test>
    Public Sub SaveMappings_And_LoadMappings_RoundTrip()

        Dim fileName = CreateTempFile()

        Try

            Dim source As New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach",
                    .Korrekturwert = "Lerbach",
                    .Ersetzungswert = "@P123@",
                    .SplitResidence = True
                }
            }

            Dim service As New PlaceMappingService()

            service.SaveMappings(source, fileName)

            Dim loaded = service.LoadMappings(fileName)

            Assert.That(loaded.Count, [Is].EqualTo(1))

            Dim item = loaded(0)

            Assert.That(item.Variante, [Is].EqualTo("Lerbach"))
            Assert.That(item.Korrekturwert, [Is].EqualTo("Lerbach"))
            Assert.That(item.Ersetzungswert, [Is].EqualTo("@P123@"))
            Assert.That(item.SplitResidence, [Is].True)

        Finally

            If File.Exists(fileName) Then
                File.Delete(fileName)
            End If

        End Try

    End Sub

    <Test>
    Public Sub LoadMappings_FileNotFound_ReturnsEmptyList()

        Dim fileName = CreateTempFile()

        Dim service As New PlaceMappingService()

        Dim loaded = service.LoadMappings(fileName)

        Assert.That(loaded, [Is].Not.Null)
        Assert.That(loaded.Count, [Is].EqualTo(0))

    End Sub

    <Test>
    Public Sub SaveMappings_Preserves_Umlauts()

        Dim fileName = CreateTempFile()

        Try

            Dim source As New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Münchehof",
                    .Korrekturwert = "Münchehof",
                    .Ersetzungswert = "@P4711@",
                    .SplitResidence = True
                }
            }

            Dim service As New PlaceMappingService()

            service.SaveMappings(source, fileName)

            Dim loaded = service.LoadMappings(fileName)

            Assert.That(
                loaded(0).Variante,
                [Is].EqualTo("Münchehof"))

        Finally

            If File.Exists(fileName) Then
                File.Delete(fileName)
            End If

        End Try

    End Sub

    <Test>
    Public Sub MergeSaveMappings_Skips_Unedited_Mappings()

        Dim fileName = CreateTempFile()

        Try

            Dim mappings As New List(Of PlaceMapping) From {
                New PlaceMapping With {
                    .Variante = "Lerbach",
                    .Korrekturwert = "",
                    .Ersetzungswert = ""
                }
            }

            Dim service As New PlaceMappingService()

            service.MergeSaveMappings(mappings, fileName)

            Dim loaded = service.LoadMappings(fileName)

            Assert.That(loaded.Count, [Is].EqualTo(0))

        Finally

            If File.Exists(fileName) Then
                File.Delete(fileName)
            End If

        End Try

    End Sub

    <Test>
    Public Sub MergeSaveMappings_Preserves_Existing_Mapping()

        Dim fileName = CreateTempFile()

        Try

            Dim service As New PlaceMappingService()

            service.SaveMappings(
                New List(Of PlaceMapping) From {
                    New PlaceMapping With {
                        .Variante = "Lerbach",
                        .Korrekturwert = "Lerbach",
                        .Ersetzungswert = "@P123@",
                        .SplitResidence = True
                    }
                },
                fileName)

            service.MergeSaveMappings(
                New List(Of PlaceMapping) From {
                    New PlaceMapping With {
                        .Variante = "Lerbach"
                    },
                    New PlaceMapping With {
                        .Variante = "Dorste"
                    }
                },
                fileName)

            Dim loaded = service.LoadMappings(fileName)

            Assert.That(loaded.Count, [Is].EqualTo(1))

            Dim lerbach = loaded.Single(
                Function(x) x.Variante = "Lerbach")

            Assert.That(
                lerbach.Korrekturwert,
                [Is].EqualTo("Lerbach"))

            Assert.That(
                lerbach.Ersetzungswert,
                [Is].EqualTo("@P123@"))

            Assert.That(
                lerbach.SplitResidence,
                [Is].True)

        Finally

            If File.Exists(fileName) Then
                File.Delete(fileName)
            End If

        End Try

    End Sub

    <Test>
    Public Sub MergeSaveMappings_Updates_Existing_Mapping()

        Dim fileName = CreateTempFile()

        Try

            Dim service As New PlaceMappingService()

            service.SaveMappings(
                New List(Of PlaceMapping) From {
                    New PlaceMapping With {
                        .Variante = "Lerbach",
                        .Korrekturwert = "Alt"
                    }
                },
                fileName)

            service.MergeSaveMappings(
                New List(Of PlaceMapping) From {
                    New PlaceMapping With {
                        .Variante = "Lerbach",
                        .Korrekturwert = "Neu"
                    }
                },
                fileName)

            Dim loaded = service.LoadMappings(fileName)

            Assert.That(
                loaded.Single().Korrekturwert,
                [Is].EqualTo("Neu"))

        Finally

            If File.Exists(fileName) Then
                File.Delete(fileName)
            End If

        End Try

    End Sub

End Class
