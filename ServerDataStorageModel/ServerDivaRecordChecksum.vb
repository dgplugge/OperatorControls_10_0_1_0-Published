Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class ServerDivaRecordChecksum

    Private mDivaChecksumInfoList = Nothing
    Public ReadOnly Property DivaChecksumInfoList() As List(Of DivaRecordChecksumInfo)
        Get
            Return mDivaChecksumInfoList
        End Get
    End Property

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    'Private mMissingList = Nothing
    'Public ReadOnly Property MissingList() As List(Of String)
    '    Get
    '        If mMissingList Is Nothing Then
    '            '                mMissingList = DivaChecksumInfoList.Where(Function(p) Not DBDivaList.Any(Function(p2) p2.Trim = p.Trim)).ToList
    '        End If
    '        Return mMissingList
    '    End Get
    'End Property

    Public Event PathInsertedEvent(path As String)
    Public Event RecordDoneEvent(cnt As Integer)
    Public Sub RecordChecksumList()

        For Each item In DivaChecksumInfoList
            RaiseEvent PathInsertedEvent(item.Checksum)
            Try
                Dim info = LocalServerDivaInfoTableAdapter.UpdateQueryChecksum(Computer, item.DivaExperPath, item.ExperFileCnt, item.Checksum, item.ExperDiskSpace)
            Catch ex As Exception

            End Try
        Next
        RaiseEvent RecordDoneEvent(DivaChecksumInfoList.Count)

    End Sub

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchRecordChecksumList()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RecordChecksumList))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mLocalServerDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerDivaInfoTableAdapter() As LocalServerDivaInfoTableAdapter
        Get
            If mLocalServerDivaInfoTableAdapter Is Nothing Then mLocalServerDivaInfoTableAdapter = New LocalServerDivaInfoTableAdapter
            Return mLocalServerDivaInfoTableAdapter
        End Get
    End Property

    Public Sub New(lst As List(Of DivaRecordChecksumInfo))

        mDivaChecksumInfoList = lst

    End Sub

End Class
