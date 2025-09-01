Public Class ClearRunDB

    Private mFcsUploadLogTableAdapter = Nothing
    Public ReadOnly Property FcsUploadLogTableAdapter() As ClearRunDataSetTableAdapters.FcsUploadLogTableAdapter
        Get
            If mFcsUploadLogTableAdapter Is Nothing Then mFcsUploadLogTableAdapter = New ClearRunDataSetTableAdapters.FcsUploadLogTableAdapter
            Return mFcsUploadLogTableAdapter
        End Get
    End Property

    Private mFullFcsRunsTableTableAdapter = Nothing
    Public ReadOnly Property FullFcsRunsTableTableAdapter() As ClearRunDataSetTableAdapters.FullFcsRunsTableTableAdapter
        Get
            If mFullFcsRunsTableTableAdapter Is Nothing Then mFullFcsRunsTableTableAdapter = New ClearRunDataSetTableAdapters.FullFcsRunsTableTableAdapter
            Return mFullFcsRunsTableTableAdapter
        End Get
    End Property

    Private mFullUserRunName As String
    Public ReadOnly Property FullUserRunName() As String
        Get
            Return mFullUserRunName
        End Get
    End Property

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mRXXXXX As String
    Public ReadOnly Property RXXXXX() As String
        Get
            Return mRXXXXX
        End Get
    End Property

    Private mFullClearRunList As List(Of String)
    Public Property FullClearRunList() As List(Of String)
        Get
            Return mFullClearRunList
        End Get
        Set(ByVal value As List(Of String))
            mFullClearRunList = value
        End Set
    End Property


    Public Sub GetRunList()

        mFullClearRunList = New List(Of String)
        mRunInfoList = (From row In FullFcsRunsTableTableAdapter.GetData Where System.IO.Path.GetFileNameWithoutExtension(row.FcsRunPath) = FullUserRunName).ToList

        If Not mRunInfoList.Count = 0 Then
            mUsername = mRunInfoList(0).FcsUser
            mRXXXXX = mRunInfoList(0).RunName
            Dim list1 = (From row In FullFcsRunsTableTableAdapter.GetDataByUserRun(Username, RXXXXX) Select row.FcsRunPath.Trim).ToList
            Dim list2 = (From row In FcsUploadLogTableAdapter.GetDataByUserRun(Username, RXXXXX) Select row.ServerPath.Trim).ToList
            mFullClearRunList = (list1.Union(list2).ToList).Distinct.ToList
        End If

        'mSortRunList = AllDBPathList.Where(
        '                            Function(x, RunNum) Long.TryParse(x.Substring(x.Length - 5), RunNum) And x.Substring(x.Length - 6, 1).ToLower.Equals("r") And
        '                            Not x.ToLower.Contains("reserved")).
        '                            OrderByDescending(Function(runname) runname.Substring(runname.Length - 5)).Take(10).
        '                            Select(Function(x) System.IO.Path.GetFileNameWithoutExtension(x)).ToList.Distinct.ToList


    End Sub

    Private mRunPathDeletedList As List(Of String)
    Public Property RunPathDeletedList() As List(Of String)
        Get
            Return mRunPathDeletedList
        End Get
        Set(ByVal value As List(Of String))
            mRunPathDeletedList = value
        End Set
    End Property

    Public Sub RemoveFromDatabase(distinctClearRunPathList As List(Of String))

        RunPathDeletedList = New List(Of String)
        For Each item In FullClearRunList
            If Not System.IO.Directory.Exists(item) Then
                RunPathDeletedList.Add(item)
            End If
        Next

    End Sub

    Public Sub RemoveFromDatabase(user As String, rxxxxx As String)

        RunPathDeletedList = New List(Of String)
        For Each item In FullClearRunList
            If Not System.IO.Directory.Exists(item) Then
                RunPathDeletedList.Add(item)
            End If
        Next

        Try
            FcsUploadLogTableAdapter.DeleteQueryByUserRxxxxx(user, rxxxxx)
            FullFcsRunsTableTableAdapter.DeleteQueryByUserRxxxxx(user, rxxxxx)
        Catch ex As Exception

        End Try

    End Sub


    Private mRunInfoList As List(Of ClearRunDataSet.FullFcsRunsTableRow)
    Public ReadOnly Property RunInfoList() As List(Of ClearRunDataSet.FullFcsRunsTableRow)
        Get
            If mRunInfoList Is Nothing Then GetRunList()
            Return mRunInfoList
        End Get
    End Property

    Public Sub New(full As String)

        mFullUserRunName = full

    End Sub

End Class
