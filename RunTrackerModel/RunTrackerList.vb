Imports FcsRunConfigModel

Public Class RunTrackerList

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Private mRunTrackerInfoList As List(Of RunTrackerInfo)
    Public Property RunTrackerInfoList() As List(Of RunTrackerInfo)
        Get
            Return mRunTrackerInfoList
        End Get
        Set(ByVal value As List(Of RunTrackerInfo))
            mRunTrackerInfoList = value
        End Set
    End Property

    Private Sub ScanDuplicates()

        mDuplicateList = New List(Of String)
        mUniqueList = New List(Of String)
        For Each item In RunTrackerInfoList
            If mUniqueList.Contains(item.RunName) Then
                If Not mDuplicateList.Contains(item.RunName) Then
                    mDuplicateList.add(item.RunName)
                End If
            Else
                mUniqueList.Add(item.RunName)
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
    Private mRunTrackerInfo As RunTrackerModel.RunTrackerInfo
    Public Property RunTrackerInfo() As RunTrackerModel.RunTrackerInfo
        Get
            Return mRunTrackerInfo
        End Get
        Set(ByVal value As RunTrackerModel.RunTrackerInfo)
            mRunTrackerInfo = value
        End Set
    End Property

    ' dgp rev 12/6/2018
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

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ServerScan))
        mScanThread.Name = "StartBackup"

        mScanThread.Start()

    End Sub

    Public Sub ServerScan()

        For Each item In FcsRunConfig.ServerFcsRunList
            Try
                Dim path = System.IO.Path.Combine(item, CurrentUser)
                If (System.IO.Directory.Exists(path)) Then
                    For Each run In System.IO.Directory.GetDirectories(path)
                        Try
                            RaiseEvent ScanFcsRunsEvent(run)
                            RunTrackerInfo = New RunTrackerModel.RunTrackerInfo(run)
                            RunTrackerInfoList.Add(RunTrackerInfo)
                        Catch ex As Exception

                        End Try
                    Next

                End If

            Catch ex As Exception

            End Try
        Next

        RunTrackerInfoList.Sort(New RunNumComparer)
        RaiseEvent ScanFcsRunsDone()

    End Sub
    Public Sub New(user As String)

        mCurrentUser = user
        mRunTrackerInfoList = New List(Of RunTrackerInfo)

    End Sub

    Friend Class RunNumComparer
        Implements IComparer(Of RunTrackerInfo)

        Public Function Compare(x As RunTrackerInfo, y As RunTrackerInfo) As Integer Implements IComparer(Of RunTrackerInfo).Compare
            Return New CaseInsensitiveComparer().Compare(
                         y.RunNum, x.RunNum)
        End Function

    End Class

End Class
