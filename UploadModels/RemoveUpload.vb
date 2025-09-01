Imports HelperClasses
Imports UploadDatabase

Public Class RemoveUpload

    Public Sub New(user As String)

        mUsername = user

    End Sub

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mFcsUploadLogTableAdapter = Nothing
    Public ReadOnly Property FcsUploadLogTableAdapter() As UploadDataSetTableAdapters.FcsUploadLogTableAdapter
        Get
            If mFcsUploadLogTableAdapter Is Nothing Then mFcsUploadLogTableAdapter = New UploadDataSetTableAdapters.FcsUploadLogTableAdapter
            Return mFcsUploadLogTableAdapter
        End Get
    End Property

    Private mRemoveServerList As List(Of String)
    Public Property RemoveServerList() As List(Of String)
        Get
            Return mRemoveServerList
        End Get
        Set(ByVal value As List(Of String))
            mRemoveServerList = value
        End Set
    End Property

    Private mRestoreReservedPath As String
    Public Property RestoreReservedPath As String
        Get
            Return mRestoreReservedPath
        End Get
        Set(value As String)
            mRestoreReservedPath = value
        End Set
    End Property

    Private mFullFcsRunTableAdapter = Nothing
    Public ReadOnly Property FullFcsRunTableAdapter() As UploadDatabase.UploadDataSetTableAdapters.FullFcsRunsTableTableAdapter
        Get
            If mFullFcsRunTableAdapter Is Nothing Then mFullFcsRunTableAdapter = New UploadDataSetTableAdapters.FullFcsRunsTableTableAdapter
            Return mFullFcsRunTableAdapter
        End Get
    End Property

    Private mFcsWatcherLogTableAdapter = Nothing
    Public ReadOnly Property FcsWatcherLogTableAdapter() As UploadDatabase.UploadDataSetTableAdapters.FcsWatcherLogTableAdapter
        Get
            If mFcsWatcherLogTableAdapter Is Nothing Then mFcsWatcherLogTableAdapter = New UploadDataSetTableAdapters.FcsWatcherLogTableAdapter
            Return mFcsWatcherLogTableAdapter
        End Get
    End Property

    Private mFcsRunsWatcherTableTableAdapter = Nothing
    Public ReadOnly Property FcsRunsWatcherTableTableAdapter() As UploadDatabase.UploadDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
        Get
            If mFcsRunsWatcherTableTableAdapter Is Nothing Then mFcsRunsWatcherTableTableAdapter = New UploadDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
            Return mFcsRunsWatcherTableTableAdapter
        End Get
    End Property

    Public Sub RemoveFromDatabase()

        Dim userrows = FcsUploadLogTableAdapter.GetDataByUserSorted(Username)
        Dim info = From row In userrows Select row.NihUser, row.Rxxxxx.FirstOrDefault
        Dim userrunrowws = FcsUploadLogTableAdapter.GetDataByUserSorted(Username)
        RemoveServerList = (From row In userrunrowws Select row.ServerPath.Trim).ToList
        RestoreReservedPath = (From row In userrunrowws Select row.ReservedPath.Trim).FirstOrDefault

        If RestoreReservedPath IsNot Nothing Then
            If MsgBox(String.Format("Restore Reserved {0}", RestoreReservedPath), MsgBoxStyle.YesNo) Then
                If Not RemoveServerList.Count = 0 Then
                    For Each item In RemoveServerList
                        If Utility.DeleteTree(item) Then
                            Try
                                FcsUploadLogTableAdapter.DeleteQueryServerPath(item)
                                FullFcsRunTableAdapter.DeleteQueryByPath(item)
                                FcsWatcherLogTableAdapter.DeleteQueryByPath(item)
                                FcsRunsWatcherTableTableAdapter.DeleteQueryByPath(item)
                            Catch ex As Exception

                            End Try
                        End If
                    Next
                End If
            End If
            Utility.Create_Tree(RestoreReservedPath)
        End If

    End Sub



End Class
