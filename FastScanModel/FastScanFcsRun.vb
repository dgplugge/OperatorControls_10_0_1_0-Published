Public Class FastScanFcsRun

    Private mResultsList As List(Of FastScanDatabase.NameAndPathInfo)
    Public ReadOnly Property ResultsList() As List(Of FastScanDatabase.NameAndPathInfo)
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


    ' dgp rev 8/31/2010 
    Public Sub LaunchScanFcsRuns()

        mFcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanFcsRunsThread))
        mFcsRunScanThread.Name = "Reserve Scanner"
        mFcsRunScanThread.Start()

    End Sub

    Private mFastScanDatabaseAccess = Nothing
    Public ReadOnly Property FastScanDatabaseAccess() As FastScanDatabase.FastScanDatabaseAccess
        Get
            If mFastScanDatabaseAccess Is Nothing Then mFastScanDatabaseAccess = New FastScanDatabase.FastScanDatabaseAccess
            Return mFastScanDatabaseAccess
        End Get
    End Property

    Private mScanStopWatch As Stopwatch
    Public Property ScanStopWatch() As Stopwatch
        Get
            Return mScanStopWatch
        End Get
        Set(ByVal value As Stopwatch)
            mScanStopWatch = value
        End Set
    End Property

    Private mFullFcsRunsTable As DBTableClasses.FullFcsRunsTable
    Public Property FullFcsRunsTable() As DBTableClasses.FullFcsRunsTable
        Get
            Return mFullFcsRunsTable
        End Get
        Set(ByVal value As DBTableClasses.FullFcsRunsTable)
            mFullFcsRunsTable = value
        End Set
    End Property

    Public Event FcsRunScanFoundEvent(path As String)
    Public Event FcsRunScanDoneEvent(cnt As Integer)

    Public Sub UpdateDatabase()

        For Each item In RunMissingInfoList
            Try
                If System.IO.Directory.Exists(item.FullSpec) Then
                    FullFcsRunsTable = New DBTableClasses.FullFcsRunsTable(item.FullSpec)

                    FastScanDatabaseAccess.Insert(FullFcsRunsTable)

                End If

            Catch ex As Exception

            End Try
        Next


    End Sub

    Private mCutoffDate As DateTime = Now.AddDays(-3).Date
    Public ReadOnly Property CutoffDate() As DateTime
        Get
            Return mCutoffDate
        End Get
    End Property


    Public Class RunNameCompare
        Implements IEqualityComparer(Of FastScanDatabase.NameAndPathInfo)

        Public Function Equals(x As FastScanDatabase.NameAndPathInfo, y As FastScanDatabase.NameAndPathInfo) As Boolean Implements IEqualityComparer(Of FastScanDatabase.NameAndPathInfo).Equals
            Return String.Equals(x.RunName, y.RunName, StringComparison.OrdinalIgnoreCase)
        End Function

        Public Function GetHashCode(obj As FastScanDatabase.NameAndPathInfo) As Integer Implements IEqualityComparer(Of FastScanDatabase.NameAndPathInfo).GetHashCode
            Return obj.RunName.GetHashCode()
        End Function
    End Class

    Private mRunNameComparer As RunNameCompare = New RunNameCompare
    Public Property RunNameComparer() As RunNameCompare
        Get
            Return mRunNameComparer
        End Get
        Set(ByVal value As RunNameCompare)
            mRunNameComparer = value
        End Set
    End Property

    Private mRunMissingInfoList = Nothing
    Public ReadOnly Property RunMissingInfoList() As List(Of FastScanDatabase.NameAndPathInfo)
        Get
            If mRunMissingInfoList Is Nothing Then
                mRunMissingInfoList = ResultsList.Except(FastScanDatabaseAccess.FullFcsRunsTableRows, RunNameComparer).ToList
            End If
            Return mRunMissingInfoList
        End Get
    End Property


    Public Sub RecheckDatabase()

        FastScanDatabaseAccess.RecheckDatabase()

        mRunMissingInfoList = ResultsList.Except(FastScanDatabaseAccess.FullFcsRunsTableRows, RunNameComparer).ToList

    End Sub

    Public Sub New()



    End Sub

    Private mComputerName As String = Environment.MachineName
    Public ReadOnly Property ComputerName() As String
        Get
            Return mComputerName
        End Get
    End Property

    Private mScanRequiredFlag = Nothing
    Public ReadOnly Property ScanRequiredFlag() As Boolean
        Get
            If mScanRequiredFlag Is Nothing Then
                mScanRequiredFlag = (From row In FastScanDatabaseAccess.MaintenanceLogTableAdapter.GetData
                                     Where row.RoutineName.Trim = "Fast Fcs Scan" And
                                row.StartTimeStamp.Date = Today.Date).ToList.Count = 0
            End If
            Return mScanRequiredFlag
        End Get
    End Property

    Private mMaintenanceLog As SoftwareDatabase.MaintenanceLog
    Public Property MaintenanceLog() As SoftwareDatabase.MaintenanceLog
        Get
            Return mMaintenanceLog
        End Get
        Set(value As SoftwareDatabase.MaintenanceLog)
            mMaintenanceLog = value
        End Set
    End Property


    Public Sub ScanFcsRunsThread()

        ScanStopWatch = New Stopwatch
        ScanStopWatch.Start()

        MaintenanceLog = New SoftwareDatabase.MaintenanceLog("Fast Fcs Scan", SoftwarePackages.VerInfo.AssemblyFullInfo)

        mResultsList = New List(Of FastScanDatabase.NameAndPathInfo)
        For Each root In FastScanDatabaseAccess.FcsRunRootList
            Try
                For Each user In System.IO.Directory.GetDirectories(root)
                    Try
                        If System.IO.Directory.GetLastWriteTime(user) > CutoffDate Then
                            For Each run In System.IO.Directory.GetDirectories(user)
                                Try
                                    If Not run.ToLower.Contains("reserved_") Then
                                        If System.IO.Directory.GetLastWriteTime(run) > CutoffDate Then
                                            'If Not System.IO.Directory.GetFiles(run).Count = 0 Then
                                            RaiseEvent FcsRunScanFoundEvent(run)
                                            mResultsList.Add(New FastScanDatabase.NameAndPathInfo(run))
                                            'End If
                                        End If
                                    End If
                                Catch ex As Exception

                                End Try
                            Next
                        End If
                    Catch ex As Exception

                    End Try
                Next
            Catch ex As Exception

            End Try
        Next

        FastScanDatabaseAccess.RecordRoutine(MaintenanceLog.OrmSoftwareUsage)

        ScanStopWatch.Stop()
        RaiseEvent FcsRunScanDoneEvent(mResultsList.Count)

    End Sub

    Public Sub LogScan()



    End Sub

End Class
