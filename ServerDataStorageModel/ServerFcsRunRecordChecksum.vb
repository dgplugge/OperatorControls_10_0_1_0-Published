Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class ServerFcsRunRecordChecksum

    Private mFcsRunRecordChecksumInfoList = Nothing
    Public ReadOnly Property FcsRunRecordChecksumInfoList() As List(Of FcsRunRecordChecksumInfo)
        Get
            Return mFcsRunRecordChecksumInfoList
        End Get
    End Property

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Event PathInsertedEvent(path As String)
    Public Event RecordDoneEvent(cnt As Integer)
    Public Sub RecordChecksumList()

        For Each item In FcsRunRecordChecksumInfoList
            RaiseEvent PathInsertedEvent(item.ChecksumFull)
            Try
                Dim info = LocalServerFcsRunInfoTableAdapter.UpdateQueryChecksum(Computer, item.FcsRunPath, item.ChecksumRetro, item.ChecksumQuick, item.ChecksumFull)
            Catch ex As Exception

            End Try
        Next
        RaiseEvent RecordDoneEvent(FcsRunRecordChecksumInfoList.Count)

    End Sub

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchRecordChecksumList()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RecordChecksumList))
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

    Public Sub New(lst As List(Of FcsRunRecordChecksumInfo))

        mFcsRunRecordChecksumInfoList = lst

    End Sub

End Class
