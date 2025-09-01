Public Class LocalServerGatherFcsInfo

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
            RaiseEvent FcsRunPathEvent(item)
            CurrentModFcsRun = New FcsRunInfo.FcsRunInfo(item)
            UpdateFcsRunInfoList.Add(CurrentModFcsRun)
        Next
        RaiseEvent FcsRunProcessDoneEvent(UpdateFcsRunInfoList.Count)

    End Sub

End Class
