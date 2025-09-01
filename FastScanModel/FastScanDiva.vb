Public Class FastScanDiva

    Private mCurrentYear As String = Format(Now, "yyyy")
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Private mResultsList As List(Of String)
    Public ReadOnly Property ResultsList() As List(Of String)
        Get
            Return mResultsList
        End Get
    End Property

    Private mRunningFlag As Boolean
    Public ReadOnly Property RunningFlag() As Boolean
        Get
            Return mRunningFlag
        End Get
    End Property

    Private mDivaScanThread As Threading.Thread
    Public ReadOnly Property FcsRunScanThread As Threading.Thread
        Get
            Return mDivaScanThread
        End Get
    End Property

    Public Event DivaFoundEvent(path As String)
    Public Event DivaScanDoneEvent(cnt As Integer)

    Private mMissingList As List(Of String)
    Public ReadOnly Property MissingList() As List(Of String)
        Get
            Return mMissingList
        End Get
    End Property

    Private mFullDivaTable As DBTableClasses.FullDivaTable
    Public Property FullDivaTable() As DBTableClasses.FullDivaTable
        Get
            Return mFullDivaTable
        End Get
        Set(ByVal value As DBTableClasses.FullDivaTable)
            mFullDivaTable = value
        End Set
    End Property

    Public Sub CompareWithDatabase()

        Dim rows = FullDivaTableTableAdapter.GetDataByYear(CurrentYear)
        Dim FullFcsRunsTableRows = (From row In rows Select row.DivaPath).ToList
        mMissingList = ResultsList.Except(FullFcsRunsTableRows).ToList

    End Sub

    Public Sub UpdateDatabase()

        For Each item In MissingList
            Try
                FullDivaTable = New DBTableClasses.FullDivaTable(item)
                FullDivaTableTableAdapter.Insert(FullDivaTable.FcsUser, FullDivaTable.Rxxxxx,
                                             FullDivaTable.Cytometer, FullDivaTable.DivaYear,
                                             FullDivaTable.RunNumber, FullDivaTable.DivaYYYYMMDD,
                                             FullDivaTable.RunDate, FullDivaTable.DivaPath)

            Catch ex As Exception

            End Try
        Next


    End Sub

    Public Sub LaunchScanDiva()

        mDivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanDiva))
        mDivaScanThread.Name = "Quick Diva Scanner"
        mDivaScanThread.Start()

    End Sub

    Private mAbortFlag As Boolean = False
    Public Property AbortFlag() As Boolean
        Get
            Return mAbortFlag
        End Get
        Set(ByVal value As Boolean)
            mAbortFlag = value
        End Set
    End Property

    Private mDivaRootInfoTableAdapter = Nothing
    Public ReadOnly Property DivaRootInfoTableAdapter() As FastDivaScanDataSetTableAdapters.DivaRootInfoTableAdapter
        Get
            If mDivaRootInfoTableAdapter Is Nothing Then mDivaRootInfoTableAdapter = New FastDivaScanDataSetTableAdapters.DivaRootInfoTableAdapter
            Return mDivaRootInfoTableAdapter
        End Get
    End Property


    Private mFullDivaTableTableAdapter = Nothing
    Public ReadOnly Property FullDivaTableTableAdapter() As FastDivaScanDataSetTableAdapters.FullDivaTableTableAdapter
        Get
            If mFullDivaTableTableAdapter Is Nothing Then mFullDivaTableTableAdapter = New FastDivaScanDataSetTableAdapters.FullDivaTableTableAdapter
            Return mFullDivaTableTableAdapter
        End Get
    End Property

    Private mDivaRootList = Nothing
    Public ReadOnly Property DivaRootList() As List(Of String)
        Get
            If mDivaRootList Is Nothing Then
                Dim rows = DivaRootInfoTableAdapter.GetDataBySearchList
                mDivaRootList = (From row In rows Select row.DivaRootPath).ToList
            End If
            Return mDivaRootList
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

    Public Sub ScanDiva()

        ScanStopWatch = New Stopwatch
        ScanStopWatch.Start()
        mRunningFlag = True
        mResultsList = New List(Of String)

        For Each root In DivaRootList
            For Each cyto In System.IO.Directory.GetDirectories(root.Trim)
                For Each DivaYear In System.IO.Directory.GetDirectories(cyto)
                    If System.IO.Path.GetFileNameWithoutExtension(DivaYear) = CurrentYear Then
                        For Each DivaDate In System.IO.Directory.GetDirectories(DivaYear)
                            For Each DivaUser In System.IO.Directory.GetDirectories(DivaDate)
                                For Each DivaRun In System.IO.Directory.GetDirectories(DivaUser)
                                    Try
                                        If AbortFlag Then
                                            RaiseEvent DivaFoundEvent("Abort")
                                            mAbortFlag = False
                                            RaiseEvent DivaScanDoneEvent(mResultsList.Count)
                                            mRunningFlag = False
                                            Exit Sub
                                        End If

                                        If Not System.IO.Directory.GetFiles(DivaRun).Count = 0 Then
                                            RaiseEvent DivaFoundEvent(DivaRun)
                                            mResultsList.Add(DivaRun)
                                        End If

                                    Catch ex As Exception

                                    End Try
                                Next
                            Next
                        Next
                    End If
                Next
            Next
        Next

        ScanStopWatch.Stop()
        RaiseEvent DivaScanDoneEvent(mResultsList.Count)
        mRunningFlag = False

    End Sub




End Class
