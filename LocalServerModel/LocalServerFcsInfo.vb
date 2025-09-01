Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class LocalServerFcsInfo

    Private mFcsRunPathList = Nothing
    Public ReadOnly Property FcsRunPathList() As List(Of String)
        Get
            Return mFcsRunPathList
        End Get
    End Property

    Public Sub New()

        mFcsRunPathList = New List(Of String)

    End Sub

    Public Sub New(lst As List(Of String))

        mFcsRunPathList = lst

    End Sub

    Public Event FcsRunPathEvent(path As String)
    Public Event FcsRunProcessDoneEvent(cnt As Integer)

    Private FcsRunScanThread As Threading.Thread
    ' dgp rev 8/31/2010 

    Public Sub LaunchFcsRunReaderThread()

        AbortScanFlag = False

        FcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FcsRunReaderThread))
        FcsRunScanThread.Name = "Fcs Run Scanner"
        FcsRunScanThread.Start()

    End Sub

    Private mUpdateFcsRunInfoList As List(Of FcsRunInfo.FcsRunInfo) = New List(Of FcsRunInfo.FcsRunInfo)
    Public Property UpdateFcsRunInfoList() As List(Of FcsRunInfo.FcsRunInfo)
        Get
            Return mUpdateFcsRunInfoList
        End Get
        Set(ByVal value As List(Of FcsRunInfo.FcsRunInfo))
            mUpdateFcsRunInfoList = value
        End Set
    End Property

    Private mCurrentModFcsRun As FcsRunInfo.FcsRunInfo
    Public Property CurrentModFcsRun() As FcsRunInfo.FcsRunInfo
        Get
            Return mCurrentModFcsRun
        End Get
        Set(ByVal value As FcsRunInfo.FcsRunInfo)
            mCurrentModFcsRun = value
        End Set
    End Property
    Public Sub FcsRunReaderThread()

        UpdateFcsRunInfoList = New List(Of FcsRunInfo.FcsRunInfo)
        For Each item In FcsRunPathList
            If AbortScanFlag Then Exit For
            RaiseEvent FcsRunPathEvent(item)
            CurrentModFcsRun = New FcsRunInfo.FcsRunInfo(item)
            UpdateFcsRunInfoList.Add(CurrentModFcsRun)
        Next
        RaiseEvent FcsRunProcessDoneEvent(UpdateFcsRunInfoList.Count)

    End Sub

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Event PathInsertedEvent(path As String)
    Public Event RecordDoneEvent(cnt As Integer)
    Public Sub RecordFcsRunInfoList()

        mSuccessList = New List(Of String)
        mErrorList = New List(Of String)
        For Each item In UpdateFcsRunInfoList
            If AbortScanFlag Then Exit For
            RaiseEvent PathInsertedEvent(item.FullRunPath)
            Try
                Dim info2 = item.RunDateTime
                Dim info = LocalServerFcsRunInfoTableAdapter.UpdateQueryFcsRunInfo(Computer, item.FullRunPath, item.FirstValidFcsRun.ValidFCSFlag,
                    item.Rxxxxx, item.RunNum, Not item.RunNum = -1,
                    item.RunMachine, item.RunDateTime, Format(item.RunDateTime, "yyyy"), Format(item.RunDateTime, "yyyyMMdd"), item.FcsFileInfoList.Count, item.ExperDiskSpace)
                mSuccessList.add(item.FullRunPath)
            Catch ex As Exception
                mErrorList.add(String.Format("{0} {1}", item.FullRunPath, ex.Message))
            End Try
        Next
        RaiseEvent RecordDoneEvent(SuccessList.Count)

    End Sub

    Public Sub LaunchRecordFcsRunInfoList()

        AbortScanFlag = False

        FcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RecordFcsRunInfoList))
        FcsRunScanThread.Name = "Fcs Run Scanner"
        FcsRunScanThread.Start()

    End Sub

    Private mSuccessList = Nothing
    Public ReadOnly Property SuccessList() As List(Of String)
        Get
            Return mSuccessList
        End Get
    End Property

    Private mErrorList = Nothing
    Public ReadOnly Property ErrorList() As List(Of String)
        Get
            Return mErrorList
        End Get
    End Property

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
