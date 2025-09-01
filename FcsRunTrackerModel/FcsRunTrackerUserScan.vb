Imports System.Threading

Public Class FcsRunTrackerUserScan

    Private mCurrentUser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    ' dgp rev 2020/1/27
    Private mFcsRunPathList As List(Of String) = New List(Of String)
    Public ReadOnly Property FcsRunPathList() As List(Of String)
        Get
            '            If mFcsRunPathList Is Nothing Then RunDatabaseLoad()
            Return mFcsRunPathList
        End Get
    End Property

    Private mFcsRunNameList As List(Of String) = New List(Of String)
    Public ReadOnly Property FcsRunNameList() As List(Of String)
        Get
            '            If mFcsRunPathList Is Nothing Then RunDatabaseLoad()
            Return mFcsRunNameList
        End Get
    End Property

    Private mIncludeExtendedFlag As Boolean = True
    Public Property IncludeExtendedFlag() As Boolean
        Get
            Return mIncludeExtendedFlag
        End Get
        Set(ByVal value As Boolean)
            mIncludeExtendedFlag = value
        End Set
    End Property

    Private mServerFcsRunScanRootList = Nothing
    Public ReadOnly Property ServerFcsRunScanRootList() As List(Of String)
        Get
            If mServerFcsRunScanRootList Is Nothing Then
                mServerFcsRunScanRootList = FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
                If IncludeExtendedFlag Then
                    For Each item In FcsRunConfigModel.FcsRunConfig.NciisServerFcsRunList
                        mServerFcsRunScanRootList.add(item)
                    Next
                End If
            End If
            Return mServerFcsRunScanRootList
        End Get
    End Property

    Public Event RunScanEvent(txt As String)
    Public Event RunScanDoneEvent(cnt As Integer)

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Public Sub LaunchUserScan()

        mScanThread = New Thread(New ThreadStart(AddressOf ScanUserRunPathList))
        mScanThread.Name = "FCS Upload"
        mScanThread.Start()

    End Sub

    ' dgp rev 2020/1/27
    Private Sub ScanUserRunPathList()

        mFcsRunPathList = New List(Of String)
        mFcsRunNameList = New List(Of String)
        For Each root In ServerFcsRunScanRootList
            Try
                If (System.IO.Directory.Exists(root)) Then
                    Dim user = System.IO.Path.Combine(root, CurrentUser)
                    If System.IO.Directory.Exists(user) Then
                        For Each run In System.IO.Directory.GetDirectories(user)
                            ' dgp rev 2020/1/13 skip empty runs
                            If Not System.IO.Directory.GetFiles(run).Count = 0 Then
                                Dim name = System.IO.Path.GetFileNameWithoutExtension(run)
                                If Not FcsRunNameList.Contains(name) Then
                                    mFcsRunNameList.Add(name)
                                    mFcsRunPathList.Add(run)
                                    RaiseEvent RunScanEvent(name)
                                End If
                            End If
                        Next
                    End If
                End If
            Catch ex As Exception
            End Try
        Next
        RaiseEvent RunScanDoneEvent(mFcsRunPathList.Count)

    End Sub

End Class
