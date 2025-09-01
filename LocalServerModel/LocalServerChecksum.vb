Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class LocalServerChecksum

    Private mFcsRunNullChecksumList = Nothing
    Public ReadOnly Property FcsRunNullChecksumList() As List(Of String)
        Get
            Return mFcsRunNullChecksumList
        End Get
    End Property

    Public Sub New()

        mFcsRunNullChecksumList = New List(Of String)

    End Sub

    Public Sub New(lst As List(Of String))

        mFcsRunNullChecksumList = lst

    End Sub

    Public Event FcsRunPathEvent(path As String)
    Public Event FcsRunProcessDoneEvent(cnt As Integer)

    Private FcsRunScanThread As Threading.Thread
    ' dgp rev 8/31/2010 

    Public Sub LaunchFcsRunCalcChecksumThread()

        AbortScanFlag = False

        FcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FcsRunCalcChecksumThread))
        FcsRunScanThread.Name = "Fcs Run Scanner"
        FcsRunScanThread.Start()

    End Sub

    Private mRecordChecksumFlag As Boolean = False
    Public ReadOnly Property RecordChecksumFlag() As Boolean
        Get
            Return mRecordChecksumFlag
        End Get
    End Property

    Private mFcsRunRecordChecksumInfoList As List(Of FcsRunRecordChecksumInfo) = New List(Of FcsRunRecordChecksumInfo)
    Public Property FcsRunRecordChecksumInfoList() As List(Of FcsRunRecordChecksumInfo)
        Get
            Return mFcsRunRecordChecksumInfoList
        End Get
        Set(ByVal value As List(Of FcsRunRecordChecksumInfo))
            mFcsRunRecordChecksumInfoList = value
        End Set
    End Property

    Private mFcsRunChecksumInfo As FcsRunInfo.FcsRunInfo
    Public Property FcsRunChecksumInfo() As FcsRunInfo.FcsRunInfo
        Get
            Return mFcsRunChecksumInfo
        End Get
        Set(ByVal value As FcsRunInfo.FcsRunInfo)
            mFcsRunChecksumInfo = value
        End Set
    End Property
    Public Sub FcsRunCalcChecksumThread()

        FcsRunRecordChecksumInfoList = New List(Of FcsRunRecordChecksumInfo)
        For Each item In FcsRunNullChecksumList
            If AbortScanFlag Then Exit For
            RaiseEvent FcsRunPathEvent(item)
            If System.IO.Directory.Exists(item) Then
                FcsRunChecksumInfo = New FcsRunInfo.FcsRunInfo(item)
                FcsRunRecordChecksumInfoList.Add(New FcsRunRecordChecksumInfo(FcsRunChecksumInfo.FullRunPath,
                                                                              FcsRunChecksumInfo.RunRetroCheckSum,
                                                                              FcsRunChecksumInfo.RunQuickCheckSum,
                                                                              FcsRunChecksumInfo.RunFullCheckSum))
            End If
        Next
        mRecordChecksumFlag = Not FcsRunRecordChecksumInfoList.Count = 0
        RaiseEvent FcsRunProcessDoneEvent(FcsRunRecordChecksumInfoList.Count)

    End Sub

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
            If AbortScanFlag Then Exit For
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

        AbortScanFlag = False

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

    Private mAbortScanFlag As Boolean = False
    Public Property AbortScanFlag() As Boolean
        Get
            Return mAbortScanFlag
        End Get
        Set(ByVal value As Boolean)
            mAbortScanFlag = value
        End Set
    End Property

End Class
