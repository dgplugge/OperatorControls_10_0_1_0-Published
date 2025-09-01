Public Class RunTrackerUserScan

    Public Sub New(user As String)

        mUsername = user

    End Sub

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mServerRoots As List(Of String)
    Public Property ServerRoots As List(Of String)
        Get
            Return mServerRoots
        End Get
        Set(value As List(Of String))
            mServerRoots = value
        End Set
    End Property

    Private mLastDateTime As DateTime
    Public Property LastDateTime() As DateTime
        Get
            Return mLastDateTime
        End Get
        Set(ByVal value As DateTime)
            mLastDateTime = value
        End Set
    End Property

    Public Event FcsUserScanFoundEvent(path As String)
    Public Event FcsUserScanDoneEvent(cnt As Integer)

    Private Shared ProcessThread As Threading.Thread
    Public Sub LaunchUserScan()

        '        AddHandler FcsUserScanFoundEvent, AddressOf FcsUserScanFoundEventHandler
        '        AddHandler FcsUserScanDoneEvent, AddressOf FcsUserScanDoneEventHandler
        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf UserScan))
        ProcessThread.Name = "UserScan"
        ProcessThread.Start()

    End Sub

    Private Sub FcsUserScanDoneEventHandler(cnt As Integer)



    End Sub


    Private Sub FcsUserScanFoundEventHandler(path As String)



    End Sub

    Private mCurrentUserRoot As String
    Public Property CurrentUserRoot() As String
        Get
            Return mCurrentUserRoot
        End Get
        Set(ByVal value As String)
            mCurrentUserRoot = value
        End Set
    End Property

    Private Sub ProcessList()

        mUserRunSpeclist = New List(Of String)
        For Each item In UserRunClassList
            mUserRunSpeclist.add(item.FcsRunPath)
        Next

    End Sub

    Private mUserRunSpeclist = Nothing
    Public ReadOnly Property UserRunSpecList() As List(Of String)
        Get
            If mUserRunSpeclist Is Nothing Then ProcessList()
            Return mUserRunSpeclist
        End Get
    End Property

    Private mUserRunClassList As List(Of DBTableClasses.FullFcsRunsTable)
    Public Property UserRunClassList() As List(Of DBTableClasses.FullFcsRunsTable)
        Get
            Return mUserRunClassList
        End Get
        Set(ByVal value As List(Of DBTableClasses.FullFcsRunsTable))
            mUserRunClassList = value
        End Set
    End Property

    Private mCurrentUserRun As DBTableClasses.FullFcsRunsTable
    Public Property CurrentUserRun() As DBTableClasses.FullFcsRunsTable
        Get
            Return mCurrentUserRun
        End Get
        Set(ByVal value As DBTableClasses.FullFcsRunsTable)
            mCurrentUserRun = value
        End Set
    End Property
    Private Sub UserScan()

        UserRunClassList = New List(Of DBTableClasses.FullFcsRunsTable)
        For Each root In ServerRoots
            CurrentUserRoot = System.IO.Path.Combine(root, Username)
            If System.IO.Directory.Exists(CurrentUserRoot) Then
                For Each run In System.IO.Directory.GetDirectories(CurrentUserRoot)
                    CurrentUserRun = New DBTableClasses.FullFcsRunsTable(run)
                    If CurrentUserRun.RunDate > LastDateTime Then
                        UserRunClassList.Add(CurrentUserRun)
                        RaiseEvent FcsUserScanFoundEvent(run)
                    End If
                Next
            End If
        Next
        UserRunClassList.Sort(New DBTableClasses.RunCompare)
        RaiseEvent FcsUserScanDoneEvent(UserRunClassList.Count)

    End Sub

End Class
