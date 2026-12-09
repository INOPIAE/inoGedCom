Imports NUnit.Framework
Imports inoGedCom.Core.Models
Imports inoGedCom.Core.Services

<TestFixture>
Public Class GedcomWalkerTests

    <Test>
    Public Sub Walk_Should_Return_All_Nodes()

        Dim doc As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        Dim nameNode As New GedcomNode With {
            .Tag = "NAME"
        }

        Dim surnNode As New GedcomNode With {
            .Tag = "SURN"
        }

        nameNode.AddChild(surnNode)
        indi.AddChild(nameNode)

        doc.Records.Add(indi)

        Dim walker As New GedcomWalker()

        Dim result =
            walker.Walk(doc).ToList()

        Assert.That(
            result.Count,
            [Is].EqualTo(3))

        Assert.That(result(0).Tag, [Is].EqualTo("INDI"))
        Assert.That(result(1).Tag, [Is].EqualTo("NAME"))
        Assert.That(result(2).Tag, [Is].EqualTo("SURN"))

    End Sub

    <Test>
    Public Sub FindNodes_Should_Find_All_Surnames()

        Dim doc As New GedcomDocument()

        Dim indi As New GedcomRecord With {
            .Tag = "INDI"
        }

        indi.AddChild(
            New GedcomNode With {
                .Tag = "SURN",
                .Value = "Müller"
            })

        indi.AddChild(
            New GedcomNode With {
                .Tag = "SURN",
                .Value = "Schmidt"
            })

        doc.Records.Add(indi)

        Dim walker As New GedcomWalker()

        Dim result =
            walker.FindNodes(
                doc,
                "SURN").
            ToList()

        Assert.That(
            result.Count,
            [Is].EqualTo(2))

    End Sub

    <Test>
    Public Sub FindRecords_Should_Find_All_Individuals()

        Dim doc As New GedcomDocument()

        doc.Records.Add(
            New GedcomRecord With {
                .Tag = "INDI"
            })

        doc.Records.Add(
            New GedcomRecord With {
                .Tag = "INDI"
            })

        doc.Records.Add(
            New GedcomRecord With {
                .Tag = "FAM"
            })

        Dim walker As New GedcomWalker()

        Dim result =
            walker.FindRecords(
                doc,
                "INDI").
            ToList()

        Assert.That(
            result.Count,
            [Is].EqualTo(2))

    End Sub

    <Test>
    Public Sub FindFirstChild_Should_Be_Case_Insensitive()

        Dim node As New GedcomNode()

        node.AddChild(
            New GedcomNode With {
                .Tag = "NAME"
            })

        Dim result =
            node.FindFirstChild("name")

        Assert.That(
            result,
            [Is].Not.Null)

    End Sub

    <Test>
    Public Sub FindFirstChild_Should_Return_First_Match()

        Dim node As New GedcomNode()

        Dim first As New GedcomNode With {
            .Tag = "NOTE"
        }

        Dim second As New GedcomNode With {
            .Tag = "NOTE"
        }

        node.AddChild(first)
        node.AddChild(second)

        Dim result =
            node.FindFirstChild("NOTE")

        Assert.That(
            result,
            [Is].SameAs(first))

    End Sub

    <Test>
    Public Sub AddChild_Should_Set_Parent()

        Dim parent As New GedcomNode With {
            .Tag = "RESI"
        }

        Dim child As New GedcomNode With {
            .Tag = "PLAC"
        }

        parent.AddChild(child)

        Assert.That(
            child.Parent,
            [Is].SameAs(parent))

    End Sub
End Class
