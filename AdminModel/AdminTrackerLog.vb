Public Class AdminTrackerLog

    ' if Reserved, check if exists, if not exists verify run exists 
    ' if Actual Run, check if exists, if exists then add to full run tracker and delete from watcher

    Public Sub New(lst As List(Of String))

        mResultsList = lst

    End Sub

    Private mResultsList As List(Of String)
    Public ReadOnly Property ResultsList As List(Of String)
        Get
            Return mResultsList
        End Get
    End Property

    Private mTrackerInfo As RunTrackerModel.DateTrackerInfo
    Public Property TrackerInfo() As RunTrackerModel.DateTrackerInfo
        Get
            Return mTrackerInfo
        End Get
        Set(ByVal value As RunTrackerModel.DateTrackerInfo)
            mTrackerInfo = value
        End Set
    End Property

    Private mMissingReservedList As List(Of RunTrackerModel.DateTrackerInfo)
    Public Property MissingReservedList() As List(Of RunTrackerModel.DateTrackerInfo)
        Get
            Return mMissingReservedList
        End Get
        Set(ByVal value As List(Of RunTrackerModel.DateTrackerInfo))
            mMissingReservedList = value
        End Set
    End Property

    Private mRecordRunsList As List(Of RunTrackerModel.DateTrackerInfo)
    Public Property RecordRunsList() As List(Of RunTrackerModel.DateTrackerInfo)
        Get
            Return mRecordRunsList
        End Get
        Set(ByVal value As List(Of RunTrackerModel.DateTrackerInfo))
            mRecordRunsList = value
        End Set
    End Property

    Private mRunPairList As List(Of FcsRunTrackerModel.RunTrackerReservedActualRunPairing)
    Public Property RunPairList() As List(Of FcsRunTrackerModel.RunTrackerReservedActualRunPairing)
        Get
            Return mRunPairList
        End Get
        Set(ByVal value As List(Of FcsRunTrackerModel.RunTrackerReservedActualRunPairing))
            mRunPairList = value
        End Set
    End Property

    Private mRunPairs As FcsRunTrackerModel.RunTrackerReservedActualRunPairing
    Public Property RunPairs() As FcsRunTrackerModel.RunTrackerReservedActualRunPairing
        Get
            Return mRunPairs
        End Get
        Set(ByVal value As FcsRunTrackerModel.RunTrackerReservedActualRunPairing)
            mRunPairs = value
        End Set
    End Property

    Public Sub FindUserRun()

        RunPairList = New List(Of FcsRunTrackerModel.RunTrackerReservedActualRunPairing)
        For Each res In MissingReservedList
            '            If RecordRunsList.Find(Function(p As RunTrackerModel.DateTrackerInfo) p.NciUser = item.NciUser And p.RunNum = item.RunNum) Is Nothing Then mReservedToRun.Add(item.FullSpec)
            Dim run = RecordRunsList.Find(Function(p As RunTrackerModel.DateTrackerInfo) p.NciUser = res.NciUser And p.RunNum = res.RunNum)
            RunPairList.Add(New FcsRunTrackerModel.RunTrackerReservedActualRunPairing(run, res))
        Next

    End Sub

    Private mReservedToRun As List(Of String)
    Public ReadOnly Property ReservedToRun() As List(Of String)
        Get
            Return mReservedToRun
        End Get
    End Property

    Private mReservesToRemove As List(Of String)
    Public ReadOnly Property ReservesToRemove() As List(Of String)
        Get
            Return mReservesToRemove
        End Get
    End Property

    Private Sub FindMatches()

        mReservedToRun = New List(Of String)
        mReservesToRemove = New List(Of String)

        For Each match In RunPairList
            If match.ValidMatchFlag Then
                mReservedToRun.Add(match.RunInfo.FullSpec)
                mReservesToRemove.Add(match.ReserveInfo.FullSpec)
            End If
        Next

    End Sub

    Public Sub ProcessList()

        MissingReservedList = New List(Of RunTrackerModel.DateTrackerInfo)
        RecordRunsList = New List(Of RunTrackerModel.DateTrackerInfo)
        For Each item In ResultsList
            TrackerInfo = New RunTrackerModel.DateTrackerInfo(item)
            If TrackerInfo.ReservedFlag Then
                If Not System.IO.Directory.Exists(item) Then
                    MissingReservedList.Add(TrackerInfo)
                End If
            Else
                If System.IO.Directory.Exists(item) Then
                    RecordRunsList.Add(TrackerInfo)
                End If
            End If
        Next

        FindUserRun()

        FindMatches()

    End Sub

End Class
