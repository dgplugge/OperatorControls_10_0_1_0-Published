Public Class DeleteUserRunfromDatabase

    Public Sub New(user As String, run As String)

        mNihUser = user
        mRxxxxx = run
        mInitialCount = DetermineCount()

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

    Private Function DetermineCount() As Integer

        DetermineCount = FullFcsRunsTableTableAdapter.ScalarQueryByUserRun(NihUser, Rxxxxx) +
            FcsUploadLogTableAdapter.ScalarQueryByUserRun(NihUser, Rxxxxx)

    End Function

    Private mDeleteCount As Integer = 0
    Public ReadOnly Property DeleteCount() As Integer
        Get
            Return mDeleteCount
        End Get
    End Property


    Private mInitialCount As Integer
    Public ReadOnly Property InitialCount() As Integer
        Get
            Return mInitialCount
        End Get
    End Property

    Public Function DeleteDatabaseEntries() As Integer

        mDeleteCount = 0
        If Not FullFcsRunsTableTableAdapter.ScalarQueryByUserRun(NihUser, Rxxxxx) = 0 Then
            Dim pathlist = (From row In FullFcsRunsTableTableAdapter.GetDataByUserRun(NihUser, Rxxxxx)
                            Select row.FcsRunPath.Trim).ToList
            For Each item In pathlist
                If Not System.IO.Directory.Exists(item) Then
                    FullFcsRunsTableTableAdapter.DeleteQueryByUserRunPath(NihUser, Rxxxxx, item)
                    mDeleteCount += 1
                End If
            Next
        End If

        If Not FcsUploadLogTableAdapter.ScalarQueryByUserRun(NihUser, Rxxxxx) = 0 Then
            Dim pathlist = (From row In FcsUploadLogTableAdapter.GetDataByUserRun(NihUser, Rxxxxx)
                            Select row.ServerPath.Trim).ToList
            For Each item In pathlist
                If Not System.IO.Directory.Exists(item) Then
                    FcsUploadLogTableAdapter.DeleteQueryByUserRunPath(NihUser, Rxxxxx, item)
                    mDeleteCount += 1
                End If
            Next
        End If

        DeleteDatabaseEntries = mDeleteCount

    End Function

End Class
