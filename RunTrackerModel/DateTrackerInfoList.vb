Public Class DateTrackerInfoList

    Private mDateTrackerList As List(Of DateTrackerInfo)
    Public Property DateTrackerList() As List(Of DateTrackerInfo)
        Get
            Return mDateTrackerList
        End Get
        Set(ByVal value As List(Of DateTrackerInfo))
            mDateTrackerList = value
        End Set
    End Property

    Private Sub ScanDuplicates()

        mDuplicateList = New List(Of String)
        mUniqueList = New List(Of String)
        For Each item In DateTrackerList
            If mUniqueList.Contains(item.Rxxxxx) Then
                If Not mDuplicateList.Contains(item.Rxxxxx) Then
                    mDuplicateList.add(item.Rxxxxx)
                End If
            Else
                mUniqueList.Add(item.Rxxxxx)
            End If
        Next
        DuplicateList.Sort()
        UniqueList.Sort()

    End Sub

    Private mDuplicateList = Nothing
    Public ReadOnly Property DuplicateList() As List(Of String)
        Get
            If mDuplicateList Is Nothing Then ScanDuplicates()
            Return mDuplicateList
        End Get
    End Property

    Private mUniqueList = Nothing
    Public ReadOnly Property UniqueList() As List(Of String)
        Get
            If mUniqueList Is Nothing Then ScanDuplicates()
            Return mUniqueList
        End Get
    End Property

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Public Event ScanFcsRunsDone()
    Public Event ScanFcsRunsEvent(path As String)

    ' dgp rev 12/6/2018
    Public Sub LaunchScanFcsRunServers()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ServerRunScan))
        mScanThread.Name = "StartBackup"

        mScanThread.Start()

    End Sub

    Private mDateTrackerInfo As DateTrackerInfo
    Public Property DateTrackerInfo() As DateTrackerInfo
        Get
            Return mDateTrackerInfo
        End Get
        Set(ByVal value As DateTrackerInfo)
            mDateTrackerInfo = value
        End Set
    End Property
    Public Sub ServerRunScan()

        For Each runroot In ServerConfigLibrary.ServerPaths.ServerFcsRunList
            Try

                For Each user In System.IO.Directory.GetDirectories(runroot)
                    For Each run In System.IO.Directory.GetDirectories(user)
                        Try
                            RaiseEvent ScanFcsRunsEvent(run)
                            DateTrackerInfo = New RunTrackerModel.DateTrackerInfo(run)
                            DateTrackerList.Add(DateTrackerInfo)
                        Catch ex As Exception

                        End Try
                    Next
                Next

            Catch ex As Exception

            End Try
        Next

        DateTrackerList.Sort(New RunDateComparer)
        RaiseEvent ScanFcsRunsDone()


    End Sub

    Friend Class RunDateComparer
        Implements IComparer(Of DateTrackerInfo)

        Public Function Compare(x As DateTrackerInfo, y As DateTrackerInfo) As Integer Implements IComparer(Of DateTrackerInfo).Compare
            Return New CaseInsensitiveComparer().Compare(
                         y.RunDate, x.RunDate)
        End Function

    End Class

    Public Sub New()

        mDateTrackerList = New List(Of DateTrackerInfo)

    End Sub

End Class
