Public Class LocalServerFcsRunCalcChecksum

    Private mFcsRunCalcChecksumList = Nothing
    Public ReadOnly Property FcsRunCalcChecksumList() As List(Of String)
        Get
            Return mFcsRunCalcChecksumList
        End Get
    End Property

    Public Sub New()

        mFcsRunCalcChecksumList = New List(Of String)

    End Sub

    Public Sub New(lst As List(Of String))

        mFcsRunCalcChecksumList = lst

    End Sub

    Public Event FcsRunPathEvent(path As String)
    Public Event FcsRunProcessDoneEvent(cnt As Integer)

    Private FcsRunScanThread As Threading.Thread
    ' dgp rev 8/31/2010 

    Public Sub LaunchFcsRunCalcChecksumThread()

        FcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FcsRunCalcChecksumThread))
        FcsRunScanThread.Name = "Fcs Run Scanner"
        FcsRunScanThread.Start()

    End Sub

    Private mUpdateFcsRunChecksumList As List(Of FcsRunRecordChecksumInfo) = New List(Of FcsRunRecordChecksumInfo)
    Public Property UpdateFcsRunChecksumList() As List(Of FcsRunRecordChecksumInfo)
        Get
            Return mUpdateFcsRunChecksumList
        End Get
        Set(ByVal value As List(Of FcsRunRecordChecksumInfo))
            mUpdateFcsRunChecksumList = value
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

        UpdateFcsRunChecksumList = New List(Of FcsRunRecordChecksumInfo)
        For Each item In FcsRunCalcChecksumList
            RaiseEvent FcsRunPathEvent(item)
            FcsRunChecksumInfo = New FcsRunInfo.FcsRunInfo(item)
            UpdateFcsRunChecksumList.Add(New FcsRunRecordChecksumInfo(FcsRunChecksumInfo.FullRunPath, FcsRunChecksumInfo.RunRetroCheckSum, FcsRunChecksumInfo.RunQuickCheckSum, FcsRunChecksumInfo.RunFullCheckSum))
        Next
        RaiseEvent FcsRunProcessDoneEvent(UpdateFcsRunChecksumList.Count)

    End Sub

End Class
