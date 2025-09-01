Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class ServerFcsRunRecordUser

    Private mUpdateFcsRunInfoList As List(Of FcsRunInfo.FcsUserInfo) = New List(Of FcsRunInfo.FcsUserInfo)
    Public Property UpdateFcsRunInfoList() As List(Of FcsRunInfo.FcsUserInfo)
        Get
            Return mUpdateFcsRunInfoList
        End Get
        Set(ByVal value As List(Of FcsRunInfo.FcsUserInfo))
            mUpdateFcsRunInfoList = value
        End Set
    End Property

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Event PathInsertedEvent(path As String)
    Public Event RecordDoneEvent(cnt As Integer)
    Public Sub RecordUserList()

        For Each item In UpdateFcsRunInfoList
            RaiseEvent PathInsertedEvent(item.FullRunPath)
            Try
                Dim info = LocalServerFcsRunInfoTableAdapter.UpdateQueryAssignUser(Computer, item.FullRunPath, item.NIHUser)
            Catch ex As Exception

            End Try
        Next
        RaiseEvent RecordDoneEvent(UpdateFcsRunInfoList.Count)

    End Sub

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchRecordUserList()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RecordUserList))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mLocalServerFcsRunInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerFcsRunInfoTableAdapter() As LocalServerFcsRunInfoTableAdapter
        Get
            If mLocalServerFcsRunInfoTableAdapter Is Nothing Then mLocalServerFcsRunInfoTableAdapter = New LocalServerFcsRunInfoTableAdapter
            Return mLocalServerFcsRunInfoTableAdapter
        End Get
    End Property

    Public Sub New(lst As List(Of FcsRunInfo.FcsUserInfo))

        mUpdateFcsRunInfoList = lst

    End Sub

End Class
