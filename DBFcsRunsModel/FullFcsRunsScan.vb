Public Class FullFcsRunsScan

    Private mReservedPathList As List(Of String)
    Public ReadOnly Property ReservedPathList() As List(Of String)
        Get
            Return mReservedPathList
        End Get
    End Property

    Private mFcsRunRootPaths As DBAccessModel.DBFcsRunPaths
    Public Property FcsRunRootPaths() As DBAccessModel.DBFcsRunPaths
        Get
            Return mFcsRunRootPaths
        End Get
        Set(ByVal value As DBAccessModel.DBFcsRunPaths)
            mFcsRunRootPaths = value
        End Set
    End Property

    Public Sub New()



    End Sub

    Private mFullFcsRunsTable As DBTableClasses.FullFcsRunsTable
    Public Property FullFcsRunsTable() As DBTableClasses.FullFcsRunsTable
        Get
            Return mFullFcsRunsTable
        End Get
        Set(ByVal value As DBTableClasses.FullFcsRunsTable)
            mFullFcsRunsTable = value
        End Set
    End Property

    Private mDBFullFcsRunsTable As DBAccessModel.DBFullFcsRunsTable
    Public Property DBFullFcsRunsTable() As DBAccessModel.DBFullFcsRunsTable
        Get
            Return mDBFullFcsRunsTable
        End Get
        Set(ByVal value As DBAccessModel.DBFullFcsRunsTable)
            mDBFullFcsRunsTable = value
        End Set
    End Property

    Private mFcsRunRootList = Nothing
    Public ReadOnly Property FcsRunRootList() As List(Of String)
        Get
            If mFcsRunRootList Is Nothing Then mFcsRunRootList = FcsRunRootPaths.PathList
            Return mFcsRunRootList
        End Get
    End Property

    Public Sub ResetFullRootList()

        mFcsRunRootList = FcsRunRootPaths.PathList

    End Sub

    Public Function SetSingleRoot(path As String) As Boolean

        SetSingleRoot = False
        If System.IO.Directory.Exists(path) Then
            Try
                SetSingleRoot = True
                mFcsRunRootList = New List(Of String)
                mFcsRunRootList.add(path)
            Catch ex As Exception
                SetSingleRoot = False
            End Try
        End If

    End Function

    Private mDBInsertFlag As Boolean = False
    Public Property DBInsertFlag() As Boolean
        Get
            Return mDBInsertFlag
        End Get
        Set(ByVal value As Boolean)
            mDBInsertFlag = value
        End Set
    End Property

    Public Event ReserveFoundEvent(path As String)
    Public Event ReserveScanDoneEvent(cnt As Integer)

    Private mResultsList As List(Of String)
    Public ReadOnly Property ResultsList() As List(Of String)
        Get
            Return mResultsList
        End Get
    End Property

    Private mFcsRunScanThread As Threading.Thread
    Public ReadOnly Property FcsRunScanThread As Threading.Thread
        Get
            Return mFcsRunScanThread
        End Get
    End Property

    Private mDeepScanFlag As Boolean = False
    Public Property DeepScanFlag() As Boolean
        Get
            Return mDeepScanFlag
        End Get
        Set(ByVal value As Boolean)
            mDeepScanFlag = value
        End Set
    End Property

    ' dgp rev 8/31/2010 
    Public Sub LaunchScanFcsRuns()

        If DeepScanFlag Then
            mFcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf DBDeepScanAllFcsRuns))
        Else
            mFcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf DBScanAllFcsRuns))
        End If
        mFcsRunScanThread.Name = "Reserve Scanner"
        mFcsRunScanThread.Start()

    End Sub

    Private Sub ResursiveDeepScan(path As String)

        If System.IO.Directory.GetDirectories(path).Count = 0 Then
            If Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                If System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
                    RaiseEvent ReserveFoundEvent(path)
                    mResultsList.Add(path)
                End If
            End If
        Else
            For Each item In System.IO.Directory.GetDirectories(path)
                ResursiveDeepScan(item)
            Next
        End If

    End Sub

    Public Sub DBDeepScanAllFcsRuns()

        mResultsList = New List(Of String)

        For Each root In FcsRunRootList
            ResursiveDeepScan(root)
        Next

        RaiseEvent ReserveScanDoneEvent(mResultsList.Count)

    End Sub


    Public Sub DBScanAllFcsRuns()

        mResultsList = New List(Of String)
        mReservedPathList = New List(Of String)
        FcsRunRootPaths = New DBAccessModel.DBFcsRunPaths
        DBFullFcsRunsTable = New DBAccessModel.DBFullFcsRunsTable
        DBFullFcsRunsTable.InitialDBConnect()

        For Each root In FcsRunRootList
            For Each user In System.IO.Directory.GetDirectories(root)
                Try
                    For Each run In System.IO.Directory.GetDirectories(user)
                        Try
                            FullFcsRunsTable = New DBTableClasses.FullFcsRunsTable(run)
                            If Not System.IO.Directory.GetFiles(run).Count = 0 Then
                                RaiseEvent ReserveFoundEvent(run)
                                mResultsList.Add(run)
                                If DBInsertFlag Then DBFullFcsRunsTable.InsertUserPath(FullFcsRunsTable)
                            End If

                        Catch ex As Exception

                        End Try
                    Next
                Catch ex As Exception

                End Try
            Next
        Next

        DBFullFcsRunsTable.FinalDBDisconnect()
        RaiseEvent ReserveScanDoneEvent(mResultsList.Count)

    End Sub

    Private mCurrentServerRoot As String
    Public Property CurrentServerRoot As String
        Get
            Return mCurrentServerRoot
        End Get
        Set(value As String)
            mCurrentServerRoot = value
        End Set
    End Property

End Class
