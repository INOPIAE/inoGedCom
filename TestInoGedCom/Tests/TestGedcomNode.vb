
Imports NUnit.Framework
Imports inoGedCom.Core.Models

Namespace Models

        <TestFixture>
        Public Class TestGedcomNode

            <Test>
            Public Sub AddChild_Should_SetParent()

                Dim parent As New GedcomNode With {
                    .Tag = "INDI"
                }

                Dim child As New GedcomNode With {
                    .Tag = "NAME"
                }

            parent.AddChild(child)
            Assert.That(child.Parent, [Is].EqualTo(parent))

        End Sub

            <Test>
            Public Sub AddChild_Should_AddToChildren()

                Dim parent As New GedcomNode()

                Dim child As New GedcomNode()

                parent.AddChild(child)

            Assert.That(parent.Children.Count, [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub FindFirstChild_Should_Return_Node()

            Dim parent As New GedcomNode()

            parent.AddChild(New GedcomNode With {.Tag = "NAME"})

            parent.AddChild(New GedcomNode With {.Tag = "SEX"})

            Dim result = parent.FindFirstChild("SEX")

            Assert.That(result, [Is].Not.Null)

            Assert.That(result.Tag, [Is].EqualTo("SEX"))

        End Sub

        <Test>
        Public Sub FindFirstChild_Should_Return_Nothing()

            Dim parent As New GedcomNode()

            Dim result = parent.FindFirstChild("BIRT")

            Assert.That(result, [Is].Null)

        End Sub

        <Test>
        Public Sub FindChildren_Should_Return_All_Matches()

            Dim parent As New GedcomNode()

            parent.AddChild(New GedcomNode With {.Tag = "NAME"})

            parent.AddChild(New GedcomNode With {.Tag = "NAME"})

            parent.AddChild(New GedcomNode With {.Tag = "SEX"})

            Dim result = parent.FindChildren("NAME")

            Assert.That(result.Count, [Is].EqualTo(2))

        End Sub

        <Test>
        Public Sub FindChildren_Should_Ignore_Case()

            Dim parent As New GedcomNode()

            parent.AddChild(New GedcomNode With {.Tag = "Name"})

            Dim result = parent.FindChildren("NAME")

            Assert.That(result.Count, [Is].EqualTo(1))

        End Sub

        <Test>
        Public Sub ToString_Should_Return_Gedcom_Format()

            Dim node As New GedcomNode With {.Level = 2, .Tag = "SURN", .Value = "Hattorf"}

            Assert.That(node.ToString(), [Is].EqualTo("2 SURN Hattorf"))

        End Sub

        <Test>
        Public Sub GedcomTree_Should_Build_Correctly()

            Dim indi As New GedcomNode With {.Level = 0, .Tag = "INDI"}

            Dim name As New GedcomNode With {.Level = 1, .Tag = "NAME"}

            Dim givn As New GedcomNode With {.Level = 2, .Tag = "GIVN", .Value = "N."}

            Dim surn As New GedcomNode With {.Level = 2, .Tag = "SURN", .Value = "Hattorf geb."}

            indi.AddChild(name)

            name.AddChild(givn)
            name.AddChild(surn)

            Assert.That(indi.Children.Count, [Is].EqualTo(1))

            Assert.That(name.Children.Count, [Is].EqualTo(2))

            Assert.That(name.FindFirstChild("GIVN")?.Value, [Is].EqualTo("N."))

            Assert.That(name.FindFirstChild("SURN")?.Value, [Is].EqualTo("Hattorf geb."))

        End Sub



        <Test>
        Public Sub FindFirstChild_Should_Return_First_Match()

            Dim node As New GedcomNode()

            node.AddChild(New GedcomNode With {.Tag = "NAME", .Value = "Erster"})
            node.AddChild(New GedcomNode With {.Tag = "NAME", .Value = "Zweiter"})

            Dim result = node.FindFirstChild("NAME")

            Assert.That(result.Value, [Is].EqualTo("Erster"))

        End Sub

        <Test>
        Public Sub New_Node_Should_Have_Empty_Children_Collection()

            Dim node As New GedcomNode()

            Assert.That(node.Children, [Is].Not.Null)
            Assert.That(node.Children.Count, [Is].EqualTo(0))

        End Sub

    End Class

    End Namespace
