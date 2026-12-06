Imports inoGedCom.Core.Enums
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Parser
Imports inoGedCom.Core.Services
Imports NUnit.Framework


Namespace Tests

    Public Class GedcomVersionDetectorTests

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub Detect_Should_Return_V70()

            Dim document As New GedcomDocument()

            Dim head As New GedcomRecord With {
        .Tag = "HEAD"
    }

            Dim gedc As New GedcomNode With {
        .Level = 1,
        .Tag = "GEDC"
    }

            Dim vers As New GedcomNode With {
        .Level = 2,
        .Tag = "VERS",
        .Value = "7.0"
    }

            gedc.AddChild(vers)
            head.AddChild(gedc)

            document.Records.Add(head)

            Dim detector As New GedcomVersionDetector()

            Dim result =
        detector.Detect(document)

            Assert.That(
        result,
        [Is].EqualTo(GedcomVersion.V70))

        End Sub

        <Test>
        Public Sub Detect_Should_Return_V55()

            Dim document As New GedcomDocument()

            Dim head As New GedcomRecord With {
                .Tag = "HEAD"
            }

            Dim gedc As New GedcomNode With {
                .Tag = "GEDC"
            }

            gedc.AddChild(
                New GedcomNode With {
                    .Tag = "VERS",
                    .Value = "5.5"
                })

            head.AddChild(gedc)

            document.Records.Add(head)

            Dim detector As New GedcomVersionDetector()

            Assert.That(
                detector.Detect(document),
                [Is].EqualTo(GedcomVersion.V55))

        End Sub

        <Test>
        Public Sub Detect_Should_Return_V551()

            Dim document As New GedcomDocument()

            Dim head As New GedcomRecord With {
                .Tag = "HEAD"
            }

            Dim gedc As New GedcomNode With {
                .Tag = "GEDC"
            }

            gedc.AddChild(
                New GedcomNode With {
                    .Tag = "VERS",
                    .Value = "5.5.1"
                })

            head.AddChild(gedc)

            document.Records.Add(head)

            Dim detector As New GedcomVersionDetector()

            Assert.That(
                detector.Detect(document),
                [Is].EqualTo(GedcomVersion.V551))

        End Sub

        <Test>
        Public Sub Detect_Should_Return_Unknown()

            Dim document As New GedcomDocument()

            Dim detector As New GedcomVersionDetector()

            Assert.That(
                detector.Detect(document),
                [Is].EqualTo(GedcomVersion.Unknown))

        End Sub

        <Test>
        Public Sub Parser_Should_Set_Document_Version()

            Dim lines = {
                "0 HEAD",
                "1 GEDC",
                "2 VERS 7.0",
                "0 TRLR"
            }

            Dim parser As New Gedcom7Parser()

            Dim document =
                parser.Parse(lines)

            Assert.That(
                document.Version,
                [Is].EqualTo(GedcomVersion.V70))

        End Sub
    End Class

End Namespace
