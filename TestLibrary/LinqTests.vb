Imports Microsoft.VisualBasic.Devices

Public Class LinqTests

    Private mList1 As List(Of UNCPathModel.UNCDivaInfo)
    Public Property List1() As List(Of UNCPathModel.UNCDivaInfo)
        Get
            Return mList1
        End Get
        Set(ByVal value As List(Of UNCPathModel.UNCDivaInfo))
            mList1 = value
        End Set
    End Property

    Private mList2 As List(Of UNCPathModel.UNCDivaInfo)
    Public Property List2() As List(Of UNCPathModel.UNCDivaInfo)
        Get
            Return mList2
        End Get
        Set(ByVal value As List(Of UNCPathModel.UNCDivaInfo))
            mList2 = value
        End Set
    End Property

    Public Sub TestLinq1()

        List1 = New List(Of UNCPathModel.UNCDivaInfo)
        List1.Add(New UNCPathModel.UNCDivaInfo("\\AA\A"))
        List1.Add(New UNCPathModel.UNCDivaInfo("\\BB\B"))
        List1.Add(New UNCPathModel.UNCDivaInfo("\\CC\C"))

        List2 = New List(Of UNCPathModel.UNCDivaInfo)
        List2.Add(New UNCPathModel.UNCDivaInfo("\\AA\A"))
        List2.Add(New UNCPathModel.UNCDivaInfo("\\DD\D"))

        Dim missing = List1.Where(
            Function(p) Not List2.Any(Function(p2) p2.UNCPath = p.UNCPath)).ToList

        Dim info = missing.Count

    End Sub

End Class
