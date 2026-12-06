Imports inoGedCom.Core.Extensions
Imports inoGedCom.Core.Models
Imports NUnit.Framework

Namespace Tests

    Public Class GedcomNodeTraversalTests

        <SetUp>
        Public Sub Setup()
        End Sub


        <TestFixture>
        Public Class GedcomNodeTraversalTests

            <Test>
            Public Sub Descendants_Should_Return_All_Nodes()

                Dim root As New GedcomNode With {.Tag = "INDI"}

                Dim nameNode As New GedcomNode With {.Tag = "NAME"}

                Dim givnNode As New GedcomNode With {.Tag = "GIVN"}

                Dim surnNode As New GedcomNode With {.Tag = "SURN"}

                root.AddChild(nameNode)

                nameNode.AddChild(givnNode)
                nameNode.AddChild(surnNode)

                Dim descendants =
            root.Descendants().ToList()

                Assert.That(
            descendants.Count,
            [Is].EqualTo(3))

            End Sub

        End Class

        <Test>
        Public Sub DescendantsByTag_Should_Find_All_Surnames()

            Dim root As New GedcomNode()

            root.AddChild(
                New GedcomNode With {
                    .Tag = "SURN"
                })

            Dim nameNode As New GedcomNode()

            root.AddChild(nameNode)

            nameNode.AddChild(
                New GedcomNode With {
                    .Tag = "SURN"
                })

            Dim result =
                root.DescendantsByTag("SURN").ToList()

            Assert.That(
                result.Count,
                [Is].EqualTo(2))

        End Sub

    End Class

End Namespace
