Public Class DatabaseServerPathList

    Public Sub New(user As String, run As String)

        mNihUser = user
        mRxxxxx = run

    End Sub

    Private mNihUser = Nothing
    Public ReadOnly Property NihUser() As String
        Get
            Return mNihUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property


    Private Sub RetrieveServerPathList()

        mServerPathList = New List(Of String)

        If Not FullFcsRunsTableTableAdapter.ScalarQueryByUserRun(NihUser, Rxxxxx) = 0 Then
            Dim pathlist = (From row In FullFcsRunsTableTableAdapter.GetDataByUserRun(NihUser, Rxxxxx)
                            Select row.FcsRunPath.Trim).ToList
            For Each item In pathlist
                If System.IO.Directory.Exists(item) Then
                    If Not mServerPathList.contains(item) Then mServerPathList.add(item)
                End If
            Next
        End If

        If Not FcsUploadLogTableAdapter.ScalarQueryByUserRun(NihUser, Rxxxxx) = 0 Then
            Dim pathlist = (From row In FcsUploadLogTableAdapter.GetDataByUserRun(NihUser, Rxxxxx)
                            Select row.ServerPath.Trim).ToList
            For Each item In pathlist
                If System.IO.Directory.Exists(item) Then
                    If Not mServerPathList.contains(item) Then mServerPathList.add(item)
                End If
            Next
        End If

    End Sub

    Private mServerPathList = Nothing
    Public ReadOnly Property ServerPathList() As List(Of String)
        Get
            If mServerPathList Is Nothing Then RetrieveServerPathList()
            Return mServerPathList
        End Get
    End Property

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


End Class
