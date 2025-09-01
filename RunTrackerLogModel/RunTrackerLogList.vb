Public Class RunTrackerLogList

    Private mRunTrackerList As List(Of RunTrackerLogInfo)
    Public Property RunTrackerList() As List(Of RunTrackerLogInfo)
        Get
            Return mRunTrackerList
        End Get
        Set(ByVal value As List(Of RunTrackerLogInfo))
            mRunTrackerList = value
        End Set
    End Property

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Class RunNumComparerX

        Implements IComparer

        Public Function Compare(ByVal x As Object, ByVal y As Object) As Integer Implements IComparer.Compare
            Return New CaseInsensitiveComparer().Compare(
                         CType(y, RunTrackerLogInfo).ReserveRunNum, CType(x, RunTrackerLogInfo).ReserveRunNum)
        End Function

    End Class

    Private Sub LoadList()

        mRunTrackerList = New List(Of RunTrackerLogInfo)
        If System.IO.File.Exists(RunTrackerSpecs.RemoteDatabase) Then
            Try
                Dim Reserves = XElement.Load(RunTrackerSpecs.RemoteDatabase)
                Dim found = From info In Reserves.Elements
                            Where info.Name.ToString = CurrentUser
                If Not found.Count = 0 Then
                    For Each item In found
                        Dim info = New RunTrackerLogInfo(item.Attribute("Reserve").Value, item.Attribute("Date").Value, item.Attribute("Machine").Value)
                        mRunTrackerList.Add(info)
                    Next
                End If
            Catch ex As Exception

            End Try
        End If
        mRunTrackerList.Sort(New RunNumComparer)

    End Sub

    Public Sub New(user As String)

        mCurrentUser = user
        LoadList()

    End Sub

End Class

Friend Class RunNumComparer
    Implements IComparer(Of RunTrackerLogInfo)

    Public Function Compare(x As RunTrackerLogInfo, y As RunTrackerLogInfo) As Integer Implements IComparer(Of RunTrackerLogInfo).Compare
        Return New CaseInsensitiveComparer().Compare(
                         y.ReserveRunNum, x.ReserveRunNum)
    End Function
End Class
